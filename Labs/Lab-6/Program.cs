using System.Runtime.InteropServices.Java;
using System.Security.Cryptography;
using System.Xml.Serialization;

namespace Lab_6
{
    internal class Program

    {
        static List<Student> students = new List<Student>();
        static void Main(string[] args)
        {
         
            Console.WriteLine("Enter 1 to add\n2 to delete\n3 to display\n4 to search\n5 to update");
            int choice = 0;
        
            do
            {
                Console.WriteLine("Enteer Choice:- ");
                 choice = Convert.ToInt32(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        AddStudent();
                        break;
                    case 2:
                        deleteStudent();
                        break;
                    case 3:
                        displayStudent();
                        break;
                    case 4:
                        searchStudent();
                        break;
                    case 5:
                        updateStudent();
                        break;


                        
                    

                        
                }
                
            }
            while (choice != 6);

        }

        public static void AddStudent()
        {
            Console.WriteLine("Enter Details name,makrs,rno");
            String name = Console.ReadLine();
            int m = Convert.ToInt32(Console.ReadLine());
            int rn = Convert.ToInt32(Console.ReadLine());
            students.Add(new Student(name, rn, m));
        }
        public static void deleteStudent()
        {
            Console.WriteLine("Enter rno to delete Student:- ");
            int id = Convert.ToInt32(Console.ReadLine());
            Student ds = students.Find(s=> s.rollNo  == id);
            students.Remove(ds);
        }
        public static  void searchStudent()
        {
            Console.WriteLine("Enter rno to search Student:- ");
            int id = Convert.ToInt32(Console.ReadLine());
            Student ds = students.Find(s => s.rollNo == id);
            Console.WriteLine($"Name:- {ds.name} RollNo:- {ds.rollNo} Marks:- {ds.marks}");
        }
        public static void displayStudent()
        {
            foreach (Student s in students)
            {
                Console.WriteLine($"Name:- {s.name} RollNo:- {s.rollNo} Marks:- {s.marks}");
                Console.Write("\n");
            }
        }
        public static void updateStudent()
        {
            Console.WriteLine("Enter rno to update Student:- ");
            int id = Convert.ToInt32(Console.ReadLine());
            Student ds = students.Find(s => s.rollNo == id);
            Console.WriteLine("Enter Name to Update:- ");
            String s = Console.ReadLine();
            ds.name = s;
            Console.WriteLine($"Name:- {ds.name} RollNo:- {ds.rollNo} Marks:- {ds.marks}");
        }
    }
}
