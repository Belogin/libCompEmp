using libCompEmp;

namespace CEConsole;

public static class ViewUtils
{
    private const string Separator = "═══════════════════════════════════════";

    public static void PrintHeader(string title)
    {
        // при перенаправленном выводе Console.Clear() падает
        if (!Console.IsOutputRedirected)
            Console.Clear();

        Console.WriteLine(Separator);
        Console.WriteLine($"  {title}");
        Console.WriteLine(Separator);
    }

    public static void PrintCompanyInfo(Company company)
    {
        Console.WriteLine($"[ID: {company.Id}] {company.Name} (сотрудников: {company.Employees.Count})");
    }

    public static void PrintEmployeeInfo(Employee employee)
    {
        string companyName = employee.Company?.Name ?? "Не назначена";
        Console.WriteLine($"  [Emp.ID: {employee.Id}] {employee.Name} → Компания: [{companyName}] (CompanyId: {employee.CompanyId})");
    }

    public static void PrintSeparator()
    {
        Console.WriteLine(Separator);
    }

    public static void PrintMessage(string message)
    {
        Console.WriteLine(message);
    }

    public static void PrintError(string message)
    {
        Console.WriteLine($"Ошибка: {message}");
    }

    public static void Pause()
    {
        Console.WriteLine();
        Console.Write("Нажмите Enter для продолжения...");
        Console.ReadLine();
    }
}
