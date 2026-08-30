using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThirdOOPAssignment;

namespace _05OOPAssignmenttt.extensions
{
    internal static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment s)
        {
            return $"{s.TrackingCode} | {s.Weight}";
        }

         public static bool IsDelivered(this Shipment shipment)
        {
            return true;
        }




    }
}
