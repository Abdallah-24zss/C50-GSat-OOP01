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
        }
    }
}
