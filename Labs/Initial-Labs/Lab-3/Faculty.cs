using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_3
{
    internal class Faculty
    {
        int id;
        int weight;
        int height;
        String name;
        int age;

        public void getFacultyDetails()
        {
            Console.Write("Add Name:- ");
            name = Console.ReadLine();

            Console.WriteLine("Add Age:- ");
            age = Convert.ToInt32(Console.ReadLine());


            Console.WriteLine("Add id:- ");
            id = Convert.ToInt32(Console.ReadLine());


            Console.WriteLine("Add Height:- ");
            height = Convert.ToInt32(Console.ReadLine());


            Console.WriteLine("Add Weight:- ");
            weight = Convert.ToInt32(Console.ReadLine());


        }

        public void displayDetails()
        {
            Console.WriteLine($"Id:- {id}");
            Console.WriteLine($"Name:- {name}");
            Console.WriteLine($"Age:- {age}");
            Console.WriteLine($"Height:- {height}");
            Console.WriteLine($"Weight:- {weight}");
        }




    }
   
}
