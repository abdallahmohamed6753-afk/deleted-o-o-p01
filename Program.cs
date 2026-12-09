
using System;

namespace task_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1

            // 1)a. Struct is Value Type
            // 1)b. Class is Reference Type

            #endregion

            #region Q2

            // 2)a. No validation
            // No access control
            // Data can be modified externally

            // 2)b. Use private fields and public properties

            #endregion

            #region Practical

            DeliveryCenter center = new DeliveryCenter();

            // Enter 3 shipments
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine("Enter Shipment " + (i + 1) + " Data");

                Console.Write("TrackingCode: ");
                string code = Console.ReadLine();

                Console.Write("Description: ");
                string desc = Console.ReadLine();

                Console.Write("Weight: ");
                double weight = double.Parse(Console.ReadLine());

                Console.Write("DeliveryFee: ");
                decimal fee = decimal.Parse(Console.ReadLine());

                Console.Write("City: ");
                string city = Console.ReadLine();

                Console.Write("Street: ");
                string street = Console.ReadLine();

                Console.Write("Building Number: ");
                int building = int.Parse(Console.ReadLine());

                DeliveryAddress address =
                    new DeliveryAddress(city, street, building);

                Shipment shipment =
                    new Shipment(code, desc, weight, fee, address);

                if (center.AddShipment(shipment))
                    Console.WriteLine("Shipment added successfully.");
                else
                    Console.WriteLine("Delivery Center is full.");
            }

            for (int i = 0; i < 3; i++)
            {
                if (center[i] != null)
                {
                    center[i].PrintShipment();
                    Console.WriteLine();
                }
            }

            Console.Write("Enter a tracking code to search: ");
            string searchCode = Console.ReadLine();

            Shipment result = center[searchCode];

            if (result != null)
            {
                Console.WriteLine("Shipment found:");
                result.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }
    
            DeliveryAddress address1 = new DeliveryAddress("damietta", "new damietta", 10);

            DeliveryAddress copy = address1;

            copy.Street = "new cairo";
            copy.City = "cairo";
            Console.WriteLine("Original Address: " + address1.GetFullAddress());

            Console.WriteLine("Copied Address: " +copy.GetFullAddress());

            #endregion
        }
    }
}
