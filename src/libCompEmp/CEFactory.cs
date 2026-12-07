namespace libCompEmp;

public class CEFactory : IDisposable
{
    private readonly Repository _repo;
    private bool _disposed;

    public CEFactory(Repository repository)
    {
        _repo = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public Company CreateCompany(string companyName)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        var companies = _repo.Context.Companies;
        // берем max + 1, чтобы id не повторялись после удаления
        int nextId = companies.Count == 0 ? 1 : companies.Max(c => c.Id) + 1;

        var company = new Company(companyName, nextId);
        companies.Add(company);

        return company;
    }

    public Employee? CreateEmployee(string employeeName, int companyId)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        var company = _repo.Context.Companies.FirstOrDefault(c => c.Id == companyId);
        if (company is null)
            return null;

        return CreateEmployee(employeeName, company);
    }

    public Employee? CreateEmployee(string employeeName, Company company)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (company is null || string.IsNullOrWhiteSpace(employeeName))
            return null;

        // проверяем, что компания действительно находится в контексте
        if (!_repo.Context.Companies.Contains(company))
            return null;

        // id сотрудника считается отдельно внутри каждой компании
        int nextId = company.Employees.Count == 0
            ? 1
            : company.Employees.Max(e => e.Id) + 1;

        var employee = new Employee(employeeName, nextId, company);
        company.Employees.Add(employee);

        return employee;
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;
        GC.SuppressFinalize(this);
    }
}
