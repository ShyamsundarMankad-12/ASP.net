using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_4
{
    internal class doctor : staff
    {
        int allowences = 1200;
        public void Bill()
        {
            Console.WriteLine($"Total Bill is = {base.bp + allowences}");
        }
    }
}
