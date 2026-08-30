using fourthOOPAssignment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ThirdOOPAssignment
{
    internal class ExpressShipment : Shipment,ITrackable,IInsurable
    {
        private int extraFee;
        private int estimatedCost;

        //public override int EstimatedCost
        //{
        //    get {  return estimatedCost; }
        //    init
        //    {
        //        estimatedCost = DeliveryFee + (Weight * 5) + ExtraFee;
        //    }
        //}

        public int ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (value > 0)
                {
                    extraFee = DeliveryFee + (Weight * 5) + value;

                }
            }
        }


        public ExpressShipment(
            int extraFee,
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
            ExtraFee = extraFee;
        }

        public void UpdateWeight(int extraPacking)
        {
            Weight += extraPacking;
        }

        //public override void PrintShipment()
        //{
        //    StringBuilder sb = new StringBuilder();
        //    sb.AppendLine($"TrackingCode: {TrackingCode}");
        //    sb.AppendLine($"Descripiton: {Description}");
        //    sb.AppendLine($"Weight: {Weight}");
        //    sb.AppendLine($"DeliveryFee: {DeliveryFee}");
        //    sb.AppendLine($"EstimatedCost: {EstimatedCost}");
        //    sb.AppendLine($"ExtraFee: {ExtraFee}");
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
            return 2;
        }
    }
}
