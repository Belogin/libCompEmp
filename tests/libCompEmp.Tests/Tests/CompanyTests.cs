using libCompEmp;

namespace libCompEmp.Tests.Tests;

public class CompanyTests
{
    [Fact]
    public void AddCompany_WithoutFactory_ReturnsNull()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);

        // Act
        var result = repo.AddCompany("Test");

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void AddCompany_WithFactory_CreatesCompanyAndAddsToContext()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        // Act
        var result = repo.AddCompany("Test");

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("Test", result.Name);
        Assert.Contains(result, context.Companies);
    }

    [Fact]
    public void AddCompany_MultipleCompanies_AssignsSequentialIds()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        // Act
        var c1 = repo.AddCompany("Company 1");
        var c2 = repo.AddCompany("Company 2");
        var c3 = repo.AddCompany("Company 3");

        // Assert
        Assert.NotNull(c1);
        Assert.NotNull(c2);
        Assert.NotNull(c3);
        Assert.Equal(1, c1.Id);
        Assert.Equal(2, c2.Id);
        Assert.Equal(3, c3.Id);
    }

    [Fact]
    public void GetCompanies_WhenCompaniesExist_ReturnsAllCompanies()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        repo.AddCompany("TechCorp");
        repo.AddCompany("SoftStudio");

        // Act
        var companies = repo.GetCompanies().ToList();

        // Assert
        Assert.NotEmpty(companies);
        Assert.Equal(2, companies.Count);
    }

    [Fact]
    public void GetCompany_ValidId_ReturnsSameCompany()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var created = repo.AddCompany("TechCorp")!;

        // Act
        var found = repo.GetCompany(created.Id);

        // Assert
        Assert.NotNull(found);
        Assert.Equal(created.Id, found.Id);
        Assert.Equal(created.Name, found.Name);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void GetCompany_InvalidId_ReturnsNull(int invalidId)
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("TechCorp");

        // Act
        var result = repo.GetCompany(invalidId);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void UpdateCompany_ExistingCompany_ChangesNameAndKeepsId()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("OldName")!;
        var updatedData = new Company("NewName", company.Id);

        // Act
        var result = repo.UpdateCompany(updatedData);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("NewName", result.Name);
        Assert.Equal(company.Id, result.Id);
    }

    [Fact]
    public void RemoveCompany_ExistingCompany_RemovesFromContextAndDisconnectsEmployees()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("ToDelete")!;
        var emp = repo.AddEmployee("Ivan", company)!;

        // Act
        repo.RemoveCompany(company);

        // Assert
        Assert.DoesNotContain(company, context.Companies);
        Assert.Null(emp.Company);
        Assert.Null(repo.GetCompany(company.Id));
    }
}
