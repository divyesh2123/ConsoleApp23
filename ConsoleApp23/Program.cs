// See https://aka.ms/new-console-template for more information
using ConsoleApp23.Models;

Console.WriteLine("Hello, World!");

ApplicationDbContext applicationDbContext = new ApplicationDbContext();

var d =  from a in applicationDbContext.Departments
         join b in applicationDbContext.Employees
         on a.Id equals b.DepartmentId
         select new {a.Name,Ename= b.Name};


foreach (var item in d)
{
    Console.WriteLine(item.Name + " " + item.Ename);
}