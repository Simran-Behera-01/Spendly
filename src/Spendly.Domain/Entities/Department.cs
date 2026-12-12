using Spendly.Domain.Exceptions;

namespace Spendly.Domain.Entities;

public class Department
{
    public int Id { get; private set; }
    public string Name { get; private set; }

    private Department(string name)
    {
        Name = name;
    }

    public static Department Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new BusinessRuleException("Department name cannot be empty.");

        return new Department(name.Trim());
    }
}
