using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_4
{
    internal class InPatientBilling : Billing
    {
        public override void calculateBill()
        {
            Console.WriteLine("Inpatient Billing Overrided");
        }
    }
}
