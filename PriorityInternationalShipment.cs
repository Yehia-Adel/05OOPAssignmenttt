using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThirdOOPAssignment
{
    internal class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, int weight, int deliveryFee, string destination) : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override sealed void GenerateCustomerReport()
        {
            Console.WriteLine("Child");
        }

    }
}
