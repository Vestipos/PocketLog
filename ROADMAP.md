# Дорожная карта `PocketLog` (`v0.1` → `v1.0-mvp`)

Правило развития проекта: **«Сначала боль — потом паттерн»**. Новые слои, библиотеки и паттерны появляются только тогда, когда в них возникает реальная потребность.

Git-процесс: линейная ветка `main` + feature-ветка на каждый этап → merge в `main` → тег версии (`v0.1` .. `v1.0-mvp`).

---

## Этапы развития

| Этап | Связка с `CSharpQuest` | Ветка и тег | Боль → Решение | Критерий готовности |
| --- | --- | --- | --- | --- |
| **Этап 1** (Месяц 1) | Дело 3 — Классы | `feat/01-domain-console` → `v0.1` | Консольный каркас: `Transaction` (`decimal`, `DateOnly`), `BudgetLimit`, `WalletService` на `List<Transaction>`, валидация в конструкторах, первые 8 `xUnit`-тестов. | Все 8 тестов зелёные, консоль позволяет добавлять расходы, задавать лимиты и смотреть остаток. |
| **Этап 2** (Месяц 2) | Дело 4 — ООП и SOLID | `feat/02-solid-json` → `v0.2` | **Боль:** данные исчезают при закрытии окна, отчёт нужен в CSV. **Решение:** `ITransactionRepository` (`InMemory` → `JsonTransactionRepository`), паттерн **Strategy** (`IReportExporter`: `ConsoleExporter`, `CsvExporter`), событие `event OnBudgetExceeded`. | Расходы сохраняются в `transactions.json`, экспортируются в CSV, при превышении лимита срабатывает алерт. |
| **Этап 3** (Месяц 2) | Дело 5 — Коллекции и LINQ | `feat/03-linq-analytics` → `v0.3` | **Боль:** непонятно, куда уходит больше всего денег за месяц. **Решение:** отчёты на LINQ (`GroupBy`, `OrderByDescending`, `Sum`), топ-3 категории, фильтр по периоду, хранение лимитов в `Dictionary<Category, decimal>`, +3 теста на аналитику. | Консоль строит месячную сводку и показывает долю расхода от лимита. |
| **Этап 4** (Месяц 3) | Дело 6 — Async и память | `feat/04-nbrb-async-cache` → `v0.4` | **Боль:** траты в BYN, но нужен пересчёт в USD/EUR без тормозов на каждом запросе. **Решение:** `ICurrencyService` + `NbrbCurrencyService` (`HttpClient`, `async/await`, `CancellationToken`, учёт `Cur_Scale`) + паттерн **Decorator** `CachedCurrencyService` (кэш с TTL). | Отчёт конвертируется по реальному курсу НБРБ, повторный запрос мгновенно берётся из кэша. |
| **Этап 5** (Месяц 4) | Дела 7–8 — SQL и EF Core | `feat/05-ef-sqlite-sql` → `v0.5` | **Боль:** JSON не подходит для связей, индексов и больших выборок. **Решение:** распил `.sln` на `PocketLog.Core`, `PocketLog.Infrastructure`, `PocketLog.Console`, `PocketLog.Tests`; **SQLite + EF Core** (миграции, Fluent API) + **Dapper / raw SQL** для аналитики + папка `sql/` с `EXPLAIN QUERY PLAN`. | Данные в `pocketlog.db`, миграции накатываются, SQL-отчёт использует составной индекс. |
| **Этап 6** (Месяц 5) | Дело 9 — ASP.NET Core Web API | `feat/06-webapi-mediatr` → `v1.0-mvp` | **Боль:** нужен REST API без раздутых контроллеров. **Решение:** `PocketLog.Api`, Swagger, `IHttpClientFactory`, `ProblemDetails`, **MediatR** (Command/Query, `LoggingBehavior`, `BudgetExceededNotification`), seed-данные и `PocketLog.http`. | `dotnet run` поднимает API со Swagger, все сценарии проходят через `.http`, `dotnet test` зелёный. |

> **Stretch Goal (Месяц 6, только после `v1.0-mvp`):** отдельный проект `PocketLog.Bot` на `Telegram.Bot`, использующий те же команды `MediatR` или HTTP API.

---

## Чеклист Этапа 1 (`v0.1`)

- [ ] Прочитать `Models/Category.cs` и разобраться со структурой решения в Visual Studio.
- [ ] Запустить `Test Explorer` и убедиться, что все 8 тестов видны и падают с `NotImplementedException`.
- [ ] Реализовать конструктор `Models/Transaction.cs` — сделать 4 теста `TransactionTests` зелёными.
- [ ] Реализовать конструктор `Models/BudgetLimit.cs`.
- [ ] Реализовать методы `Add`, `GetAll`, `SetLimit`, `GetSpent`, `GetRemaining` в `Services/WalletService.cs` — сделать 4 теста `WalletServiceTests` зелёными.
- [ ] Запустить `PocketLog.Console`, добавить 3 расхода, задать лимит и проверить остаток.
- [ ] Попробовать ввести отрицательную сумму и пустую заметку — убедиться, что валидация корректно их отклоняет.
- [ ] Закоммитить решение, поставить тег `v0.1` и запушить на GitHub.
