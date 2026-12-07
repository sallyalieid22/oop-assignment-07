
using System;
// 1. DeliveryAddress
struct DeliveryAddress
{
    public string City { get; set; }
    public string Street { get; set; }
    public int BuildingNumber { get; set; }

    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        City = city;
        Street = street;
        BuildingNumber = buildingNumber;
    }
}

// 2. Shipment
class Shipment
{
    public string TrackingCode { get; }
    public string Description { get; set; }
    public decimal Weight { get; set; }
    public decimal DeliveryFee { get; private set; }
    public DeliveryAddress Destination { get; set; }

    public virtual decimal EstimatedCost => DeliveryFee + Weight * 5;

    public Shipment()
    {
        TrackingCode = "Unknown";
        Description = "Unknown";
        Weight = 1;
        DeliveryFee = 50;
        Destination = new DeliveryAddress();
    }

    public Shipment(string code, string desc, decimal weight,
        decimal fee, DeliveryAddress destination)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Invalid Code");

        if (string.IsNullOrWhiteSpace(desc))
            throw new ArgumentException("Invalid Description");

        if (weight <= 0 || fee < 0)
            throw new ArgumentException("Invalid Values");

        TrackingCode = code;
        Description = desc;
        Weight = weight;
        DeliveryFee = fee;
        Destination = destination;
    }

    public void UpdateDeliveryFee(decimal fee)
    {
        if (fee >= 0)
            DeliveryFee = fee;
    }

    public virtual void PrintShipment()
    {
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Description   : {Description}");
        Console.WriteLine($"Weight        : {Weight} KG");
        Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
    }
}

// 3. StandardShipment
class StandardShipment : Shipment
{
    public StandardShipment(string code, string desc,
        decimal weight, decimal fee, DeliveryAddress address)
        : base(code, desc, weight, fee, address)
    {
    }

    public override void PrintShipment()
    {
        Console.WriteLine("\nStandard Shipment");
        base.PrintShipment();
    }
}

// 4. ExpressShipment
class ExpressShipment : Shipment
{
    private decimal extraFee;

    public decimal ExtraFee
    {
        get => extraFee;
        set
        {
            if (value >= 0)
                extraFee = value;
        }
    }

    public override decimal EstimatedCost =>
        base.EstimatedCost + ExtraFee;

    public ExpressShipment(string code, string desc,
        decimal weight, decimal fee, DeliveryAddress address,
        decimal extraFee)
        : base(code, desc, weight, fee, address)
    {
        ExtraFee = extraFee;
    }

    public override void PrintShipment()
    {
        Console.WriteLine("\nExpress Shipment");
        base.PrintShipment();
        Console.WriteLine($"Extra Fee: {ExtraFee} EGP");
    }
}

// 5. InternationalShipment
class InternationalShipment : Shipment
{
    private string destinationCountry = "";
    private decimal customsFee;

    public string DestinationCountry
    {
        get => destinationCountry;
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                destinationCountry = value;
        }
    }

    public decimal CustomsFee
    {
        get => customsFee;
        set
        {
            if (value >= 0)
                customsFee = value;
        }
    }

    public override decimal EstimatedCost =>
        base.EstimatedCost + CustomsFee;

    public InternationalShipment(string code, string desc,
        decimal weight, decimal fee, DeliveryAddress address,
        string country, decimal customs)
        : base(code, desc, weight, fee, address)
    {
        DestinationCountry = country;
        CustomsFee = customs;
    }

    public override void PrintShipment()
    {
        Console.WriteLine("\nInternational Shipment");
        base.PrintShipment();
        Console.WriteLine($"Destination Country: {DestinationCountry}");
        Console.WriteLine($"Customs Fee: {CustomsFee} EGP");
    }
}

// 6. DeliveryCenter
class DeliveryCenter
{
    public string CenterName { get; set; }

    private Shipment[] shipments = new Shipment[20];

    public DeliveryCenter(string name)
    {
        CenterName = name;
    }

    public Shipment this[int index]
    {
        get => index >= 0 && index < 20 ? shipments[index] : null;
        set
        {
            if (index >= 0 && index < 20)
                shipments[index] = value;
        }
    }

    public Shipment this[string code]
    {
        get
        {
            foreach (Shipment s in shipments)
                if (s != null && s.TrackingCode == code)
                    return s;

            return null;
        }
    }

    public bool AddShipment(Shipment s)
    {
        for (int i = 0; i < 20; i++)
        {
            if (shipments[i] == null)
            {
                shipments[i] = s;
                return true;
            }
        }

        return false;
    }

