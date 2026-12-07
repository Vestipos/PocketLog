# PocketLog

**PocketLog** — сквозной pet-проект трекера личных финансов на C# / .NET 10, который растёт от консольного приложения до ASP.NET Core Web API с SQLite, EF Core, Dapper, курсами валют НБРБ и `MediatR`.

Проект работает в связке с тренажёром `CSharpQuest` и шаг за шагом закрывает программу подготовки к стажировке **.NET в Team.Inno (Innowise)**.

---

## Текущий этап: Этап 1 (`v0.1`) — «Рельсы + зелёные тесты» (Дело 3: Классы)

Репозиторий настроен в формате **TDD-рельсов**:
- консольное меню (`Program.cs`) уже работает и дружелюбно подсказывает, какой метод нужно реализовать;
- 8 готовых `xUnit`-тестов в `tests/PocketLog.Tests` сейчас **красные** (падают с `NotImplementedException`);
- твоя задача — открыть классы с комментариями `// TODO`, реализовать их и сделать все 8 тестов **зелёными**.

### Что нужно реализовать на Этапе 1
1. `src/PocketLog.Console/Models/Transaction.cs` — конструктор с валидацией (`amount > 0`, непустая `note`, генерация `Id`, дата по умолчанию — сегодня).
2. `src/PocketLog.Console/Models/BudgetLimit.cs` — конструктор с проверкой `monthlyLimit > 0`.
3. `src/PocketLog.Console/Services/WalletService.cs` — методы `Add`, `GetAll`, `SetLimit`, `GetSpent`, `GetRemaining`.

Готовый образец: `src/PocketLog.Console/Models/Category.cs` (менять не нужно).

---

## Как открыть проект в Visual Studio

1. Запусти **Visual Studio** и выбери **Открыть проект или решение (Open a project or solution)**.
2. Укажи файл `PocketLog.sln` в корне репозитория.
3. Убедись, что стартовым проектом выбран `PocketLog.Console` (правый клик по проекту → **Назначить в качестве запускаемого проекта**).
4. Нажми **F5** (или **Ctrl+F5**), чтобы запустить консольное меню и увидеть подсказки.

---

## Как прогнать тесты и сделать их зелёными

### В Visual Studio (`Test Explorer`)
1. Открой **Тест → Обозреватель тестов** (`Test → Test Explorer`, горячая клавиша **Ctrl+E, T**).
2. Нажми **Запустить все тесты** (зелёная кнопка «Play» или **Ctrl+R, A**).
3. На старте ты увидишь **8 красных тестов** — все они честно падают с `NotImplementedException`.
4. Реализуй по очереди `Transaction`, `BudgetLimit` и `WalletService`, запуская тесты после каждого шага, пока все 8 галочек не станут **зелёными**.

### Через терминал (`dotnet CLI`)
```bash
dotnet build
dotnet test
dotnet run --project src/PocketLog.Console
```

---

## Как запушить проект на GitHub

1. Создай новый **пустой** репозиторий `PocketLog` на GitHub (без галочек *Add a README* и *Add .gitignore* — они уже есть локально).
2. Привяжи удалённый репозиторий и отправь ветку `main`:
   ```bash
   git branch -M main
   git remote add origin https://github.com/<твой-логин>/PocketLog.git
   git push -u origin main
   ```
3. Когда закроешь Этап 1 (все 8 тестов зелёные), сделай коммит и тег `v0.1`:
   ```bash
   git add .
   git commit -m "feat: доменные модели и WalletService (Этап 1)"
   git tag v0.1
   git push origin main --tags
   ```

---

## Документация проекта
- [ROADMAP.md](./ROADMAP.md) — план всех 6 этапов (`v0.1` → `v1.0-mvp`) и чеклист Этапа 1.
- [docs/ADR.md](./docs/ADR.md) — журнал архитектурных решений (Architecture Decision Records).
