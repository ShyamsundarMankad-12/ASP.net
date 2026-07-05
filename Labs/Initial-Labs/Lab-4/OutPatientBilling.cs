using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_4
{
    public  class OutPatientBilling : Billing
    {
        public override void calculateBill()
        {
            Console.WriteLine("OutPatient Billing Overrided");
        }
    }
}
