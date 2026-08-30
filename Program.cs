using ThirdOOPAssignment;


namespace _05OOPAssignmenttt
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //Part 01 — Theoretical Questions
            //Q1 Object Copying
            //a- the both variables refers to the same object as a pointers
            //b- no, one of these objects will be unreachable, then the two pointers will refer to the other one
            //c- copying an object means create a new independent object have the same values,
            // copying the reference means that both refer to the same address as a pointers.

            //Q2 Shallow Copy vs Deep Copy
            //a- copy new object coping the value types, and copying the address of the reference type
            //b- create a new independent object
            //c- the address will be copied
            //d- the value of member will be copied
            //e- nested objects

            //Q3 Static Members
            //a- static feild is a class member ,feild is a object member
            //b- is a method belong to the class not object, so static method cannot access instance members
            //c- constructor call with first use of the calss
            //d- class contains only static members, cannot create object from static calss

            //Q4 Extension Methods





            //// 1  Object Copying
            //Shipment s1 = new Shipment("123", "des1",50, 10, "street1");
            //Shipment s2 = new Shipment("124", "des2", 60, 200, "street2");
            //s1.Print();
            //s2.Print();
            //Console.WriteLine("-------------------");
            //Shipment.CopyShipment(ref s1,ref s2);
            //s1.Print();
            //s2.Print();
            //s1.Weight = 1;
            //s1.TrackingCode = "0";
            //Console.WriteLine("---------------------");

            //s1.Print();
            //s2.Print();




            ////2  Shallow Copy 
            //Shipment s0 =new Shipment("ShallowCopy");
            //s0.Destination = "ShallowCopy";
            //Shipment s1 = new Shipment("123", "des1", 50, 10, "street1");
            //Shipment s2 = new Shipment("124", "des2", 60, 200, "street2");
            //s1.Print();
            //s2.Print();
            //Console.WriteLine("-------------------");

            //s2 = s1.ShallowCopy();
            //s1.Print();
            //s2.Print();
            //Console.WriteLine("---------------------");
            //s1.TrackingCode = s0.TrackingCode;
            //s1.Destination = s0.Destination;
            //s1.Print();
            //s2.Print();
            //Console.WriteLine("---------------------");


            ////3  Deep Copy 
            //Shipment s0 = new Shipment("DeepCopy");
            //s0.Destination = "DeepCopy";
            //Shipment s1 = new Shipment("123", "des1", 50, 10, "street1");
            //Shipment s2 = new Shipment("124", "des2", 60, 200, "street2");
            ///s1.Print();
            //s2.Print();
            //Console.WriteLine("-------------------");

            //s2 = Shipment.DeepCopy(s1);
            //s1.Print();
            //s2.Print();
            //Console.WriteLine("---------------------");
            //s1.TrackingCode = s0.TrackingCode;
            //s1.Destination = s0.Destination;
            //s1.Weight = 1;
            //s1.Print();
            //s2.Print();
            //Console.WriteLine("---------------------");



            ////4  Static Field 
            //Shipment s1 = new Shipment();
            //Shipment s2= new Shipment();
            //Console.WriteLine(Shipment.TotalShipmentsCreated);

            //7  Static Class
            //DeliveryUtilities.PrintSystemTitle("title");
            //DeliveryUtilities.PrintSeparator("separator");


        }
    }
}
