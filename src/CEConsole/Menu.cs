using libCompEmp;

namespace CEConsole;

public class Menu
{
    private readonly Repository _repository;

    public Menu()
    {
        _repository = AppContextInitializer.CreateRepository();
    }

    public void Run()
    {
        bool isRunning = true;

        while (isRunning)
        {
            ViewUtils.PrintHeader("Менеджмент компаний и сотрудников");
            Console.WriteLine("1. Управление компаниями");
            Console.WriteLine("2. Управление сотрудниками");
            Console.WriteLine("3. Просмотр данных");
            Console.WriteLine("4. Очистка всех данных");
            Console.WriteLine("5. Выход");

            int choice = ConsoleInput.ReadInt("Выберите пункт: ");

            switch (choice)
            {
                case 1:
                    ShowCompaniesMenu();
                    break;
                case 2:
                    ShowEmployeesMenu();
                    break;
                case 3:
                    ShowAllData();
                    break;
                case 4:
                    ClearAllData();
                    break;
                case 5:
                    isRunning = false;
                    ViewUtils.PrintMessage("Завершение работы...");
                    break;
                default:
                    ViewUtils.PrintError("Неверный пункт меню.");
                    ViewUtils.Pause();
                    break;
            }
        }
    }

    private void ShowCompaniesMenu()
    {
        bool inSubmenu = true;

        while (inSubmenu)
        {
            ViewUtils.PrintHeader("Управление компаниями");
            Console.WriteLine("1. Добавить компанию");
            Console.WriteLine("2. Показать список компаний");
            Console.WriteLine("3. Обновить компанию");
            Console.WriteLine("4. Удалить компанию");
            Console.WriteLine("5. Назад");

            int choice = ConsoleInput.ReadInt("Выберите пункт: ");

            switch (choice)
            {
                case 1:
                    AddCompany();
                    break;
                case 2:
                    ListCompanies();
                    break;
                case 3:
                    UpdateCompany();
                    break;
                case 4:
                    RemoveCompany();
                    break;
                case 5:
                    inSubmenu = false;
                    break;
                default:
                    ViewUtils.PrintError("Неверный пункт меню.");
                    ViewUtils.Pause();
                    break;
            }
        }
    }

    private void ShowEmployeesMenu()
    {
        bool inSubmenu = true;

        while (inSubmenu)
        {
            ViewUtils.PrintHeader("Управление сотрудниками");
            Console.WriteLine("1. Добавить сотрудника");
            Console.WriteLine("2. Показать сотрудников");
            Console.WriteLine("3. Обновить сотрудника");
            Console.WriteLine("4. Удалить сотрудника");
            Console.WriteLine("5. Назад");

            int choice = ConsoleInput.ReadInt("Выберите пункт: ");

            switch (choice)
            {
                case 1:
                    AddEmployee();
                    break;
                case 2:
                    ListEmployees();
                    break;
                case 3:
                    UpdateEmployee();
                    break;
                case 4:
                    RemoveEmployee();
                    break;
                case 5:
                    inSubmenu = false;
                    break;
                default:
                    ViewUtils.PrintError("Неверный пункт меню.");
                    ViewUtils.Pause();
                    break;
            }
        }
    }

    private void AddCompany()
    {
        ViewUtils.PrintHeader("Добавление компании");
        string? name = ConsoleInput.ReadString("Введите название компании: ");

        if (string.IsNullOrWhiteSpace(name))
        {
            ViewUtils.PrintError("Название компании не может быть пустым.");
            ViewUtils.Pause();
            return;
        }

        try
        {
            var company = _repository.AddCompany(name.Trim());
            if (company is null)
                ViewUtils.PrintError("Не удалось создать компанию.");
            else
                ViewUtils.PrintMessage($"Компания '{company.Name}' создана с ID {company.Id}.");
        }
        catch (Exception ex)
        {
            ViewUtils.PrintError(ex.Message);
        }

        ViewUtils.Pause();
    }

