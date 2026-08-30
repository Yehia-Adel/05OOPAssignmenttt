using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThirdOOPAssignment
{
    internal class Driver : DeliveryCenter
    {
        public Driver(
            int driverID,
            string fullName,
            int phoneNumber) 
        {
            DriverID= driverID;
            FullName= fullName;
            PhoneNumber= phoneNumber;
        }

        public Driver (int size, string centerName) :base (size, centerName) { }

        public int DriverID { get; set; }
        public string FullName { get; set; }
        public int PhoneNumber { get; set; }


    }
}
