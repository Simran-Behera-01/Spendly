using Spendly.Domain.Entities;
using Spendly.Domain.Enums;
using Spendly.Domain.Exceptions;

namespace Spendly.Domain.Tests;

public class ApprovalRecordTests
{
    [Fact]
    public void Create_WithApprovedAndNoComment_Succeeds()
    {
        var reviewerId = Guid.NewGuid();
        var approvalRecord = CreateApprovalRecord(reviewerId: reviewerId);

        Assert.Equal(1, approvalRecord.ExpenseId);
        Assert.Equal(ApprovalDecision.Approved, approvalRecord.Decision);
        Assert.Equal(reviewerId, approvalRecord.ReviewerId);
        Assert.Null(approvalRecord.Comment);
        Assert.Equal(new DateTime(2026, 12, 17), approvalRecord.DecidedAtUtc);
    }

    [Fact]
    public void Create_WithApprovedAndComment_StoresComment()
    {
        var reviewerId = Guid.NewGuid();
        var approvalRecord = CreateApprovalRecord(reviewerId: reviewerId, comment: "comment");

        Assert.Equal(1, approvalRecord.ExpenseId);
        Assert.Equal(ApprovalDecision.Approved, approvalRecord.Decision);
        Assert.Equal(reviewerId, approvalRecord.ReviewerId);
        Assert.Equal("comment", approvalRecord.Comment);
        Assert.Equal(new DateTime(2026, 12, 17), approvalRecord.DecidedAtUtc);
    }

    [Fact]
    public void Create_WithRejectedAndComment_Succeeds()
    {
        var reviewerId = Guid.NewGuid();
        var approvalRecord = CreateApprovalRecord(reviewerId: reviewerId, decision: ApprovalDecision.Rejected, comment: "comment");

        Assert.Equal(1, approvalRecord.ExpenseId);
        Assert.Equal(ApprovalDecision.Rejected, approvalRecord.Decision);
        Assert.Equal(reviewerId, approvalRecord.ReviewerId);
        Assert.Equal("comment", approvalRecord.Comment);
        Assert.Equal(new DateTime(2026, 12, 17), approvalRecord.DecidedAtUtc);
    }

    [Fact]
    public void Create_WithPaddedComment_TrimsComment()
    {
        var reviewerId = Guid.NewGuid();
        var approvalRecord = CreateApprovalRecord(reviewerId: reviewerId, comment: "     comment    ");

        Assert.Equal(1, approvalRecord.ExpenseId);
        Assert.Equal(ApprovalDecision.Approved, approvalRecord.Decision);
        Assert.Equal(reviewerId, approvalRecord.ReviewerId);
        Assert.Equal("comment", approvalRecord.Comment);
        Assert.Equal(new DateTime(2026, 12, 17), approvalRecord.DecidedAtUtc);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("    ")]
    public void Create_WithRejectedAndBlankComment_Throws(string? comment)
    {
        Assert.Throws<BusinessRuleException>(() => CreateApprovalRecord(decision: ApprovalDecision.Rejected ,comment: comment));       
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]

    public void Create_WithInvalidExpenseId_Throws(int? expenseId)
    {
        Assert.Throws<BusinessRuleException>(() => CreateApprovalRecord(expenseId: expenseId));
    }

    [Fact]
    public void Create_WithEmptyReviewerId_Throws()
    {
        Assert.Throws<BusinessRuleException>(() => CreateApprovalRecord(reviewerId: Guid.Empty));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(11)]
    public void Create_WithUndefinedDecision_Throws(int decision)
    {
        Assert.Throws<BusinessRuleException>(() => CreateApprovalRecord(decision: (ApprovalDecision)decision));
    }

    private ApprovalRecord CreateApprovalRecord(
        int? expenseId = null,
        Guid? reviewerId = null,
        ApprovalDecision? decision = null,
        string? comment = null
        )
    {
        return ApprovalRecord.Create(expenseId?? 1, reviewerId??Guid.NewGuid(), decision??ApprovalDecision.Approved, comment, new DateTime(2026,12,17));
    }
}
