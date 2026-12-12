using Spendly.Domain.Enums;
using Spendly.Domain.Exceptions;

namespace Spendly.Domain.Entities;

public class Expense
{
    private Expense(int id, Guid employeeId, int categoryId, decimal amount, string description, DateTime expenseDate, ExpenseStatus status, DateTime? submittedAtUtc = null, Guid? reviewedById = null, DateTime? reviewedAtUtc = null, string? rejectionReason = null, DateTime? reimburseAtUtc = null)
    {
        Id = id; 
        EmployeeId = employeeId;
        CategoryId = categoryId;
        Amount = amount;
        Description = description;
        ExpenseDate = expenseDate;
        Status = status;
        SubmittedAtUtc = submittedAtUtc;
        ReviewedById = reviewedById; 
        ReviewedAtUtc = reviewedAtUtc;
        RejectionReason = rejectionReason;
        ReimburseAtUtc = reimburseAtUtc;
    }
    public int Id { get; private set; }
    public Guid EmployeeId { get;  private set; }
    public int CategoryId { get; private set; }
    public decimal Amount { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public DateTime ExpenseDate { get; private set; }
    public ExpenseStatus Status{ get; private set; }
    public DateTime? SubmittedAtUtc { get; private set; }
    public Guid? ReviewedById { get; private set; }
    public DateTime? ReviewedAtUtc { get; private set; }
    public string? RejectionReason { get; private set; }
    public DateTime? ReimburseAtUtc { get; private set; }
    public static Expense Create(int id, Guid employeeId, int categoryId, decimal amount, string description, DateTime expenseDate)
    {
        if (amount < 0)
            throw new BusinessRuleException("Amount cannot be less than zero.");
        if (string.IsNullOrWhiteSpace(description))
            throw new BusinessRuleException("Description cannot be empty.");

        return new Expense(id, employeeId, categoryId, amount, description.Trim(), expenseDate, ExpenseStatus.Draft);
    }

    public Expense Submit(Expense expense, DateTime utcNow)
    {
        CheckStatus(expense, ExpenseStatus.Draft);

        expense.Status = ExpenseStatus.Submitted;
        expense.SubmittedAtUtc = utcNow;
        return expense;
    }

    public Expense Approve(Expense expense, Guid approverId, DateTime utcNow)
    {
        CheckStatus(expense, ExpenseStatus.Submitted);
        if (approverId == Guid.Empty)
            throw new BusinessRuleException("Approver Id cannot be empty.");
        if (expense.EmployeeId != approverId)
            throw new BusinessRuleException($"ExpenseId :{expense.Id}, Current Status: {expense.Status}. Approver cannot be expense's owner.");

        expense.Status = ExpenseStatus.Approved;
        expense.ReviewedById = approverId;
        expense.ReviewedAtUtc = utcNow;
        return expense;
    }

    public Expense Reject(Expense expense, Guid approverId, string? reason, DateTime utcNow)
    {
        CheckStatus(expense, ExpenseStatus.Submitted);
        if (approverId == Guid.Empty)
            throw new BusinessRuleException("Approver Id cannot be empty.");
        if (expense.EmployeeId != approverId)
            throw new BusinessRuleException($"ExpenseId :{expense.Id}, Current Status: {expense.Status}. Approver cannot be expense's owner.");
        if (string.IsNullOrWhiteSpace(reason))
            throw new BusinessRuleException($"ExpenseId :{expense.Id}, Current Status: {expense.Status}. Reason cannot be empty.");

        expense.Status = ExpenseStatus.Rejected;
        expense.ReviewedById = approverId;
        expense.ReviewedAtUtc = utcNow;
        expense.RejectionReason = reason.Trim();
        return expense;
    }

    public Expense MarkReimbursed(Expense expense, DateTime utcNow)
    {
        CheckStatus(expense, ExpenseStatus.Approved);
       
        expense.Status = ExpenseStatus.Reimbursed;
        expense.ReimburseAtUtc = utcNow;
        return expense;
    }

    private void CheckStatus(Expense expense, ExpenseStatus status)
    {
        if (expense.Status != status)
            throw new BusinessRuleException($"Expense {expense.Id} cannot be {status.ToString().ToLower()} because its status is {expense.Status.ToString().ToLower()}.");
    }

}
