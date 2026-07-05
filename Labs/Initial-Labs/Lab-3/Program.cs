using System.Xml.Linq;

namespace Lab_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Faculty f1 = new Faculty();
            //f1.getFacultyDetails();
            //f1.displayDetails();
            //Cube c1 = new Cube(9.0);
            //c1.displayVolume();

            Employee[] eps = new Employee[5];

            for(int i = 0; i < eps.Length; i++)
            {
                eps[i] = new Employee();
                eps[i].GetEmpDetails();
                eps[i].DisplayEmpDetails();
            }
            

            //Console.Write("Add Model:- ");
            //String model = Console.ReadLine();

            //Console.WriteLine("Add Make:- ");
            //String make = Console.ReadLine();


            //Console.WriteLine("Add Year:- ");
            //int year = Convert.ToInt32(Console.ReadLine());


            //Console.WriteLine("Add FualType:- ");
            //String Fualtype = Console.ReadLine();


            //Console.WriteLine("Add HorsePower:- ");
            //double hp = Convert.ToDouble(Console.ReadLine());

            //Car c1 = new Car(make, year, model, hp, Fualtype);
            //c1.display();

        }
    }
}
