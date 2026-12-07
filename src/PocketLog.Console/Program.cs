using System.Globalization;
using System.Text;
using PocketLog.Console.Models;
using PocketLog.Console.Services;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

var wallet = new WalletService();

Console.WriteLine("========================================");
Console.WriteLine("  PocketLog v0.1 — личный трекер трат");
Console.WriteLine("========================================");

while (true)
{
    PrintMenu();
    Console.Write("Выбери пункт меню: ");
    var choice = Console.ReadLine()?.Trim();
    Console.WriteLine();

    if (choice == "0")
    {
        Console.WriteLine("До встречи! Не забудь закоммитить прогресс в Git.");
        break;
    }

    try
    {
        switch (choice)
        {
            case "1":
                HandleAddTransaction(wallet);
                break;
            case "2":
                HandleListTransactions(wallet);
                break;
            case "3":
                HandleSetLimit(wallet);
                break;
            case "4":
                HandleShowRemaining(wallet);
                break;
            default:
                Console.WriteLine("Неизвестный пункт. Введи цифру от 0 до 4.");
                break;
        }
    }
    catch (NotImplementedException ex)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Этот функционал ещё ждёт твоей реализации!");
        Console.WriteLine($"Подсказка: {ex.Message}");
        Console.WriteLine("Открой Models/ или Services/WalletService.cs, найди комментарий // TODO и допиши метод.");
        Console.WriteLine("Затем прогони тесты в Test Explorer (или командой dotnet test).");
        Console.ResetColor();
    }
    catch (ArgumentOutOfRangeException ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"Ошибка диапазона значения: {ex.Message}");
        Console.ResetColor();
    }
    catch (ArgumentException ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"Некорректные данные: {ex.Message}");
        Console.ResetColor();
    }

    Console.WriteLine();
}

static void PrintMenu()
{
    Console.WriteLine("1. Добавить расход");
    Console.WriteLine("2. Список расходов");
    Console.WriteLine("3. Задать лимит");
    Console.WriteLine("4. Остаток по категории");
    Console.WriteLine("0. Выход");
}

static void HandleAddTransaction(WalletService wallet)
{
    var amount = ReadDecimal("Сумма (BYN): ");
    var category = ReadCategory();
    Console.Write("Заметка (на что потратил): ");
    var note = Console.ReadLine() ?? string.Empty;

    var tx = new Transaction(amount, category, note);
    wallet.Add(tx);

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"Расход добавлен: [{tx.Date:yyyy-MM-dd}] {tx.Category} — {tx.Amount:0.00} BYN ({tx.Note})");
    Console.ResetColor();
}

static void HandleListTransactions(WalletService wallet)
{
    var transactions = wallet.GetAll();
    if (transactions.Count == 0)
    {
        Console.WriteLine("Список расходов пока пуст.");
        return;
    }

    Console.WriteLine("Дата       | Категория  | Сумма       | Заметка");
    Console.WriteLine("-----------+------------+-------------+---------------------");
    foreach (var tx in transactions)
    {
        Console.WriteLine($"{tx.Date:yyyy-MM-dd} | {tx.Category,-10} | {tx.Amount,8:0.00} BYN | {tx.Note}");
    }
}

static void HandleSetLimit(WalletService wallet)
{
    var category = ReadCategory();
    var monthlyLimit = ReadDecimal("Месячный лимит (BYN): ");

    var limit = new BudgetLimit(category, monthlyLimit);
    wallet.SetLimit(limit);

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"Лимит для категории {limit.Category} установлен: {limit.MonthlyLimit:0.00} BYN.");
    Console.ResetColor();
}

static void HandleShowRemaining(WalletService wallet)
{
    var category = ReadCategory();
    var spent = wallet.GetSpent(category);
    var remaining = wallet.GetRemaining(category);

    Console.WriteLine($"Категория: {category}");
    Console.WriteLine($"Потрачено: {spent:0.00} BYN");

    if (remaining is null)
    {
        Console.WriteLine("Лимит для этой категории ещё не задан.");
        return;
    }

    if (remaining < 0)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"Превышение лимита на {Math.Abs(remaining.Value):0.00} BYN!");
        Console.ResetColor();
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Остаток до лимита: {remaining.Value:0.00} BYN");
        Console.ResetColor();
    }
}

static decimal ReadDecimal(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        var raw = Console.ReadLine()?.Trim().Replace(',', '.');
        if (decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out var value))
        {
            return value;
        }

        Console.WriteLine("Не удалось распознать число. Пример: 12.50");
    }
}

static Category ReadCategory()
{
    var categories = Enum.GetValues<Category>();
    Console.WriteLine("Доступные категории:");
    for (var i = 0; i < categories.Length; i++)
    {
        Console.WriteLine($"  {i + 1}. {categories[i]}");
    }

    while (true)
    {
        Console.Write("Выбери номер категории: ");
        var raw = Console.ReadLine()?.Trim();
        if (int.TryParse(raw, out var index) && index >= 1 && index <= categories.Length)
        {
            return categories[index - 1];
        }

        Console.WriteLine($"Введи число от 1 до {categories.Length}.");
    }
}
