using PocketLog.Console.Models;

namespace PocketLog.Console.Services;

/// <summary>
/// Сервис учёта расходов и бюджетных лимитов в памяти.
/// </summary>
public class WalletService
{
    private readonly List<Transaction> _transactions = new();
    private readonly List<BudgetLimit> _limits = new();

    public void Add(Transaction tx)
    {
        // TODO (Этап 1):
        // 1. Проверить, что tx не null (ArgumentNullException.ThrowIfNull(tx)).
        // 2. Добавить tx в _transactions.
        throw new NotImplementedException("Реализуй WalletService.Add (Этап 1)");
    }

    public IReadOnlyList<Transaction> GetAll()
    {
        // TODO (Этап 1):
        // Вернуть список всех добавленных транзакций как IReadOnlyList<Transaction>
        // (например, _transactions.AsReadOnly()).
        throw new NotImplementedException("Реализуй WalletService.GetAll (Этап 1)");
    }

    public void SetLimit(BudgetLimit limit)
    {
        // TODO (Этап 1):
        // 1. Проверить, что limit не null (ArgumentNullException.ThrowIfNull(limit)).
        // 2. Если для limit.Category уже задан лимит в _limits — удалить старый (или заменить его),
        //    затем сохранить новый limit в _limits.
        throw new NotImplementedException("Реализуй WalletService.SetLimit (Этап 1)");
    }

    public decimal GetSpent(Category category)
    {
        // TODO (Этап 1):
        // Посчитать и вернуть сумму Amount всех транзакций из _transactions,
        // у которых Category == category. Если таких нет — вернуть 0m.
        throw new NotImplementedException("Реализуй WalletService.GetSpent (Этап 1)");
    }

    public decimal? GetRemaining(Category category)
    {
        // TODO (Этап 1):
        // 1. Найти лимит для category в _limits.
        // 2. Если лимит не задан — вернуть null.
        // 3. Если лимит задан — вернуть limit.MonthlyLimit - GetSpent(category).
        throw new NotImplementedException("Реализуй WalletService.GetRemaining (Этап 1)");
    }
}
