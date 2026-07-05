using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Lab_5
{
    class InvalidMarks : Exception
    {
        public InvalidMarks(string message) : base (message) { }
    }
    class InsufficientBalanceException : Exception
    {
        public InsufficientBalanceException(string message)
            : base(message)
        {
        }
    }
    public class BankAccount 
    {
        int balance=5000;
        int accountNo;

        
        public void Withdraw()
        {
            try
            {
                Console.WriteLine("Enter Ammount to Withdraw:- ");
                int wa = Convert.ToInt32(Console.ReadLine());

                if (balance - wa < 0)
                {
                    throw new InsufficientBalanceException("Insufficient Balance:- ");
                }
            }
            catch (InsufficientBalanceException ex)
            {
                Console.WriteLine(ex.Message);
            }
            
        }
    }

    internal class Student
    {
        int id;
        String name;
        int marks;  

        public void getMarks()
        {
            try
            {
                Console.WriteLine("Enter Marks of student:- ");
                int marks = Convert.ToInt32(Console.ReadLine());
                if(marks<0 || marks > 100)
                {
                    throw new InvalidMarks("Marks not in Range");
                }
            }
            catch (InvalidMarks ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine("Programm Completed");
            }
        }
    }
}
