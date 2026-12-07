namespace PocketLog.Console.Models;

/// <summary>
/// Месячный бюджетный лимит для выбранной категории.
/// </summary>
public class BudgetLimit
{
    public Category Category { get; }
    public decimal MonthlyLimit { get; }

    public BudgetLimit(Category category, decimal monthlyLimit)
    {
        // TODO (Этап 1):
        // 1. Проверить, что monthlyLimit > 0. Если monthlyLimit <= 0 — выбросить ArgumentOutOfRangeException(nameof(monthlyLimit), ...).
        // 2. Присвоить свойства Category и MonthlyLimit.
        throw new NotImplementedException("Реализуй конструктор BudgetLimit (Этап 1)");
    }
}
