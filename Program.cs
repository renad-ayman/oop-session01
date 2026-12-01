
using System;

//Part 01 : Theoretical Questions

//Question 1
//a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
//Answer: When a DeliveryAddress variable is copied into another variable, a new copy of the data is created. If the copy is modified, it does not affect the original variable.
//This is because value types (like structs) are copied by value, meaning each variable has its own separate instance of the data.

//b) What happens when a Customer variable is copied into another variable and one variable modifies the object?
//Answer: When a Customer variable (which is a reference type) is copied into another variable, both variables refer to the same object in memory.
//If one variable modifies the object, the changes will be reflected in the other variable as well, since they both point to the same instance of the object.

//Question 2
//a) Identify at least three problems with this design from an encapsulation perspective.
//Answer: 1-All fields are public, so anyone can access and modify them.
//2-DeliveryFee can be assigned an invalid value, such as zero or a negative number.
//3-Description can be empty or null.

//b) How can private fields and public properties improve this design?
//Answer: Private fields and public properties can improve encapsulation by restricting direct access to the internal state of an object.
//This allows for better control over how data is accessed and modified, ensuring that any changes to the object's state are done through controlled methods (properties) that can include validation or other logic.
//This helps maintain the integrity of the object's state and prevents unintended side effects from external code.

//Part 02 : Practical Questions

//Question 1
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

//Question 2
public class Shipment
{
    private string TrackingCode = "";
    private string description = "Unknown";
    private double weight = 1;
    private decimal deliveryFee = 50;

    public string TrackingCodeProperty
    {
        get { return TrackingCode; }
        private set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                TrackingCode = value;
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

    public double Weight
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

    public decimal DeliveryFee
    {
        get { return deliveryFee; }
        private set
        {
            if (value > 0)
            {
                deliveryFee = value;
            }
        }
    }

    public DeliveryAddress Destination { get; set; }

    public decimal EstimatedCost
    {
        get { return deliveryFee + (decimal)weight * 5; }
    }

    //Question 3: Constructor Overloading
    public Shipment(string trackingCode)
    {
        if (string.IsNullOrWhiteSpace(trackingCode))
        {
            throw new ArgumentException("Tracking code cannot be empty or null.");
        }

        TrackingCodeProperty = trackingCode;
        Description = "Unknown";
        Weight = 1;
        DeliveryFee = 50;
        Destination = new DeliveryAddress("Unknown", "Unknown", 0);
    }

    public Shipment(string trackingCode, string description,
        double weight, decimal deliveryFee, DeliveryAddress destination)
    {
        if (string.IsNullOrWhiteSpace(trackingCode))
        {
            throw new ArgumentException("Tracking code cannot be empty or null.");
        }

        TrackingCodeProperty = trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;
    }

    //Question 4
    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
        {
            DeliveryFee = newFee;
        }
    }

    public void PrintShipment()
    {
        Console.WriteLine($"Tracking Code: {TrackingCodeProperty}");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine($"Weight: {Weight} kg");
        Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
        Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
    }
}

//Question 5
public class DeliveryCenter
{
    private Shipment[] shipments = new Shipment[10];

    public Shipment this[int index]
    {
        get
        {
            if (index >= 0 && index < shipments.Length)
            {
                return shipments[index];
            }

            return null;
        }

        set
        {
            if (index >= 0 && index < shipments.Length)
            {
                shipments[index] = value;
            }
        }
    }

    public Shipment this[string trackingCode]
    {
        get
        {
            foreach (var shipment in shipments)
            {
                if (shipment != null && shipment.TrackingCodeProperty == trackingCode)
                {
                    return shipment;
                }
            }

            return null;
        }
    }

    public bool AddShipment(Shipment shipment)
    {
        for (int i = 0; i < shipments.Length; i++)
        {
            if (shipments[i] == null)
            {
                shipments[i] = shipment;
                return true;
            }
        }

        return false;
    }
}

//Question 6
class Program
{
    static void Main(string[] args)
    {
        //Question 6 (a)
        DeliveryCenter deliveryCenter = new DeliveryCenter();

        //Question 6 (b) and (c)
        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine("\nEnter Shipment " + (i + 1) + " Data");

            Console.Write("TrackingCode: ");
            string trackingCode = Console.ReadLine() ?? "";

            while (string.IsNullOrWhiteSpace(trackingCode))
            {
                Console.WriteLine("Invalid tracking code!");
                Console.Write("TrackingCode: ");
                trackingCode = Console.ReadLine() ?? "";
            }

            Console.Write("Description: ");
            string description = Console.ReadLine() ?? "";

            while (string.IsNullOrWhiteSpace(description))
            {
                Console.WriteLine("Invalid description!");
                Console.Write("Description: ");
                description = Console.ReadLine() ?? "";
            }

            double weight;

            while (true)
            {
                Console.Write("Weight: ");

                if (double.TryParse(Console.ReadLine(), out weight) && weight > 0)
                    break;

                Console.WriteLine("Weight must be greater than zero.");
            }

            decimal deliveryFee;

            while (true)
            {
                Console.Write("DeliveryFee: ");

                if (decimal.TryParse(Console.ReadLine(), out deliveryFee) && deliveryFee > 0)
                    break;

                Console.WriteLine("Delivery fee must be greater than zero.");
            }

            Console.Write("City: ");
            string city = Console.ReadLine() ?? "";

            Console.Write("Street: ");
            string street = Console.ReadLine() ?? "";

            int buildingNumber;

            while (true)
            {
                Console.Write("Building Number: ");

                if (int.TryParse(Console.ReadLine(), out buildingNumber) && buildingNumber >= 0)
                    break;

                Console.WriteLine("Invalid building number!");
            }

            DeliveryAddress address = new DeliveryAddress(city, street, buildingNumber);

            Shipment shipment = new Shipment(
                trackingCode,
                description,
                weight,
                deliveryFee,
                address
            );

            if (deliveryCenter.AddShipment(shipment))
            {
                Console.WriteLine("Shipment added successfully.");
            }
            else
            {
                Console.WriteLine("Delivery Center is full.");
            }
        }

        //Question 6 (d)
        Console.WriteLine("\n--- All Shipments ---");

        for (int i = 0; i < 3; i++)
        {
            if (deliveryCenter[i] != null)
            {
                deliveryCenter[i].PrintShipment();
                Console.WriteLine();
            }
        }

        //Question 6 (e) and (f)
        Console.Write("Enter a tracking code to search: ");
        string searchCode = Console.ReadLine() ?? "";

        Shipment found = deliveryCenter[searchCode];

        //Question 6 (g)
        if (found != null)
        {
            Console.WriteLine("\nShipment found: " + found.TrackingCodeProperty + " - " + found.Description);
        }
        else
        {
            Console.WriteLine("Shipment not found.");
        }

        //Question 6 (h)
        Console.WriteLine("\n--- Struct Copy Test ---");

        DeliveryAddress address1 = new DeliveryAddress("Cairo", "Tahrir Street", 15);

        DeliveryAddress address2 = address1;

        address2.City = "Cairo";
        address2.Street = "Makram Ebeid Street";
        address2.BuildingNumber = 20;

        Console.WriteLine("Original Address: " + address1.GetFullAddress());

        Console.WriteLine("Copied Address: " + address2.GetFullAddress());
    }
}
