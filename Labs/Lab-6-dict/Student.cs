using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_6_dict
{
    internal class Student
    {
        int id;
        String name;
        int math;
        int phy;
        int chem;
        public Student(string name, int id,int math, int phy, int chem)
        {
            this.name = name;
            this.id = id;
            this.math = math;
            this.phy = phy;
            this.chem = chem;
        }
    }
}
