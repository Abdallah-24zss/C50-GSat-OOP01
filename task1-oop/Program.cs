namespace task1_oop
{
    internal class Program
    {

        
        static void Main(string[] args)
        {
            #region Q1(a,b)

            // A) What happens when a DeliveryAddress variable is copied
            // into another variable and the copy is modified?

            // Answer:
            // DeliveryAddress is a struct (Value Type)
            // When assigned to another variable, its value is copied
            // Modifying the copied variable does not affect the original variable

            //----------------------------------------------------------------------------//
            // B) What happens when a Customer variable is copied
            // into another variable and one variable modifies the object?

            // Answer:
            // Customer is a class (Reference Type)
            // When assigned to another variable, the reference is copied,not the object itself
            // Both variables refer to the same object
            // Therefore, modifying the object through one variable
            // is reflected when accessing it through the other variable.

            #endregion

            #region Q2

            // A) Identify at least three problems with this design
            // from an encapsulation perspective : 

            // Answer:
            // 1. All fields are public, allowing direct access
            //    and modification from outside the struct.
            // 2. There is no validation, so invalid values can
            //    be assigned, such as negative Weight or DeliveryFee.
            // 3. There is no control over read and write access to the fields.


            // B) How can private fields and public properties
            // improve this design?

            // Answer:
            // Private fields prevent direct access from outside the struct.
            // Public properties provide controlled access through getters and setters.
            // Validation can be added inside setters to prevent invalid values and maintain data integrity.
            // Access to reading and modifying data can be controlled.

            #endregion

            #region Q1(practical)

            // Create a DeliveryAddress struct with:
            // - City of type string
            // - Street of type string
            // - BuildingNumber of type int
            // - constructor that initializes all fields
            // - GetFullAddress() method that returns the complete address as one string

            // Create one DeliveryAddress value, copy it into a
            // second variable, modify the copy, and print both
            // values to prove that the original did not change :


            // Solution
            //DeliveryAddress address1 = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            //DeliveryAddress address2 = address1;

            //address2.Street = "Makram Ebeid Street";
            //address2.BuildingNumber = 20;

            //Console.WriteLine("Original Address: " + address1.GetFullAddress());
            //Console.WriteLine("Copied Address: " + address2.GetFullAddress());

            #endregion

            #region Q6

            // In Main, build a Console Application that does the following:

            // a. Create a DeliveryCenter.
            // b. Read data for three shipments from the user.
            // c. Create each Shipment and add it to the DeliveryCenter.
            // d. Print the three shipments using the integer indexer.
            // e. Ask the user to enter a tracking code.
            // f. Search for the shipment using the string indexer.
            // g. Print the shipment if found; otherwise print "Shipment not found.
            // h. Demonstrate the DeliveryAddress struct copy behavior.


            // Solution

            DeliveryCenter center = new DeliveryCenter();

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Enter Shipment {i + 1} Data");

                Console.Write("Tracking Code: ");
                string trackingCode = Console.ReadLine() ?? "";

                Console.Write("Description: ");
                string description = Console.ReadLine() ?? "";

                Console.Write("Weight: ");
                double weight = double.Parse(Console.ReadLine()!);

                Console.Write("Delivery Fee: ");
                decimal deliveryFee = decimal.Parse(Console.ReadLine()!);

                Console.Write("City: ");
                string city = Console.ReadLine() ?? "";

                Console.Write("Street: ");
                string street = Console.ReadLine() ?? "";

                Console.Write("Building Number: ");
                int buildingNumber = int.Parse(Console.ReadLine()!);

                DeliveryAddress destination = new DeliveryAddress(city, street, buildingNumber);

                Shipment shipment = new Shipment(trackingCode, description, weight,deliveryFee, destination);

                if (center.AddShipment(shipment))
                {
                    Console.WriteLine("Shipment added successfully.");
                }

                Console.WriteLine();
            }

            Console.WriteLine("--- All Shipments ---");

            for (int i = 0; i < 3; i++)
            {
                center[i].PrintShipment();
                Console.WriteLine();
            }

            Console.Write("Enter a tracking code to search: ");
            string searchCode = Console.ReadLine() ?? "";

            Shipment found = center[searchCode];

            if (!string.IsNullOrWhiteSpace(found.TrackingCode))
            {
                Console.WriteLine($"Shipment found: {found.TrackingCode} - {found.Description}");
                found.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            Console.WriteLine("\n--- Struct Copy Test ---");

            DeliveryAddress originalAddress = new DeliveryAddress(
                "Cairo", "Tahrir Street", 15);

            DeliveryAddress copiedAddress = originalAddress;

            copiedAddress.Street = "Makram Ebeid Street";
            copiedAddress.BuildingNumber = 20;

            Console.WriteLine("Original Address: " +
                originalAddress.GetFullAddress());

            Console.WriteLine("Copied Address: " +
                copiedAddress.GetFullAddress());

            #endregion

        }
    }
}
