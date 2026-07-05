using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_3
{
    internal class Cube
    {
        double side;
        double volume;
        public Cube(double s) { 
            side = s;
            volume = s * s * s;
        }

        public void displayVolume()
        {
            Console.WriteLine($"Volume is {volume}");
        }
    }
}
