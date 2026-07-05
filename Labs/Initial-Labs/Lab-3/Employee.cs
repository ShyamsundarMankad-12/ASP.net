using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Lab_3
{
    internal class Employee
        

    {
        int id;
        String name;
        String department;
        String designation;
        double salary;
        public void GetEmpDetails()
        {
            Console.Write("Add Name:- ");
            name = Console.ReadLine();

            Console.WriteLine("Add Age:- ");
            salary = Convert.ToDouble(Console.ReadLine());


            Console.WriteLine("Add Salary:- ");
            id = Convert.ToInt32(Console.ReadLine());


            Console.WriteLine("Add Department:- ");
            department = Console.ReadLine();


            Console.WriteLine("Add Designation:- ");
            designation = Console.ReadLine();


        }

        public void DisplayEmpDetails()
        {
            Console.WriteLine($"Id:- {id}");
            Console.WriteLine($"Name:- {name}");
            Console.WriteLine($"Salary:- {salary}");
            Console.WriteLine($"Department:- {department}");
            Console.WriteLine($"Designation:- {designation}");
        }
    }
}
