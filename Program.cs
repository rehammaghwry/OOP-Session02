using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace oop_session02
{
    internal class Program
    {
        static void Main(string[] args)
        {


            #region question1
            // OOP 02 – Smart Delivery Managemen System
            //Part 01 : Theoretical Questions
            //Question 1
            //Answer the following questions:
            //a) What is the difference between a class and a struct?
            //b) Why are classes more suitable than structs for large applications?
            //sol: a)
            //class: ref type                     stuct :value type
            //class: copy the ref                 stuct :copy the value 
            //class:store value at the heap     stuct :store value in the stack
            //class: support inheritance        stuct :doesn't support inheritance
            //sol:b)
            //it stores values at the heap which is not in the struct and class can be null and can easily deal with objects
            #endregion
            #region question2
            //            a) Which class is the parent class? -shipment
            //b) Which class is the child class? -ExpressShiping
            //c) What members are inherited by ExpressShipment? -trackingCode
            //d) Why is inheritance better than duplicating the same code in multiple classes? -bacause it becomes harder if i want to update or
            //modify data in the future so the code becomes more maintainable.
            #endregion
            #region question3

            DeliveryCenter delicenter = new DeliveryCenter();
            Console.WriteLine("-----------------enter center name------------------");
            string centerName = Console.ReadLine();


            StandardShipment standardShip = new StandardShipment("sh-101", "laptop", 50.5, 100, new DeliveryAddress("cairo", "tahrir street", 155));
            ExpressShipment expressShip = new ExpressShipment("dddd-101", "iphone", 78, 100, new DeliveryAddress("cairo", "5th settlement", 10), 60);

            InternationalShipment interShip = new InternationalShipment("gb-#87", "camera", 90, 120, new DeliveryAddress("cairo", "zamalek", 155)
                , "50", 70);
            delicenter[0] = standardShip;
            delicenter[1] = expressShip;
            delicenter[2] = interShip;
            delicenter.PrintAllShipments();
            Console.WriteLine("Search for a shipment using the existing tracking code indexer");
            string trackingCode = Console.ReadLine();
            Console.WriteLine(delicenter[trackingCode]);
            Console.WriteLine("Remove one shipment using its tracking code.");
            string codeRemove = Console.ReadLine();
            if (delicenter.RemoveShipment(delicenter[codeRemove]))
            {
                Console.WriteLine("Shipment Removed Successfully");
            }
            else
            {
                Console.WriteLine("Shipment Removed Failed");
            }

            delicenter.PrintAllShipments();
            #endregion
        }
    }
}
