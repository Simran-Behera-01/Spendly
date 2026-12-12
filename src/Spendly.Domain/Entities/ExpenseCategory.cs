using Spendly.Domain.Exceptions;

namespace Spendly.Domain.Entities;

public class ExpenseCategory
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public bool IsActive { get; private set; }

    private ExpenseCategory(string name)
    {
        Name = name;
        IsActive = true;
    }

    public static ExpenseCategory Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new BusinessRuleException("Category name cannot be empty.");

        return new ExpenseCategory(name.Trim());
    }

    public void Deactivate() { IsActive = false; }

    public void Activate() { IsActive = true; }
}
