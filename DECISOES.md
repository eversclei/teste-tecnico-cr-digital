# Decisões técnicas

## Stack

- .NET 10 com Controllers, Npgsql e Dapper

## Organização

Um projeto só, separado por pastas:

- `Controllers`: rotas, validação e códigos HTTP
- `Dados`: SQL e acesso ao banco
- `Montagem`: transforma as linhas do banco nas respostas
- `Dominio`: regras de semáforo, filtros e conversão numérica
- `Models`: requisições, respostas e linhas do banco
- `Infra`: conexão, métricas e tratamento de erros

Não há camada `Services`, porque ela só repassaria chamadas. O Swagger só é exposto em desenvolvimento.

## Desempenho

1. **Sem consultas em laço.** Os detalhes vêm em lote, numa ida ao banco.

   | Rota | SELECTs no legado | SELECTs na nova API |
   | --- | --- | --- |
   | `/api/reunioes` | 61 | 1 |
   | `/api/dashboard/{id}` | até 96 | 3 |
   | `/api/piaps` | 45 | 3 |
   | `/api/escalonamentos` | 20 | 1 |
   | `/api/reunioes/{id}/resumo` | até 31 | 9 |

2. **Pool de conexões.** O legado abre uma conexão nova por consulta (`Pooling=false`). A nova API reaproveita conexões do pool.
3. **Índices** em `migracoes/001_indices.sql`. O esquema original só tem as chaves primárias.
4. **Página antes da contagem.** A listagem de reuniões corta as 12 primeiro e só depois conta presença, PIAPS e planos.
5. **`DISTINCT ON` no dashboard.** Com o índice, o banco para quando acha os dias pedidos. A alternativa com `ROW_NUMBER` lia todos os snapshots da planta (0,77 ms contra 0,09 ms) e piora com o histórico.
6. **Comandos preparados.** `MaxAutoPrepare = 50` deu cerca de 23% mais vazão com 8 acessos simultâneos.
7. **Log do ASP.NET em `Warning`.** O padrão grava sete mensagens por requisição e quase dobrava o uso de CPU.

Não usei cache, para não arriscar dado velho num painel operacional.

### Resultado medido

Tempo mediano por requisição, um acesso por vez:

| Rota | Legado | Nova API | Ganho |
| --- | --- | --- | --- |
| `/api/reunioes` | 594 ms | 2,6 ms | 229x |
| `/api/dashboard/{id}` | 987 ms | 3,3 ms | 299x |
| `/api/piaps` | 482 ms | 3,0 ms | 161x |
| `/api/escalonamentos` | 180 ms | 2,1 ms | 86x |
| `/api/reunioes/{id}/resumo` | 266 ms | 1,7 ms | 156x |

- **Com 8 acessos simultâneos,** o legado atende de 3 a 14 requisições por segundo, e a nova API, de 1.100 a 2.200.
- **O legado para sob carga.** Em 85 segundos esgotou as portas de rede do Windows e passou a responder 500.
- **Os índices não salvam o legado,** porque o custo dele está em abrir conexões. Na nova API, sem eles, o dashboard leva 231 ms. Ocupam cerca de 7 MB.

API e banco rodaram na mesma máquina. Os números servem para comparar as versões, não para prever produção.

Em 53 requisições comparadas com o legado, os códigos HTTP foram iguais e 36 respostas foram idênticas. As outras 17 vêm das correções abaixo, conferidas com os CSVs da carga.

## Diferenças em relação ao legado

Os nomes dos campos são os mesmos. Mudam estes comportamentos:

| Tema | Legado | Nova API |
| --- | --- | --- |
| Semáforo do OEE no resumo | Limites invertidos | Mesma regra do dashboard |
| Medições no dashboard | 8 quaisquer do dia | A mais recente de cada indicador |
| Snapshots no dashboard | Podem repetir o dia | O mais recente de cada dia |
| Meta com várias linhas no dia | Uma qualquer | A do tipo `DIA`; sem ela, a mais recente |
| Número com vírgula (`4,49`) | Lido como 449 | Lido como 4,49 |
| Pilares do resumo | Sem ordem | Por `pilar.ordem` |
| ID acima da faixa | 500 | 400 |
| Banco fora do ar | 500 | 503 |
| Erro interno | Expõe a exceção | Mensagem genérica e `codigo_rastreio` |
| `/health` | Inclui contadores internos | Só `status`, `servico` e `banco` |

"Mais recente" é o maior `id`, porque essas tabelas não guardam a data de gravação.

## Mantido como no legado

- Limites fixos de 12 reuniões, 12 PIAPS e 15 escalonamentos. Paginação mudaria o contrato.
- Valores desconhecidos em `turno`, `top3` e `dias` são ignorados, sem erro 400.
- Sem autenticação. O teste não pede, e exigir token quebraria os exemplos do enunciado.

## Testes

Os testes cobrem regras, montagem das respostas e rotas HTTP com o banco simulado, e não precisam de Docker. Falta um teste de integração com PostgreSQL; a conferência com o banco real foi feita à parte.

## IA
Uso de ia para criar models para agilizar o desenvolvimento.