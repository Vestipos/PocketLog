using PocketLog.Console.Models;

namespace PocketLog.Tests;

public class TransactionTests
{
    [Fact]
    public void Create_WithValidData_SetsAllProperties()
    {
        var date = new DateOnly(2026, 4, 15);

        var tx = new Transaction(25.50m, Category.Food, "Обед в столовой", date);

        Assert.NotEqual(Guid.Empty, tx.Id);
        Assert.Equal(25.50m, tx.Amount);
        Assert.Equal(Category.Food, tx.Category);
        Assert.Equal("Обед в столовой", tx.Note);
        Assert.Equal(date, tx.Date);
    }

    [Fact]
    public void Create_WithNonPositiveAmount_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Transaction(0m, Category.Food, "Кофе"));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Transaction(-15.00m, Category.Transport, "Проездной"));
    }

    [Fact]
    public void Create_WithEmptyOrWhitespaceNote_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Transaction(10m, Category.Games, ""));
        Assert.Throws<ArgumentException>(() => new Transaction(10m, Category.Games, "   "));
    }

    [Fact]
    public void Create_WithoutDate_DefaultsToToday()
    {
        var expectedToday = DateOnly.FromDateTime(DateTime.Today);

        var tx = new Transaction(12.00m, Category.Study, "Тетрадь");

        Assert.Equal(expectedToday, tx.Date);
    }
}