    private void ListCompanies()
    {
        ViewUtils.PrintHeader("Список компаний");
        var companies = _repository.GetCompanies().ToList();

        if (companies.Count == 0)
        {
            ViewUtils.PrintMessage("Компании отсутствуют.");
        }
        else
        {
            foreach (var company in companies)
            {
                ViewUtils.PrintCompanyInfo(company);
            }
        }

        ViewUtils.Pause();
    }

    private void UpdateCompany()
    {
        ViewUtils.PrintHeader("Обновление компании");
        int id = ConsoleInput.ReadInt("Введите ID компании: ");

        if (id <= 0)
        {
            ViewUtils.PrintError("ID должен быть положительным числом.");
            ViewUtils.Pause();
            return;
        }

        var existing = _repository.GetCompany(id);
        if (existing is null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            ViewUtils.Pause();
            return;
        }

        string? newName = ConsoleInput.ReadString($"Введите новое название (текущее '{existing.Name}'): ");
        if (string.IsNullOrWhiteSpace(newName))
        {
            ViewUtils.PrintError("Название не может быть пустым.");
            ViewUtils.Pause();
            return;
        }

        try
        {
            var updated = _repository.UpdateCompany(new Company(newName.Trim(), existing.Id));
            if (updated is not null)
                ViewUtils.PrintMessage("Компания успешно обновлена.");
            else
                ViewUtils.PrintError("Компания не найдена.");
        }
        catch (Exception ex)
        {
            ViewUtils.PrintError(ex.Message);
        }

        ViewUtils.Pause();
    }

    private void RemoveCompany()
    {
        ViewUtils.PrintHeader("Удаление компании");
        int id = ConsoleInput.ReadInt("Введите ID компании: ");

        if (id <= 0)
        {
            ViewUtils.PrintError("ID должен быть положительным числом.");
            ViewUtils.Pause();
            return;
        }

        var company = _repository.GetCompany(id);
        if (company is null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            ViewUtils.Pause();
            return;
        }

        if (!ConsoleInput.Confirm($"Подтвердите удаление компании '{company.Name}' (y/n): "))
        {
            ViewUtils.PrintMessage("Действие отменено.");
            ViewUtils.Pause();
            return;
        }

        _repository.RemoveCompany(company);
        ViewUtils.PrintMessage("Компания и связанные сотрудники удалены.");
        ViewUtils.Pause();
    }

    private void AddEmployee()
    {
        ViewUtils.PrintHeader("Добавление сотрудника");
        int companyId = ConsoleInput.ReadInt("Введите ID компании: ");

        if (companyId <= 0)
        {
            ViewUtils.PrintError("ID должен быть положительным числом.");
            ViewUtils.Pause();
            return;
        }

        var company = _repository.GetCompany(companyId);
        if (company is null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            ViewUtils.Pause();
            return;
        }

        string? name = ConsoleInput.ReadString("Введите имя сотрудника: ");
        if (string.IsNullOrWhiteSpace(name))
        {
            ViewUtils.PrintError("Имя сотрудника не может быть пустым.");
            ViewUtils.Pause();
            return;
        }

        var employee = _repository.AddEmployee(name.Trim(), company);
        if (employee is null)
            ViewUtils.PrintError("Не удалось добавить сотрудника.");
        else
            ViewUtils.PrintMessage($"Сотрудник '{employee.Name}' добавлен в '{company.Name}' с ID {employee.Id}.");

        ViewUtils.Pause();
    }

    private void ListEmployees()
    {
        ViewUtils.PrintHeader("Список сотрудников компании");
        int companyId = ConsoleInput.ReadInt("Введите ID компании: ");

        if (companyId <= 0)
        {
            ViewUtils.PrintError("ID должен быть положительным числом.");
            ViewUtils.Pause();
            return;
        }

        var company = _repository.GetCompany(companyId);
        if (company is null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            ViewUtils.Pause();
            return;
        }

        var employees = _repository.GetEmployees(company).ToList();
        ViewUtils.PrintCompanyInfo(company);

        if (employees.Count == 0)
        {
            ViewUtils.PrintMessage("  Сотрудников нет.");
        }
        else
        {
            foreach (var emp in employees)
            {
                ViewUtils.PrintEmployeeInfo(emp);
            }
        }

        ViewUtils.Pause();
    }

