namespace PocketLog.Console.Models;

/// <summary>
/// Одна финансовая транзакция (расход).
/// </summary>
public class Transaction
{
    public Guid Id { get; }
    public decimal Amount { get; }
    public Category Category { get; }
    public string Note { get; }
    public DateOnly Date { get; }

    public Transaction(decimal amount, Category category, string note, DateOnly? date = null)
    {
        // TODO (Этап 1):
        // 1. Проверить, что amount > 0. Если amount <= 0 — выбросить ArgumentOutOfRangeException(nameof(amount), ...).
        // 2. Проверить, что note не null, не пустая строка и не состоит из одних пробелов
        //    (string.IsNullOrWhiteSpace(note)). Если невалидно — выбросить ArgumentException(..., nameof(note)).
        // 3. Присвоить свойства:
        //    Id = Guid.NewGuid();
        //    Amount = amount;
        //    Category = category;
        //    Note = note.Trim();
        //    Date = date ?? DateOnly.FromDateTime(DateTime.Today);
        throw new NotImplementedException("Реализуй конструктор Transaction (Этап 1)");
    }
}
