using Spendly.Domain.Entities;
using Spendly.Domain.Exceptions;

namespace Spendly.Domain.Tests;

public class DepartmentTests
{
    [Fact]
    public void Create_WithValidName_SetsName()
    {
        var department = Department.Create("IT");

        Assert.Equal("IT", department.Name);
    }

    [Fact]
    public void Create_WithPaddedName_TrimsName()
    {
        var department = Department.Create("    IT    ");

        Assert.Equal("IT", department.Name);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithBlankName_Throws(string? name)
    {
        Assert.Throws<BusinessRuleException>(() => Department.Create(name!));
    }  
}