    private void UpdateEmployee()
    {
        ViewUtils.PrintHeader("Обновление сотрудника");
        int companyId = ConsoleInput.ReadInt("Введите ID компании: ");

        if (companyId <= 0)
        {
            ViewUtils.PrintError("ID компании должен быть положительным числом.");
            ViewUtils.Pause();
            return;
        }

        var company = _repository.GetCompany(companyId);
        if (company is null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            ViewUtils.Pause();
            return;
        }

        int employeeId = ConsoleInput.ReadInt("Введите ID сотрудника: ");
        if (employeeId <= 0)
        {
            ViewUtils.PrintError("ID сотрудника должен быть положительным числом.");
            ViewUtils.Pause();
            return;
        }

        var existing = _repository.GetEmployee(employeeId, companyId);
        if (existing is null)
        {
            ViewUtils.PrintError("Сотрудник не найден.");
            ViewUtils.Pause();
            return;
        }

        string? newName = ConsoleInput.ReadString($"Введите новое имя (текущее '{existing.Name}'): ");
        if (string.IsNullOrWhiteSpace(newName))
        {
            ViewUtils.PrintError("Имя не может быть пустым.");
            ViewUtils.Pause();
            return;
        }

        try
        {
            var updated = _repository.UpdateEmployee(new Employee(newName.Trim(), existing.Id, company), company);
            if (updated is not null)
                ViewUtils.PrintMessage("Данные сотрудника обновлены.");
            else
                ViewUtils.PrintError("Сотрудник не найден.");
        }
        catch (Exception ex)
        {
            ViewUtils.PrintError(ex.Message);
        }

        ViewUtils.Pause();
    }

    private void RemoveEmployee()
    {
        ViewUtils.PrintHeader("Удаление сотрудника");
        int companyId = ConsoleInput.ReadInt("Введите ID компании: ");

        if (companyId <= 0)
        {
            ViewUtils.PrintError("ID компании должен быть положительным числом.");
            ViewUtils.Pause();
            return;
        }

        var company = _repository.GetCompany(companyId);
        if (company is null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            ViewUtils.Pause();
            return;
        }

        int employeeId = ConsoleInput.ReadInt("Введите ID сотрудника: ");
        if (employeeId <= 0)
        {
            ViewUtils.PrintError("ID сотрудника должен быть положительным числом.");
            ViewUtils.Pause();
            return;
        }

        var employee = _repository.GetEmployee(employeeId, companyId);
        if (employee is null)
        {
            ViewUtils.PrintError("Сотрудник не найден.");
            ViewUtils.Pause();
            return;
        }

        if (!ConsoleInput.Confirm($"Подтвердите удаление сотрудника '{employee.Name}' (y/n): "))
        {
            ViewUtils.PrintMessage("Действие отменено.");
            ViewUtils.Pause();
            return;
        }

        _repository.RemoveEmployee(employee, company);
        ViewUtils.PrintMessage("Сотрудник удалён.");
        ViewUtils.Pause();
    }

    private void ShowAllData()
    {
        ViewUtils.PrintHeader("Просмотр данных");
        var companies = _repository.GetCompanies().ToList();
        Console.WriteLine($"Всего компаний: {companies.Count}");
        Console.WriteLine();

        foreach (var company in companies)
        {
            ViewUtils.PrintCompanyInfo(company);
            foreach (var employee in company.Employees)
            {
                ViewUtils.PrintEmployeeInfo(employee);
            }
            Console.WriteLine();
        }

        ViewUtils.Pause();
    }

    private void ClearAllData()
    {
        ViewUtils.PrintHeader("Очистка всех данных");

        if (!ConsoleInput.Confirm("Вы уверены, что хотите очистить все данные? (y/n): "))
        {
            ViewUtils.PrintMessage("Действие отменено.");
            ViewUtils.Pause();
            return;
        }

        // удаляем через RemoveCompany, чтобы разорвать ссылки у сотрудников
        foreach (var company in _repository.Context.Companies.ToList())
        {
            _repository.RemoveCompany(company);
        }

        ViewUtils.PrintMessage("Все данные успешно очищены.");
        ViewUtils.Pause();
    }
}
