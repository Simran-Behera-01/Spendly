using Spendly.Domain.Entities;
using Spendly.Domain.Enums;
using Spendly.Domain.Exceptions;

namespace Spendly.Domain.Tests;

public class ExpenseTests
{
    [Fact]
    public void Create_WithValidData_StartsAsDraft()
    {
        var expense = CreateExpense();

        Assert.Equal(ExpenseStatus.Draft, expense.Status);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-0.61)]
    public void Create_WithNonPositiveAmount_Throws(decimal amount)
    {
        Assert.Throws<BusinessRuleException>(() => CreateExpense(amount : amount));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithBlankDescription_Throws(string description)
    {
        Assert.Throws<BusinessRuleException>(() => CreateExpense(description: description));
    }

    [Fact]
    public void Create_WithEmptyEmployeeId_Throws()
    {
        Assert.Throws<BusinessRuleException>(() => CreateExpense(ownerId: Guid.Empty));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public void Create_WithInvalidCategoryId_Throws(int categoryId)
    {
        Assert.Throws<BusinessRuleException>(() => CreateExpense(categoryId: categoryId));
    }

    [Fact]
    public void Submit_WhenDraft_SetsSubmittedAndTime()
    {
        var expense = CreateExpense();

        SubmitExpense(expense);

        Assert.Equal(ExpenseStatus.Submitted, expense.Status);
        Assert.Equal(new DateTime(2026, 12, 13), expense.SubmittedAtUtc);
    }

    [Fact]
    public void Submit_WhenAlreadySubmitted_Throws()
    {
        var expense = CreateExpense();

        SubmitExpense(expense);

        Assert.Throws<BusinessRuleException>(() => expense.Submit(new DateTime(2026, 12, 13)));
    }

    [Fact]
    public void Approve_ByDifferentUser_SetsApprovedAndReviewer()
    {
        var reviewerId = Guid.NewGuid();
        var expense = CreateExpense();
        SubmitExpense(expense);

        expense.Approve(reviewerId, new DateTime(2026, 12, 13));

        Assert.Equal(ExpenseStatus.Approved, expense.Status);
        Assert.Equal(reviewerId, expense.ReviewedById);
        Assert.Equal(new DateTime(2026, 12, 13), expense.ReviewedAtUtc);
    }

    [Fact]
    public void Approve_ByOwner_Throws()
    {
        var ownerId = Guid.NewGuid();
        var expense = CreateExpense(ownerId: ownerId);
        SubmitExpense(expense);

        Assert.Throws<BusinessRuleException>(() => expense.Approve(ownerId, new DateTime(2026, 12, 13)));
    }

    [Fact]
    public void Approve_WhenDraft_Throws()
    {
        var expense = CreateExpense();

        Assert.Throws<BusinessRuleException>(() => expense.Approve(Guid.NewGuid(), new DateTime(2026, 12, 13)));

    }

    [Fact]
    public void Approve_WithEmptyApproverId_Throws()
    {
        var expense = CreateExpense();
        SubmitExpense(expense);

        Assert.Throws<BusinessRuleException>(() => expense.Approve(Guid.Empty, new DateTime(2026, 12, 13)));

    }

    [Fact]
    public void Reject_WithReason_SetsRejectedAndTrimsReason()
    {
        var reviewerId = Guid.NewGuid();
        var expense = CreateExpense();
        SubmitExpense(expense);

        expense.Reject(reviewerId, "Description is not detailed enough.    ", new DateTime(2026, 12, 13));

        Assert.Equal(ExpenseStatus.Rejected, expense.Status);
        Assert.Equal("Description is not detailed enough.", expense.RejectionReason);
        Assert.Equal(reviewerId, expense.ReviewedById);
        Assert.Equal(new DateTime(2026, 12, 13), expense.ReviewedAtUtc);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Reject_WithBlankReason_Throws(string? reason)
    {
        var expense = CreateExpense();
        SubmitExpense(expense);

        Assert.Throws<BusinessRuleException>(() => expense.Reject(Guid.NewGuid(), reason, new DateTime(2026, 12, 13)));
    }

    [Fact]
    public void MarkReimbursed_WhenApproved_SetReimbursed()
    {
        var expense = CreateExpense();
        SubmitExpense(expense);
        expense.Approve(Guid.NewGuid(), new DateTime(2026, 12, 13));

        expense.MarkReimbursed(new DateTime(2026, 12, 13));

        Assert.Equal(ExpenseStatus.Reimbursed, expense.Status);
        Assert.Equal(new DateTime(2026, 12, 13), expense.ReimbursedAtUtc);
    }

    [Fact]
    public void MarkReimbursed_WhenSubmitted_Throws()
    {
        var expense = CreateExpense();

        SubmitExpense(expense);

        Assert.Throws<BusinessRuleException>(() => expense.MarkReimbursed(new DateTime(2026, 12, 13)));
    }

    private Expense CreateExpense(
        Guid? ownerId = null,
        int? categoryId = null,
        decimal? amount = null,
        string? description = null
        )
    {
        return Expense.Create(ownerId ?? Guid.NewGuid(), categoryId ?? 1, amount ?? 100, description??"Transport", new DateTime(2026, 12, 13));
    }

    private void SubmitExpense(Expense expense)
    {
        expense.Submit(new DateTime(2026, 12, 13));
    }
}
