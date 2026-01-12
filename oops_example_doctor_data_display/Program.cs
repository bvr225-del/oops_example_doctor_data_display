using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oops_example_doctor_data_display
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Creating objects
            doctor d = new doctor();
            d.GetDoctorDetails();
            d.DisplayDoctorDetails();
            Console.ReadLine();
        }
    }
}
