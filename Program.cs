using EF_Core_A03.Context;
using EF_Core_A03.Models;
using Microsoft.EntityFrameworkCore;

namespace EF_Core_A03;

internal class Program
{
    static void Main()
    {
        var context = new CompanyContext();

        #region MappingTPH

        //PartTimeEmployee partTimeEmployee = new()
        //{
        //    Name = "John Doe",
        //    Email = "John123@gmail.com",
        //    Address = "123 Main St",
        //    HourlyRate = 20.5m,
        //    HoursWorked = 120
        //};

        //FullTimeEmployee fullTimeEmployee = new()
        //{
        //    Name = "Jane Smith",
        //    Email = "Jane456@gmail.com",
        //    Address = "456 Elm St",
        //    MonthlySalary = 5000m
        //};

        //Employee employee = new()
        //{
        //    Name = "Mike Johnson",
        //    Email = "Mike789@gmail.com",
        //    Address = "789 Oak St"
        //};

        //context.SaveChanges();

        //context.Set<Employee>().AddRange(employee, partTimeEmployee, fullTimeEmployee);

        #endregion

        #region Adding Data && Related Data
        //var dept1 = new Department { Name = "Human Resources" };
        //var dept2 = new Department { Name  = "HCI" };
        //var dept3 = new Department { Name = "IT" };

        //var employees = new List<Employee>
        //{
        //    new() { Name = "Alice Johnson", Email  = "Alice@gmail.com", Address = "123 Main St" },
        //    new() { Name = "Johnson", Email  = "Johnson@gmail.com", Address = "456 Main St" },
        //    new() { Name = "Tamer", Email  = "Tamer@gmail.com", Address = "789 Main St" },

        //};

        //// Way 1: Adding Employees to Department
        //dept1.Employees = employees;
        //context.Departments.Add(dept1);
        //context.SaveChanges();

        //// Way 2: Assigning Department to Employees
        //employees[0].Department = dept2;
        //employees[1].Department = dept2;
        //employees[2].Department = dept2;
        //context.Employees.AddRange(employees);
        //context.SaveChanges();

        //// Way 3: Using Foreign Key
        //employees[0].DepartmentId = 1;
        //employees[1].DepartmentId = 1;
        //employees[2].DepartmentId = 1;

        #endregion

        #region Data Seeding && Migration

        //if (context.Database.GetPendingMigrations().Any())
        //    context.Database.Migrate();

        //if (context?.Employees.Count() == 0)
        //{
        //    var dept1 = new Department { Name = "Human Resources" };
        //    var employees = new List<Employee>
        //    {
        //        new() { Name = "Alice Johnson", Email  = "Alice@gmail.com", Address = "123 Main St" },
        //        new() { Name = "Johnson", Email  = "Johnson@gmail.com", Address = "456 Main St" },
        //        new() { Name = "Tamer", Email  = "Tamer@gmail.com", Address = "789 Main St" }
        //    };

        //    dept1.Employees = employees;
        //    context.Departments.Add(dept1);
        //    context.SaveChanges();
        //}

        #endregion

        #region Getting Data && Related Data

        ///// 1. Explicit Loading
        //// reference loading
        //var emp = context.Employees.First();
        //context.Entry(emp).Reference(e => e.Department).Load();
        //// collection loading
        //var dept = context.Departments.First();
        //context.Entry(dept).Collection(d=>d.Employees).Load();

        ///// 2. Eager Loading => Join
        //// using Include method
        //var emp2 = context.Employees
        //    .Include(e => e.Department)
        //    .First();
        //// using projection with Select
        //var emp3 = context.Employees
        //    .Select(e => new
        //    {
        //        e.Name,
        //        e.Email,
        //        DepartmentName = e.Department!.Name ?? "NA"
        //    })
        //    .First();

        ///// 3. Lazy Loading
        //var emp4 = context.Employees.First();
        //Console.WriteLine($"Name: {emp4.Name}, DepartmentName: {emp4.Department?.Name}");

        #endregion


        Console.ReadKey();
    }
}
