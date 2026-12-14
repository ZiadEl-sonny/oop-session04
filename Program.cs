using oop_session02;
using oop_session02.Delivery;
using oop_session02.Shipments;
using oop_session03.Delivery;
using oop_session04.Contracts;
using oop_session04.Delivery;

namespace oop_session04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region  Abstraction
            //a) What is Abstraction in Object-Oriented Programming?
            //-Abstraction means showing only what an object does and hiding how it does it
            //-The caller deals with the idea (a shipment reports its cost, its tracking
            //  status, its insurance)

            //b) Why is abstraction considered one of the four pillars of OOP?
            //-It cuts the dependency between the caller and the implementation, so a
            //  formula can change inside one class and nothing outside it changes
            //-It keeps the code readable at a higher level and lets a new type be added
            //  without editing the code that already works

            #endregion

            #region Abstract Classes vs. Interfaces
            //a) What is the difference between an Abstract Class and an Interface?
            //Abstract Class
            //- A class that cannot be instantiated
            //- May hold fields, a constructor, implemented members and abstract members
            //- A derived class inherits that shared state and shared code
            //- Single inheritance: one base class only
            //- It says "is a"

            //Interface
            //- A contract: a list of members a type promises to provide
            //- No instance state and no constructor
            //- A class implements it and must supply the members itself.
            //- Multiple implementation: as many interfaces as you need.
            //- It says "can do"


            //b) When would you choose an Interface instead of an Abstract Class?
            //- When the types sharing the behavior are not related by inheritance
            //- When a type needs more than one contract
            //- When there is no shared state or shared implementation to inherit

            //c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
            //- Multiple abstract classes: NO. C# is single inheritance, a class has one
            //  base class only.
            //- Multiple interfaces: YES. A class can implement any number of them
            #endregion

            #region Main

            #endregion

            // a. Create a Driver.
            Driver driver = new Driver("D001", "Ahmed Mohamed", "01012345678");

            // b. Create the DeliveryCenter and assign the Driver to it.
            DeliveryCenter deliveryCenter = new DeliveryCenter("Main Delivery Center");
            deliveryCenter.Driver = driver;

            // c. Create one StandardShipment.
            DeliveryAddress standardAddress = new DeliveryAddress("Cairo", "Abbas El Akkad", 12);
            StandardShipment standard = new StandardShipment("SH001", "Laptop", 3, 80, standardAddress);

            // d. Create one ExpressShipment.
            DeliveryAddress expressAddress = new DeliveryAddress("Giza", "El Haram", 25);
            ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2, 60, expressAddress, 30);

            // e. Create one InternationalShipment.
            DeliveryAddress internationalAddress = new DeliveryAddress("Alexandria", "Corniche", 7);
            InternationalShipment international = new InternationalShipment(
                "SH003", "Television", 8, 120, internationalAddress, "Germany", 100);

            // f. Add all shipments to the DeliveryCenter.
            deliveryCenter.AddShipment(standard);
            deliveryCenter.AddShipment(express);
            deliveryCenter.AddShipment(international);

            // g. Print all shipment details.
            PrintSeparator('=');
            Console.WriteLine("Delivery Center");
            PrintSeparator('=');
            Console.WriteLine();
            deliveryCenter.PrintAllShipments();

            // h. Print the tracking status of every shipment.
            //    DeliveryCenter does it with the ITrackable interface.
            PrintSeparator('=');
            Console.WriteLine();
            Console.WriteLine("Tracking Status");
            Console.WriteLine();
            deliveryCenter.PrintTrackingStatuses();

            // i. Print the insurance cost of every shipment.
            //    DeliveryReport does it with the IInsurable interface.
            DeliveryReport report = new DeliveryReport();

            PrintSeparator('=');
            Console.WriteLine();
            Console.WriteLine("Insurance");
            Console.WriteLine();
            report.PrintInsurance(standard);
            Console.WriteLine();
            report.PrintInsurance(express);
            Console.WriteLine();
            report.PrintInsurance(international);
            Console.WriteLine();

            // j. Store the shipment objects in an ITrackable[] and print their statuses.
            ITrackable[] trackableShipments = { standard, express, international };

            PrintSeparator('=');
            Console.WriteLine();
            Console.WriteLine("ITrackable Polymorphism");
            Console.WriteLine();

            foreach (ITrackable trackable in trackableShipments)
            {
                report.PrintShipment(trackable);
                Console.WriteLine();
            }

            // k. Store the shipment objects in an IInsurable[] and print their insurance.
            IInsurable[] insurableShipments = { standard, express, international };

            PrintSeparator('=');
            Console.WriteLine();
            Console.WriteLine("IInsurable Polymorphism");
            Console.WriteLine();

            foreach (IInsurable insurable in insurableShipments)
            {
                report.PrintInsurance(insurable);
                Console.WriteLine();
            }

            PrintSeparator('=');
            Console.WriteLine();
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");








            static void PrintSeparator(char symbol)
            {
                Console.WriteLine(new string(symbol, 50));
            }
        }

    }
}



