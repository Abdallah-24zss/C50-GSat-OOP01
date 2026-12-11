namespace task1_oop
{
    internal class Program
    {

        public struct DeliveryAddress
        {
            public string City;
            public string Street;
            public int BuildingNumber;

            public DeliveryAddress(string city, string street, int buildingNumber)
            {
                City = city;
                Street = street;
                BuildingNumber = buildingNumber;
            }

            public string GetFullAddress()
            {
                return $"{BuildingNumber} {Street}, {City}";
            }
        }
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
            DeliveryAddress address1 = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            DeliveryAddress address2 = address1;

            address2.Street = "Makram Ebeid Street";
            address2.BuildingNumber = 20;

            Console.WriteLine("Original Address: " + address1.GetFullAddress());
            Console.WriteLine("Copied Address: " + address2.GetFullAddress());

            #endregion
        }
    }
}
