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
/* OUT PUT

Enter doctor Id
101
Enter doctor name
john
Enter doctor age
55
Enter doctor Fee
500
Enter doctor address
hyd
Doctor ID is : 101
Doctor Name  : john
Doctor Fees : 500
Doctor Age : 55
Doctor Doctor Address: hyd
*/