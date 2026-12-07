using libCompEmp;

namespace CEConsole;

public static class AppContextInitializer
{
    public static Repository CreateRepository()
    {
        // один общий контекст на все приложение
        var context = new ApplicationContext();
        var repository = new Repository(context);
        var factory = new CEFactory(repository);

        repository.FactoryRegistration(factory);

        return repository;
    }
}
