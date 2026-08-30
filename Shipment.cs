using fourthOOPAssignment;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;


namespace ThirdOOPAssignment
{
    internal class Shipment 
    {

        private string trackingCode;
        private string description;
        private int weight;
        private int deliveryFee;
        public string Destination { get; set; }
        public int EstimatedCost { get; init; }
        public static int TotalShipmentsCreated;



        public Shipment(string trackingCode)
        {
            TotalShipmentsCreated++;
            TotalShipmentsCreated = 20;
            this.trackingCode = trackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            EstimatedCost = DeliveryFee + (Weight * 5);
        }

        public Shipment()
        {
            TotalShipmentsCreated++;
        }

        public static int GetTotalShipmentsCreated()
        {
            Console.WriteLine($"Total Shipments Created {TotalShipmentsCreated}");
            return TotalShipmentsCreated;
        }

        static Shipment()
        {
            Console.WriteLine("Shipment System Initialized");
        }

        public Shipment(

            string trackingCode,
            string description,
            int weight,
            int deliveryFee,
            string destination
            )
        {
            TotalShipmentsCreated++;
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
            EstimatedCost = DeliveryFee + (Weight * 5);

        }

        public int DeliveryFee
        {
            get { return deliveryFee; }
             set
            {
                if (value > 0)
                {
                    deliveryFee = value;
                }
            }
        }

        public int Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                {
                    weight = value;
                }
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    description = value;
                }
            }
        }

        public string TrackingCode
        {
            get { return trackingCode; }
             set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    trackingCode = value;
                }
            }
        }

        public void UpdateDeliveryFee(int newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }

        //public  void PrintShipment();

        public void UpdateWeight()
        {
            Weight *= 2;
        }


        public static void CopyShipment(ref Shipment s1,ref Shipment s2)
        {
            s2 = s1;
        }

        public Shipment ShallowCopy()
        {
            return (Shipment)this.MemberwiseClone();
        }

        public static Shipment DeepCopy(Shipment shipment)
        {
            string result = JsonSerializer.Serialize(shipment);
            return JsonSerializer.Deserialize<Shipment>(result)!;
        }


        public void Print()
        {
            Console.WriteLine($"tracking: {TrackingCode}\nDescroption: {Description}\nWeight: {Weight}\nfee: {DeliveryFee}\nDestination: {Destination}\n");
        }

    }



}
