
using System;
using System.ComponentModel;
using System.Reflection.Metadata;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace o_o_p01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Q1

            // a) 

            //Both variables refer to the same object in memory.Any changes made through one variable will affect the object accessed by the other variable.

            //b) 

            //No, assigning one object variable to another does not create a new object.It only copies the reference to the existing object.

            //c) 

            //Copying a reference means both variables point to the same object.Copying an object means creating a separate object with its own data.

            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

            //Q2

            //a) 

            //A Shallow Copy creates a new object and copies the values of its fields.Reference - type fields still refer to the same objects as the original.

            //b) 

            //A Deep Copy creates a new object and also creates independent copies of its reference-type members.

            //c) 

            //Reference - type members are shared between the original object and the copied object.

            //d) 

            //Reference - type members are copied into new independent objects, so changes to the copied members do not affect the original.

            //e)

            //Deep Copy is safer when copying a customer record that contains a mutable address object, because changing the copied address should not affect the original customer's address.

            /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

            //Q3

            //a) 

            //A static field belongs to the class itself and is shared by all objects of that class. An instance field belongs to each individual object, and every object has its own copy.

            //b) 

            //A static method belongs to the class rather than an object.No, a static method cannot directly access instance members because it does not belong to a specific object.

            //c) 

            //A static constructor initializes static members of a class. It is executed automatically once, before the class is first used, and cannot be called manually.

            //d) 

            //A static class is a class that contains only static members.No, you cannot create an object from a static class.

            //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

            // Q4

            //a) 

            //An Extension Method allows developers to add new methods to an existing type without modifying its original source code or creating a derived class.

            //b) 

            //The this keyword.

            //c) 

            //It must be declared inside a static class, and the extension method itself must be static.

            //d) 

            //No, an extension method cannot directly access private members of the class it extends.It can access public members.

            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

            // Q5

            //a)

            //A Partial Class allows a class definition to be split across multiple files using the partial keyword.

            //b) 

            //To organize code, improve readability, simplify maintenance, and allow multiple developers to work on different parts of the same class.

            //c) 

            //A Partial Method is a method declared in one part of a partial class and implemented in another part of the same class.

            //d) 

            //If a partial method has no implementation and uses the supported optional partial method declaration,
            //the compiler removes its declaration and calls during compilation without causing an error.






            DeliveryUtilities.PrintSystemTitle();

           
            DeliveryAddress standardAddress =
                new DeliveryAddress("Cairo", "Nasr City", 10);

            DeliveryAddress expressAddress =
                new DeliveryAddress("Giza", "Haram", 20);

            DeliveryAddress internationalAddress =
                new DeliveryAddress("Berlin", "Main Street", 30);

        
            StandardShipment standard = new StandardShipment(
                "SH001", "Laptop", 9m, 50m, standardAddress
            );

            ExpressShipment express = new ExpressShipment(
                "SH002", "Mobile", 4m, 50m, expressAddress, 30m
            );

            InternationalShipment international = new InternationalShipment(
                "SH003", "Electronics", 8m, 100m,
                internationalAddress, "Germany", 120m
            );

        
            DeliveryCenter center = new DeliveryCenter("Main Center");

            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            DeliveryUtilities.PrintSeparator();
            center.PrintAllShipments();

       
            Console.WriteLine("\nTracking Status");
            DeliveryUtilities.PrintSeparator();

            center.PrintTrackingStatuses();

        
            DeliveryReport report = new DeliveryReport();

            Console.WriteLine("\nInsurance");
            DeliveryUtilities.PrintSeparator();

            Console.Write("Standard Shipment Insurance: ");
            report.PrintInsurance(standard);

            Console.Write("Express Shipment Insurance: ");
            report.PrintInsurance(express);

            Console.Write("International Shipment Insurance: ");
            report.PrintInsurance(international);

        
            ITrackable[] trackableShipments =
            {
                standard,
                express,
                international
            };

            Console.WriteLine("\nITrackable Array");
            DeliveryUtilities.PrintSeparator();

            foreach (ITrackable shipment in trackableShipments)
            {
                Console.WriteLine(shipment.GetTrackingStatus());
            }

           
            IInsurable[] insurableShipments =
            {
                standard,
                express,
                international
            };

            Console.WriteLine("\nIInsurable Array");
            DeliveryUtilities.PrintSeparator();

            foreach (IInsurable shipment in insurableShipments)
            {
                Console.WriteLine(
                    $"Insurance Cost: {shipment.CalculateInsurance()} EGP"
                );
            }

            Console.WriteLine("\nObject Copying");
            DeliveryUtilities.PrintSeparator();

            Shipment original = new StandardShipment(
                "TRK001",
                "Mobile Shipment",
                15m,
                100m,
                new DeliveryAddress("Cairo", "Nasr City", 10)
            );

           
            Shipment shipment1 = original;
            Shipment shipment2 = shipment1;

            Console.WriteLine(
                $"Same Reference: {ReferenceEquals(shipment1, shipment2)}"
            );

           
            Shipment copy = original.CopyShipment();

            Console.WriteLine(
                $"CopyShipment Created: {copy.TrackingCode}"
            );

        
            Shipment shallowCopy = original.ShallowCopy();

            shallowCopy.Destination.City = "Giza";

            Console.WriteLine(
                $"Original City after Shallow Copy: {original.Destination.City}"
            );

            Console.WriteLine(
                $"Shallow Copy City: {shallowCopy.Destination.City}"
            );

     
            Shipment deepCopy = original.DeepCopy();

            deepCopy.Destination.City = "Alexandria";

            Console.WriteLine(
                $"Original City after Deep Copy: {original.Destination.City}"
            );

            Console.WriteLine(
                $"Deep Copy City: {deepCopy.Destination.City}"
            );


            Console.WriteLine("\nStatic Counter");
            DeliveryUtilities.PrintSeparator();

            Console.WriteLine(
                $"Total Shipments Created: {Shipment.GetTotalShipmentsCreated()}"
            );

           
            Console.WriteLine("\nExtension Methods");
            DeliveryUtilities.PrintSeparator();

            Console.WriteLine(standard.GetSummary());
            Console.WriteLine(express.GetSummary());
            Console.WriteLine(international.GetSummary());

            Console.WriteLine(
                $"Standard Delivered: {standard.IsDelivered()}"
            );

            Console.WriteLine(
                $"Express Delivered: {express.IsDelivered()}"
            );

            Console.WriteLine(
                $"International Delivered: {international.IsDelivered()}"
            );

          
            Console.WriteLine("\nPartial Method");
            DeliveryUtilities.PrintSeparator();

            standard.UpdateTrackingStatus("Out For Delivery");

            Console.WriteLine(
                $"Current Status: {standard.TrackingStatus}"
            );

            Console.WriteLine("\nAssignment Completed.");

            Console.ReadKey();
        }
    }
}
