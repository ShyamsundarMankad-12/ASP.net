using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_3
{
    internal class Car
    {

        String make;
        int year;
        String model;
        double horsepower;
        String fuelType;

        public Car(String make , int year, String model, double horsepower, String fuelType) { 
            this.make = make;
            this.year = year;
            this.model = model;
            this.fuelType = fuelType;
            this.horsepower = horsepower;
        }

        public void display()
        {
            Console.WriteLine($"Model:- {model}");
            Console.WriteLine($"Year:- {year}");
            Console.WriteLine($"Make:- {make}");
            Console.WriteLine($"Fuel Type:- {fuelType}");
            Console.WriteLine($"Horsepower:- {horsepower}");
        }
    }
}
