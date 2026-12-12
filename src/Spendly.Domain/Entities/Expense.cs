using Spendly.Domain.Enums;
using Spendly.Domain.Exceptions;

namespace Spendly.Domain.Entities;

public class Expense
{
    public int Id { get; private set; }
    public Guid EmployeeId { get; private set; }
    public int CategoryId { get; private set; }
    public decimal Amount { get; private set; }
    public string Description { get; private set; }
    public DateTime ExpenseDate { get; private set; }
    public ExpenseStatus Status { get; private set; }
    public DateTime? SubmittedAtUtc { get; private set; }
    public Guid? ReviewedById { get; private set; }
    public DateTime? ReviewedAtUtc { get; private set; }
    public string? RejectionReason { get; private set; }
    public DateTime? ReimbursedAtUtc { get; private set; }

    private Expense(Guid employeeId, int categoryId, decimal amount, string description, DateTime expenseDate)
    {
        EmployeeId = employeeId;
        CategoryId = categoryId;
        Amount = amount;
        Description = description;
        ExpenseDate = expenseDate;
        Status = ExpenseStatus.Draft;
    }

    public static Expense Create(Guid employeeId, int categoryId, decimal amount, string description, DateTime expenseDate)
    {
        if (employeeId == Guid.Empty)
            throw new BusinessRuleException("Employee id cannot be empty.");
        if (categoryId < 1)
            throw new BusinessRuleException("Category id must be 1 or greater.");
        if (amount <= 0)
            throw new BusinessRuleException("Amount cannot be less than or equal to zero.");
        if (string.IsNullOrWhiteSpace(description))
            throw new BusinessRuleException("Description cannot be empty.");

        return new Expense(employeeId, categoryId, amount, description.Trim(), expenseDate);
    }

    public void Submit(DateTime utcNow)
    {
        CheckStatus(ExpenseStatus.Draft, ExpenseStatus.Submitted);

        Status = ExpenseStatus.Submitted;
        SubmittedAtUtc = utcNow;
    }

    public void Approve(Guid approverId, DateTime utcNow)
    {
        CheckStatus(ExpenseStatus.Submitted, ExpenseStatus.Approved);
        EnsureValidApprover(approverId);

        Status = ExpenseStatus.Approved;
        ReviewedById = approverId;
        ReviewedAtUtc = utcNow;
    }

    public void Reject(Guid approverId, string? reason, DateTime utcNow)
    {
        CheckStatus(ExpenseStatus.Submitted, ExpenseStatus.Rejected);
        EnsureValidApprover(approverId);
        if (string.IsNullOrWhiteSpace(reason))
            throw new BusinessRuleException($"Expense {Id}: reason cannot be empty.");

        Status = ExpenseStatus.Rejected;
        ReviewedById = approverId;
        ReviewedAtUtc = utcNow;
        RejectionReason = reason.Trim();
    }

    public void MarkReimbursed(DateTime utcNow)
    {
        CheckStatus(ExpenseStatus.Approved, ExpenseStatus.Reimbursed);

        Status = ExpenseStatus.Reimbursed;
        ReimbursedAtUtc = utcNow;
    }

    private void CheckStatus(ExpenseStatus requiredStatus, ExpenseStatus targetStatus)
    {
        if (Status != requiredStatus)
            throw new BusinessRuleException($"Expense {Id} cannot be {targetStatus.ToString().ToLower()} because its status is {Status.ToString().ToLower()}. It must be {requiredStatus.ToString().ToLower()}.");
    }

    private void EnsureValidApprover(Guid approverId)
    {
        if (approverId == Guid.Empty)
            throw new BusinessRuleException($"Expense {Id}: approver Id cannot be empty.");
        if (EmployeeId == approverId)
            throw new BusinessRuleException($"Expense {Id}: approver cannot be expense's owner.");
    }

}
