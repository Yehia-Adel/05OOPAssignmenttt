using fourthOOPAssignment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThirdOOPAssignment
{
    internal class StandardShipment : Shipment,ITrackable,IInsurable
    {

        //public override int EstimatedCost { get; init; }

        public StandardShipment(
            string trackingCode,
            string description,
            int weight,
            int deliveryFee,
            string destination) :

            base(
                trackingCode,
                description,
                weight,
                deliveryFee
                , destination)
        {

        }
        public void UpdateWeight()
        {
            Weight += 5;
        }

        //public override void PrintShipment()
        //{
        //    StringBuilder sb = new StringBuilder();
        //    sb.AppendLine($"TrackingCode: {TrackingCode}");
        //    sb.AppendLine($"Descripiton: {Description}");
        //    sb.AppendLine($"Weight: {Weight}");
        //    sb.AppendLine($"DeliveryFee: {DeliveryFee}");
        //    sb.AppendLine($"EstimatedCost: {EstimatedCost}");
        //    sb.AppendLine("-----------------------");
        //    Console.WriteLine(sb.ToString());
        //}

        public string GetTrackingStatus()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"TrackingCode: {TrackingCode}");
            sb.AppendLine($"Descripiton: {Description}");
            sb.AppendLine($"Weight: {Weight}");
            sb.AppendLine($"DeliveryFee: {DeliveryFee}");
            sb.AppendLine($"EstimatedCost: {EstimatedCost}");
            sb.AppendLine("-----------------------");
            return sb.ToString();
        }

        public int CalculateInsurance()
        {
            return 0;
        }
    }
}
