using Spendly.Domain.Enums;
using Spendly.Domain.Exceptions;

namespace Spendly.Domain.Entities;

public class ApprovalRecord
{
    public int Id { get; private set; }
    public int ExpenseId { get; private set; }
    public Guid ReviewerId { get; private set; }
    public ApprovalDecision Decision { get; private set; }
    public string? Comment { get; private set; }
    public DateTime DecidedAtUtc { get; private set; }

    private ApprovalRecord(int expenseId, Guid reviewerId, ApprovalDecision decision, string? comment, DateTime decidedAtUtc)
    {
        ExpenseId = expenseId;
        ReviewerId = reviewerId;
        Decision = decision;
        Comment = comment;
        DecidedAtUtc = decidedAtUtc;
    }

    public static ApprovalRecord Create(int expenseId, Guid reviewerId, ApprovalDecision decision, string? comment, DateTime decidedAtUtc)
    {
        if (expenseId < 1)
            throw new BusinessRuleException("Expense id cannot be less than 1.");
        if (reviewerId == Guid.Empty)
            throw new BusinessRuleException("Reviewer id cannot be empty.");
        if (!Enum.IsDefined(typeof(ApprovalDecision), decision))
            throw new BusinessRuleException($"Value {decision} not defined in {nameof(ApprovalDecision)}.");
        if (decision == ApprovalDecision.Rejected && string.IsNullOrWhiteSpace(comment))
            throw new BusinessRuleException("Comment is needed when decision is rejected.");

        return new ApprovalRecord(expenseId, reviewerId, decision, comment?.Trim(), decidedAtUtc);
    }
}
