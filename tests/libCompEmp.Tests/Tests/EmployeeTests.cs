using libCompEmp;

namespace libCompEmp.Tests.Tests;

public class EmployeeTests
{
    [Fact]
    public void AddEmployee_WithoutFactory_ReturnsNull()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        var company = new Company("TestCompany", 1);

        // Act
        var result = repo.AddEmployee("Ivan", company);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void AddEmployee_ByCompanyObject_CreatesAndLinksEmployee()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("TechCorp")!;

        // Act
        var employee = repo.AddEmployee("Ivan", company);

        // Assert
        Assert.NotNull(employee);
        Assert.Equal(company.Id, employee.CompanyId);
        Assert.Equal(company, employee.Company);
        Assert.Contains(employee, company.Employees);
    }

    [Fact]
    public void AddEmployee_ByCompanyId_CreatesAndLinksEmployee()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("TechCorp")!;

        // Act
        var employee = repo.AddEmployee("Petrov", company.Id);

        // Assert
        Assert.NotNull(employee);
        Assert.Equal(company.Id, employee.CompanyId);
        Assert.Equal(company, employee.Company);
    }

    [Fact]
    public void AddEmployee_MultipleEmployees_AssignsSequentialIds()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("TechCorp")!;

        // Act
        var emp1 = repo.AddEmployee("Ivan", company);
        var emp2 = repo.AddEmployee("Maria", company);

        // Assert
        Assert.NotNull(emp1);
        Assert.NotNull(emp2);
        Assert.Equal(1, emp1.Id);
        Assert.Equal(2, emp2.Id);
    }

    [Fact]
    public void GetEmployees_ValidCompany_ReturnsAllCompanyEmployees()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("TechCorp")!;
        repo.AddEmployee("Ivan", company);
        repo.AddEmployee("Maria", company);

        // Act
        var employees = repo.GetEmployees(company).ToList();

        // Assert
        Assert.Equal(2, employees.Count);
    }

    [Fact]
    public void GetEmployee_ValidIds_ReturnsEmployee()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("TechCorp")!;
        var created = repo.AddEmployee("Ivan", company)!;

        // Act
        var found = repo.GetEmployee(created.Id, company.Id);

        // Assert
        Assert.NotNull(found);
        Assert.Equal(created.Id, found.Id);
        Assert.Equal("Ivan", found.Name);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 0)]
    [InlineData(-1, -1)]
    public void GetEmployee_InvalidIds_ReturnsNull(int employeeId, int companyId)
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("TechCorp")!;
        repo.AddEmployee("Ivan", company);

        // Act
        var result = repo.GetEmployee(employeeId, companyId);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void UpdateEmployee_ExistingEmployee_UpdatesNameAndKeepsId()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("TechCorp")!;
        var emp = repo.AddEmployee("Ivan", company)!;
        var updatedData = new Employee("Ivan Updated", emp.Id, company);

        // Act
        var result = repo.UpdateEmployee(updatedData, company);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Ivan Updated", result.Name);
        Assert.Equal(emp.Id, result.Id);
    }

    [Fact]
    public void RemoveEmployee_ExistingEmployee_RemovesFromCompanyCollection()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("TechCorp")!;
        var emp = repo.AddEmployee("Ivan", company)!;

        // Act
        repo.RemoveEmployee(emp, company);

        // Assert
        Assert.DoesNotContain(emp, company.Employees);
    }
}
