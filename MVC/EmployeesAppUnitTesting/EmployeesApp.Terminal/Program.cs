//using EmployeesApp.Application.Employees.Services;
//using EmployeesApp.Domain.Entities;
//using EmployeesApp.Infrastructure.Persistance;
//using EmployeesApp.Infrastructure.Persistance.Repositories;

//namespace EmployeesApp.Terminal;
//internal class Program
//{
//    static readonly EmployeeService employeeService = new(new EmployeeRepository());

//    static void Main(string[] args)
//    {

//        ListAllEmployees();
//        ListEmployee(562);
//    }

//    private static void ListAllEmployees()
//    {
//        foreach (var item in employeeService.GetAll())
//            Console.WriteLine(item.Name);

//        Console.WriteLine("------------------------------");
//    }

//    private static void ListEmployee(int employeeID)
//    {
//        Employee? employee;

//        try
//        {
//            employee = employeeService.GetById(employeeID);
//            Console.WriteLine($"{employee?.Name}: {employee?.Email}");
//            Console.WriteLine("------------------------------");
//        }
//        catch (ArgumentException e)
//        {
//            Console.WriteLine($"EXCEPTION: {e.Message}");
//        }
//    }
//}

using EmployeesApp.Application.Employees.Services;
using EmployeesApp.Infrastructure.Persistance;
using EmployeesApp.Infrastructure.Persistance.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace EmployeesApp.Terminal;

internal class Program
{
    static void Main(string[] args)
    {
        using var host = CreateHostBuilder().Build();

        // Create a service scope to use scoped services like DbContext
        using var scope = host.Services.CreateScope();
        var services = scope.ServiceProvider;

        var employeeService = services.GetRequiredService<EmployeeService>();

        ListAllEmployees(employeeService);
        ListEmployee(employeeService, 562);
    }

    static IHostBuilder CreateHostBuilder() =>
        Host.CreateDefaultBuilder()
            .ConfigureServices((_, services) =>
            {
                services.AddDbContext<ApplicationContext>(options =>
                    options.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=EmployeeAppDB;Trusted_Connection=True;"));

                services.AddScoped<EmployeeService>();
                services.AddScoped<EmployeeRepository>();
                services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            });

    private static void ListAllEmployees(EmployeeService service)
    {
        foreach (var employee in service.GetAll())
            Console.WriteLine(employee.Name);

        Console.WriteLine("------------------------------");
    }

    private static void ListEmployee(EmployeeService service, int employeeID)
    {
        try
        {
            var employee = service.GetById(employeeID);
            Console.WriteLine($"{employee.Name}: {employee.Email}");
        }
        catch (ArgumentException e)
        {
            Console.WriteLine($"EXCEPTION: {e.Message}");
        }

        Console.WriteLine("------------------------------");
    }
}
