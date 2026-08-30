using fourthOOPAssignment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThirdOOPAssignment
{
    internal class InternationalShipment : Shipment,ITrackable,IInsurable
    {
        private string destinationCountry;
        private int customerFee;
        private int estimatedCost;

        //public override int EstimatedCost
        //{
        //    get { return estimatedCost; }
        //    init
        //    {
        //        estimatedCost=DeliveryFee + (Weight * 5) +CustomsFee;
        //    }
        //}

        public int CustomsFee
        {
            get { return customerFee; }
            set
            {
                if (value > 0)
                {
                    customerFee = DeliveryFee + (Weight * 5) + value;
                }
            }
        }


        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    destinationCountry = value;
                }
            }
        }


        public InternationalShipment(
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

        public virtual void GenerateCustomerReport()
        {
            Console.WriteLine("Parent");
        }

        //public override void PrintShipment()
        //{
        //    StringBuilder sb = new StringBuilder();
        //    sb.AppendLine($"TrackingCode: {TrackingCode}");
        //    sb.AppendLine($"Descripiton: {Description}");
        //    sb.AppendLine($"Weight: {Weight}");
        //    sb.AppendLine($"DeliveryFee: {DeliveryFee}");
        //    sb.AppendLine($"EstimatedCost: {EstimatedCost}");
        //    sb.AppendLine($"Destination Country: {DestinationCountry}");
        //    sb.AppendLine($"Customs Fee: {CustomsFee}");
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
            sb.AppendLine($"Destination Country: {DestinationCountry}");
            sb.AppendLine($"Customs Fee: {CustomsFee}");
            sb.AppendLine("-----------------------");
            return sb.ToString();
        }

        public int CalculateInsurance()
        {
            return 1;
        }
    }


}
