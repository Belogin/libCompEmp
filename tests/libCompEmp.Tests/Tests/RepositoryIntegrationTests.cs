using libCompEmp;

namespace libCompEmp.Tests.Tests;

public class RepositoryIntegrationTests
{
    [Fact]
    public void FullScenario_CompaniesAndEmployees_WorkConsistently()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        // Act
        var techCorp = repo.AddCompany("TechCorp")!;
        var softStudio = repo.AddCompany("SoftStudio")!;

        var ivan = repo.AddEmployee("Иван", techCorp)!;
        var maria = repo.AddEmployee("Мария", techCorp)!;
        var alex = repo.AddEmployee("Алекс", softStudio.Id)!;

        // Assert
        Assert.Contains(techCorp, context.Companies);
        Assert.Contains(softStudio, context.Companies);

        Assert.Equal(techCorp, ivan.Company);
        Assert.Equal(techCorp, maria.Company);
        Assert.Equal(softStudio, alex.Company);

        Assert.Equal(techCorp, repo.GetCompany(techCorp.Id));
        Assert.Equal(softStudio, repo.GetCompany(softStudio.Id));

        Assert.Equal(ivan, repo.GetEmployee(ivan.Id, techCorp.Id));
        Assert.Equal(maria, repo.GetEmployee(maria.Id, techCorp.Id));
        Assert.Equal(alex, repo.GetEmployee(alex.Id, softStudio.Id));

        var techEmployees = repo.GetEmployees(techCorp).ToList();
        Assert.Equal(2, techEmployees.Count);
        Assert.Contains(ivan, techEmployees);
        Assert.Contains(maria, techEmployees);

        var softEmployees = repo.GetEmployees(softStudio).ToList();
        Assert.Single(softEmployees);
        Assert.Contains(alex, softEmployees);
    }

    [Fact]
    public void RemoveCompany_CascadeRemovesEmployeesAndBreaksLinks()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("CascadeCompany")!;
        var emp1 = repo.AddEmployee("Employee 1", company)!;
        var emp2 = repo.AddEmployee("Employee 2", company)!;

        // Act
        repo.RemoveCompany(company);

        // Assert
        Assert.Null(repo.GetCompany(company.Id));
        Assert.Null(repo.GetEmployee(emp1.Id, company.Id));
        Assert.Null(emp1.Company);
        Assert.Null(emp2.Company);
    }
}
