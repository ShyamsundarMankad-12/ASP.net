using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_4
{
    internal class GroceryStock : IInventoryManager
    {
        public void addInventory()
        {
            Console.WriteLine("Add Stock:- ");
            int s = Convert.ToInt32(Console.ReadLine());

            if(s < 0)
            {
                throw new Exception("Stock Can not be negetive");
            }

        }
    }
}