    public bool RemoveShipment(string code)
    {
        for (int i = 0; i < 20; i++)
        {
            if (shipments[i] != null &&
                shipments[i].TrackingCode == code)
            {
                for (int j = i; j < 19; j++)
                    shipments[j] = shipments[j + 1];

                shipments[19] = null;
                return true;
            }
        }

        return false;
    }

    public void PrintAllShipments()
    {
        Console.WriteLine($"\nDelivery Center: {CenterName}");

        foreach (Shipment s in shipments)
            if (s != null)
            {
                s.PrintShipment();
                Console.WriteLine("--------------------");
            }
    }
}

// 7. Program
class Program
{
    static DeliveryAddress ReadAddress()
    {
        Console.Write("City: ");
        string city = Console.ReadLine();

        Console.Write("Street: ");
        string street = Console.ReadLine();

        Console.Write("Building Number: ");
        int building = int.Parse(Console.ReadLine());

        return new DeliveryAddress(city, street, building);
    }

    static string ReadText(string message)
    {
        Console.Write(message);
        return Console.ReadLine();
    }

    static decimal ReadDecimal(string message)
    {
        Console.Write(message);
        return decimal.Parse(Console.ReadLine());
    }

    static void Main()
    {
        string name = ReadText("Enter Delivery Center Name: ");
        DeliveryCenter center = new DeliveryCenter(name);

        // Standard Shipment
        string c1 = ReadText("Tracking Code: ");
        string d1 = ReadText("Description: ");
        decimal w1 = ReadDecimal("Weight: ");
        decimal f1 = ReadDecimal("Delivery Fee: ");
        DeliveryAddress a1 = ReadAddress();

        center.AddShipment(new StandardShipment(c1, d1, w1, f1, a1));

        // Express Shipment
        string c2 = ReadText("Tracking Code: ");
        string d2 = ReadText("Description: ");
        decimal w2 = ReadDecimal("Weight: ");
        decimal f2 = ReadDecimal("Delivery Fee: ");
        DeliveryAddress a2 = ReadAddress();
        decimal extra = ReadDecimal("Extra Fee: ");

        center.AddShipment(new ExpressShipment(c2, d2, w2, f2, a2, extra));

        // International Shipment
        string c3 = ReadText("Tracking Code: ");
        string d3 = ReadText("Description: ");
        decimal w3 = ReadDecimal("Weight: ");
        decimal f3 = ReadDecimal("Delivery Fee: ");
        DeliveryAddress a3 = ReadAddress();
        string country = ReadText("Destination Country: ");
        decimal customs = ReadDecimal("Customs Fee: ");

        center.AddShipment(new InternationalShipment(
            c3, d3, w3, f3, a3, country, customs));

        // Print all shipments
        center.PrintAllShipments();

        // Search shipment
        string search = ReadText("Enter Tracking Code to Search: ");
        Shipment found = center[search];

        if (found != null)
            found.PrintShipment();
        else
            Console.WriteLine("Shipment Not Found");

        // Remove shipment
        string remove = ReadText("Enter Tracking Code to Remove: ");

        if (center.RemoveShipment(remove))
            Console.WriteLine("Shipment Removed Successfully");
        else
            Console.WriteLine("Shipment Not Found");

        // Remaining shipments
        Console.WriteLine("\nRemaining Shipments");
        center.PrintAllShipments();
    }
}

namespace assignment_07using 

{
    internal class Program
    {
        static void Main(string[] args)
        {
           // Question 1
/*a) What is the difference between a class and a struct?
A class and a struct are both user-defined data types in object-oriented programming, but they have some differences:

Class

Struct

A reference type.

A value type.

Supports inheritance.

Does not support inheritance from other structs or classes.

Can contain data members, methods, and constructors.

Can also contain data members, methods, and constructors.

Objects are generally stored on the heap.

Values are generally stored inline or on the stack, depending on context.

Supports access modifiers such as public, private, and protected.

Supports access modifiers such as public and private.

Suitable for complex objects.

Suitable for small and simple data structures.

b) Why are classes more suitable than structs for large applications?
Classes are more suitable for large applications because:

Inheritance: Classes support inheritance, allowing code reuse and reducing duplication.

Encapsulation: They protect data by controlling access through access modifiers and properties.

Polymorphism: They support polymorphism, making programs more flexible and easier to extend.

Maintainability: Classes help organize large programs into separate, manageable components.

Complexity: They are better suited for representing complex objects with relationships and behaviors.

Reference Sharing: Multiple objects can reference the same class instance without creating unnecessary copies.

Conclusion: Classes are generally preferred in large applications because they provide better organization, flexibility, reusability, and maintainability.
*/


        }
}
}
