using System.ComponentModel;
using static Assignment_10._2.Program;

namespace Assignment_10._2
{
    //Various exercises to practive LINQ
    //Status: Complete Assignments 10.2.1 thorugh 10.2.4
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Assignment1();            
            Console.WriteLine();            
            Assignment2();
            Console.WriteLine();
            Assignment3();
            Console.WriteLine();
            Assignment4();
            
            Console.ReadKey();
        }

        //Write a program in C# Sharp to find positive numbers
        //from a list of numbers using where conditions in LINQ Query.
        public static void Assignment1()
        {
            int[] assignment1 = { 2, -1, 3, -3, 10, -200 };
            var posNums = from nums in assignment1
                          where nums > 0
                          select nums;
            Console.WriteLine("Assignment1: Positive values from { 2, -1, 3, -3, 10, -200 }");
            foreach (int num in posNums)
            {
                Console.Write(num + " ");
            }
            Console.WriteLine();
        }

        //Write a program to create a list of employees. Consider a hard coded list.
        //Display all employees who have salary more than $5000 and age < 30.
        public class Employee
        {
            public int EmployeeID {  get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public uint Age { get; set; }
            public decimal Salary { get; set; }

        }
        public static void Assignment2()
        {
            List<Employee> employees = new List<Employee>();
            employees.Add(new Employee { EmployeeID = 1, FirstName = "Spider", LastName = "Man", Age = 19, Salary = 2000 });
            employees.Add(new Employee { EmployeeID = 2, FirstName = "Iron", LastName = "Man", Age = 45, Salary = 10000 });
            employees.Add(new Employee { EmployeeID = 3, FirstName = "The", LastName = "Hulk", Age = 29, Salary = 5300 });
            employees.Add(new Employee { EmployeeID = 4, FirstName = "Wonder", LastName = "Woman", Age = 27, Salary = 6000 });
            employees.Add(new Employee { EmployeeID = 5, FirstName = "Hawk", LastName = "Eye", Age = 25, Salary = 3000 });

            var filtered = employees.FindAll(employee => employee.Salary > 5000 && employee.Age < 30);

            Console.WriteLine("Assignment2: Employees under 30 with salaries greater the $5000:");
            foreach (var name in filtered)
            {
                Console.WriteLine($"ID:{name.EmployeeID}, {name.FirstName} {name.LastName}, Age: {name.Age}, Salary: ${name.Salary}");
            }
            Console.WriteLine();
        }

        //Write a program in C# Sharp to find a string that starts and ends with a specific character.
        public static void Assignment3()
        {
            string[] cityList = { "ROME", "LONDON", "NAIROBI", "CALIFORNIA", "ZURICH", 
                                  "NEW DELHI", "AMSTERDAM", "ABU DHABI", "PARIS" };
            var cities = from city in cityList
                         where city[0] == 'A' && city[city.Length - 1] == 'M'
                         select city;
            Console.WriteLine($"The city/cities that start with A and end with M are:");
            foreach (var city in cities)
            {
                Console.WriteLine(city);
            }
            Console.WriteLine();
        }

        //Write a program in C# to create a list of numbers and display numbers greater than 80.
        public static void Assignment4()
        {
            int[] numList = { 55, 200, 740, 76, 230, 482, 95 };

            var nums = from num in numList
                       where num > 80
                       select num;

            Console.WriteLine("The values greater than 80 in { 55, 200, 740, 76, 230, 482, 95 } are:");
            foreach (var num in nums)
            {
                Console.Write(num + " ");
            }
            Console.WriteLine();
        }

    }
}
