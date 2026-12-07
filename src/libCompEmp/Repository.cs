namespace libCompEmp;

public class Repository : IRepository
{
    private CEFactory? _factory;

    public ApplicationContext Context { get; }

    public Repository(ApplicationContext context)
    {
        Context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public void FactoryRegistration(CEFactory factory)
    {
        _factory = factory;
    }

    public Company? AddCompany(string companyName)
    {
        // без зарегистрированной фабрики создавать сущности нельзя
        if (_factory is null)
            return null;

        return _factory.CreateCompany(companyName);
    }

    public int AddCompanies(List<Company> companieslist)
    {
        if (companieslist is null)
            throw new ArgumentNullException(nameof(companieslist));

        Context.Companies.Clear();

        foreach (var company in companieslist)
        {
            Context.Companies.Add(company);
        }

        return companieslist.Count;
    }

    public Company? UpdateCompany(Company company)
    {
        if (company is null)
            throw new ArgumentNullException(nameof(company));

        if (string.IsNullOrWhiteSpace(company.Name))
            throw new ArgumentException("Name cannot be null or empty.", nameof(company));

        var existing = GetCompany(company.Id);
        if (existing is null)
            return null;

        existing.Name = company.Name;
        return existing;
    }

    public void RemoveCompany(Company company)
    {
        if (company is null)
            return;

        // отвязываем сотрудников, чтобы не осталось ссылок на удаленную компанию
        foreach (var employee in company.Employees)
        {
            employee.Company = null;
        }

        company.Employees.Clear();
        Context.Companies.Remove(company);
    }

    public IEnumerable<Company> GetCompanies()
    {
        return Context.Companies.ToList();
    }

    public Company? GetCompany(int id)
    {
        if (id <= 0)
            return null;

        return Context.Companies.FirstOrDefault(c => c.Id == id);
    }

    public Employee? AddEmployee(string employeeName, Company company)
    {
        if (_factory is null)
            return null;

        return _factory.CreateEmployee(employeeName, company);
    }

    public Employee? AddEmployee(string employeeName, int companyId)
    {
        if (_factory is null)
            return null;

        return _factory.CreateEmployee(employeeName, companyId);
    }

    public int AddEmployees(List<Employee> emplist, Company company)
    {
        if (company is null)
            throw new ArgumentNullException(nameof(company));

        if (emplist is null)
            throw new ArgumentNullException(nameof(emplist));

        company.Employees.Clear();

        foreach (var employee in emplist)
        {
            employee.Company = company;
            employee.CompanyId = company.Id;
            company.Employees.Add(employee);
        }

        return emplist.Count;
    }

    public Employee? UpdateEmployee(Employee employee, Company company)
    {
        if (employee is null)
            throw new ArgumentNullException(nameof(employee));

        if (company is null)
            throw new ArgumentNullException(nameof(company));

        var existing = company.Employees.FirstOrDefault(e => e.Id == employee.Id);
        if (existing is null)
            return null;

        existing.Name = employee.Name;
        return existing;
    }

    public void RemoveEmployee(Employee employee, Company company)
    {
        if (employee is null || company is null)
            return;

        var existing = company.Employees.FirstOrDefault(e => e.Id == employee.Id);
        if (existing is not null)
        {
            existing.Company = null;
            company.Employees.Remove(existing);
        }
    }

    public IEnumerable<Employee> GetEmployees(Company company)
    {
        if (company is null)
            return Enumerable.Empty<Employee>();

        return company.Employees.ToList();
    }

    public Employee? GetEmployee(int employeeId, int companyId)
    {
        // ищем через контекст по id, а не по ссылке на объект
        if (employeeId <= 0 || companyId <= 0)
            return null;

        var company = GetCompany(companyId);
        if (company is null)
            return null;

        return company.Employees.FirstOrDefault(e => e.Id == employeeId);
    }
}
