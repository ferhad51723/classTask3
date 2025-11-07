using System;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

public abstract class Product
{
    static private int _GlobalId = 0;

    private int _Id;
    public int Id
    {
        get { return _Id; }
    }

    private string _Name;
    public string Name;

    private double _Price;
    public double Price;

    private int _Count;
    public int Count { get; protected set; }


    public double TotalInCome { get; protected set; }

    public Product(string name, double price, int count)
    {
        _GlobalId++;
        _Id = _GlobalId;
        Name = name;
        Price = price;
        Count = count;
    }
    public abstract void Sell();
    public abstract void ShowInfo();

}

public class Book :Product
{
    public string AuthorName { get; set; }    
    public int PageCount { get; set; }

    List<Book> books = new List<Book>();

    public Book(string name, double price, int count, string authorName, int pageCount)
        : base(name, price, count)
    {
        if (string.IsNullOrWhiteSpace(name) ||
            price <= 0 ||
            string.IsNullOrWhiteSpace(authorName) ||
            pageCount <= 0)
        {
            throw new ArgumentException("Name, price, authorName və pageCount dəyərləri düzgün olmalıdır.");
        }

        AuthorName = authorName;
        PageCount = pageCount;
    }

    public override void Sell()
    {
        if (Count == 0)
        {
            throw new ProductCountIsZeroException();
        }

        Count--;
        TotalInCome += Price;
        Console.WriteLine($"{Name} satıldı. Qalan say: {Count}");
    }

    public override void ShowInfo()
    {
        Console.WriteLine($"Id: {Id}");
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Author: {AuthorName}");
        Console.WriteLine($"Page Count: {PageCount}");
        Console.WriteLine($"Price: {Price}");
        Console.WriteLine($"Count: {Count}");
        Console.WriteLine($"Total Income: {TotalInCome}");
    }
}

public class ProductCountIsZeroException : Exception
{
    public ProductCountIsZeroException()
        : base("Product count is zero. Cannot sell any more items.") { }
}

public class CapacityLimitException : Exception
{
    public CapacityLimitException() : base("Department capacity limit exceeded!") { }
}

public class EmployeeAlreadyExistsException : Exception
{
    public EmployeeAlreadyExistsException() : base("Employee with this email already exists!") { }
}

public class NotFoundException : Exception
{
    public NotFoundException() : base("Employee not found!") { }
}


public abstract class Person
{
    private static int _GlobalId = 0;
    public int Id { get; }

    public string Name { get; set; }
    public string Surname { get; set; }
    public int Age { get; set; }

    public Person(string name, string surname, int age)
    {
        if (string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(surname) ||
            age <= 0)
        {
            throw new ArgumentException("Name, surname, age dogru olmalidir.");
        }

        Id = ++_GlobalId;
        Name = name;
        Surname = surname;
        Age = age;
    }

    public abstract void ShowInfo();
}

public class Employee : Person
{
    public double Salary { get; set; }
    public string Email { get; set; }

    public Employee(string name, string surname, int age, double salary, string email)
        : base(name, surname, age)
    {
        if (salary <= 0 || string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Salary və email dəyərləri düzgün olmalıdır.");

        Salary = salary;
        Email = email;
    }

    public override void ShowInfo()
    {
        Console.WriteLine($"Id: {Id}");
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Surname: {Surname}");
        Console.WriteLine($"Age: {Age}");
        Console.WriteLine($"Salary: {Salary}");
        Console.WriteLine($"Email: {Email}");
    }
}

public class Department {
    public int EmployeeLimit { get; set; }
    private List<Employee> Employees { get; set; }

    public Department(int employeeLimit)
    {
        if (employeeLimit <= 0)
            

        EmployeeLimit = employeeLimit;
        Employees = new List<Employee>();
    }

    private bool IsExistsEmployee(Predicate<Employee> predicate)
    {
        return Employees.Exists(predicate);
    }

    public void AddEmployee(Employee employee)
    {
        if (IsExistsEmployee(e => e.Email == employee.Email))
            

        if (Employees.Count >= EmployeeLimit)
            {
                Employees.Add(employee);
            }
    }

    public List<Employee> GetAllEmployees()
    {
        return new List<Employee>(Employees);
    }

    public List<Employee> FilterEmployeesBySalary(double minSalary, double maxSalary)
    {
        return Employees.Where(e => e.Salary >= minSalary && e.Salary <= maxSalary).ToList();
    }

    public Employee GetEmployeeById(int? id)
    {
        if (id == null)
            throw new NullReferenceException("Id null ola bilməz.");

        Employee emp = Employees.FirstOrDefault(e => e.Id == id);

        if (emp == null)
            throw new Exception("Employee tapılmadı.");

        return emp;
    }


    public void DeleteEmployeeById(int? id)
    {
        if (id == null)
            throw new NullReferenceException("Id null ola bilməz.");

        Employee emp = Employees.FirstOrDefault(e => e.Id == id);

        if (emp == null)


        Employees.Remove(emp);
        Console.WriteLine($"{emp.Name} (Id: {emp.Id}) silindi.");
    }

    public void EditEmployeeEmail(int? id, string email)
    {
        if (id == null || string.IsNullOrWhiteSpace(email))
            throw new NullReferenceException("Id və email null ola bilməz.");

        Employee emp = Employees.FirstOrDefault(e => e.Id == id);

        if (emp == null)
        {
            Console.WriteLine("Bele bir employee yoxdu");
        }

        emp.Email = email;
    }
}

enum Currency
{
    USD,
    Euro,
    TRY
}

class Program
{
    private static void Exchange(Enum curr, double azn)
    {
        if(!(Enum.IsDefined(typeof(Currency), curr)))
        {
            Console.WriteLine("bele bir valyuta yoxdur.");
            return;
        }
        switch (curr)
        {
            case Currency.USD:
                Console.WriteLine(0.59*azn);
                break;
        }
    }
    static void Main(string[] args)
    {
        
    }
}
