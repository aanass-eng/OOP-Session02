namespace OOP_Session02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region part1
            #region q1
            // a) What is the difference between a class and a struct?
            // class is a reference type, while struct is a value type.
            // class supports inheritance, while struct does not.

            //b) Why are classes more suitable than structs for large applications?
            // Classes support inheritance, polymorphism, and encapsulation, and they can manage memory through garbage collection
            // structs not support inheritance and are allocated on the stack.
            #endregion

            #region q2
            //    public class Shipment
            //{
            //    public string TrackingCode { get; set; }
            //}

            //public class ExpressShipment : Shipment
            //{
            //    public decimal ExtraFee { get; set; }
            //}

            //a) Which class is the parent class?
            //b) Which class is the child class?

            // Shipment is a parent class
            // ExpressShipment is a child class that inherits from Shipment

            //c) What members are inherited by ExpressShipment?
            // The TrackingCode member is inherited by ExpressShipment.

            //d) Why is inheritance better than duplicating the same code in multiple classes?
            // Inheritance promotes code reusability and maintainability. , making it easier to manage changes in the codebase.
            #endregion

            #endregion

            #region part2
            // 4.
            // Classes Relationships
            // shipment is the base class, and ExpressShipment and InternationalShipment are derived classes that inherit from Shipment.
            // relationship between Shipment and DeliveryAddress is a composition relationship, where Shipment has a DeliveryAddress as a property.
            // relationship between DeliveryCenter and Shipment is an composition relationship, where DeliveryCenter has an array of Shipment objects as a property.
            DeliveryCenter d1 = new DeliveryCenter();
            Console.WriteLine("Enter the center name:");
            
            #endregion

        }
    }
}
