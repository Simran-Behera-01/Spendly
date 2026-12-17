using Spendly.Domain.Entities;
using Spendly.Domain.Exceptions;

namespace Spendly.Domain.Tests;

public class ExpenseCategoryTests
{
    [Fact]
    public void Create_WithValidName_StartsActive()
    {
        var expenseCategory = CreateExpenseCategory();

        Assert.Equal("Travel", expenseCategory.Name);
        Assert.True(expenseCategory.IsActive);
    }

    [Fact]
    public void Create_WithPaddedName_TrimsName()
    {
        var expenseCategory = ExpenseCategory.Create("    Travel    ");

        Assert.Equal("Travel", expenseCategory.Name);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithBlankName_Throws(string? name)
    {
        Assert.Throws<BusinessRuleException>(() => ExpenseCategory.Create(name!));
    }

    [Fact]
    public void Deactivate_WhenActive_SetsInactive()
    {
        var expenseCategory = CreateExpenseCategory();
        
        expenseCategory.Deactivate();

        Assert.False(expenseCategory.IsActive);
    }

    [Fact]
    public void Deactivate_WhenAlreadyInactive_StaysInactiveAndDoesNotThrow()
    {
        var expenseCategory = CreateExpenseCategory();
        expenseCategory.Deactivate();

        expenseCategory.Deactivate();

        Assert.False(expenseCategory.IsActive);
    }

    [Fact]
    public void Activate_WhenInactive_SetsActive()
    {
        var expenseCategory = CreateExpenseCategory();
        expenseCategory.Deactivate();

        expenseCategory.Activate();

        Assert.True(expenseCategory.IsActive);
    }

    [Fact]
    public void Activate_WhenAlreadyActive_StaysActiveAndDoesNotThrow()
    {
        var expenseCategory = CreateExpenseCategory();

        expenseCategory.Activate();

        Assert.True(expenseCategory.IsActive);
    }

    private ExpenseCategory CreateExpenseCategory()
    {
        return ExpenseCategory.Create("Travel");
    }
}
