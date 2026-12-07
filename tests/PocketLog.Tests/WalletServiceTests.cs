using PocketLog.Console.Models;
using PocketLog.Console.Services;

namespace PocketLog.Tests;

public class WalletServiceTests
{
    [Fact]
    public void Add_AndGetAll_ReturnsAddedTransactions()
    {
        var wallet = new WalletService();
        var tx1 = new Transaction(15.00m, Category.Food, "Кофе и булочка");
        var tx2 = new Transaction(45.00m, Category.Gym, "Абонемент");

        wallet.Add(tx1);
        wallet.Add(tx2);

        var all = wallet.GetAll();
        Assert.Equal(2, all.Count);
        Assert.Contains(tx1, all);
        Assert.Contains(tx2, all);
    }

    [Fact]
    public void GetSpent_ReturnsSumOnlyForSpecifiedCategory()
    {
        var wallet = new WalletService();
        wallet.Add(new Transaction(12.50m, Category.Food, "Завтрак"));
        wallet.Add(new Transaction(20.00m, Category.Food, "Ужин"));
        wallet.Add(new Transaction(50.00m, Category.Transport, "Такси"));

        var foodSpent = wallet.GetSpent(Category.Food);
        var gamesSpent = wallet.GetSpent(Category.Games);

        Assert.Equal(32.50m, foodSpent);
        Assert.Equal(0m, gamesSpent);
    }

    [Fact]
    public void GetRemaining_WhenLimitNotSet_ReturnsNull()
    {
        var wallet = new WalletService();

        var remaining = wallet.GetRemaining(Category.Study);

        Assert.Null(remaining);
    }

    [Fact]
    public void GetRemaining_WhenLimitIsSet_ReturnsLimitMinusSpent()
    {
        var wallet = new WalletService();
        wallet.SetLimit(new BudgetLimit(Category.Food, 200.00m));
        wallet.Add(new Transaction(35.50m, Category.Food, "Продукты"));
        wallet.Add(new Transaction(14.50m, Category.Food, "Кофе"));
        wallet.Add(new Transaction(90.00m, Category.Games, "Игра в Steam"));

        var remaining = wallet.GetRemaining(Category.Food);

        Assert.Equal(150.00m, remaining);
    }
}
