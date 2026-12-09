
#region Part01

#region Q1 - Abstraction

// a) What is Abstraction in Object-Oriented Programming?
// Abstraction means hiding unnecessary details and showing only
// the important information to the user.

// b) Why is abstraction considered one of the four pillars of OOP?
// Because it makes the code simpler, easier to understand,
// and easier to manage.

#endregion

#region Q2 - Abstract Classes vs. Interfaces

// a) What is the difference between an Abstract Class and an Interface?
// An Abstract Class can contain fields, constructors, and methods
// with implementation.
// An Interface defines methods that a class must implement.

// b) When would you choose an Interface instead of an Abstract Class?
// When different classes need to share the same behavior
// without having the same parent class.

// c) Can a class inherit from multiple abstract classes?
// Can it implement multiple interfaces?
// No, a class cannot inherit from multiple classes.
// Yes, a class can implement multiple interfaces.

#endregion

#endregion


StandardShipment standard = new StandardShipment(
    "SH001", "Laptop", 3, 80, new DeliveryAddress("Cairo", "Tahrir Street", 15));
ExpressShipment express = new ExpressShipment(
    "SH002", "Mobile Phone", 2, 60, new DeliveryAddress("Giza", "Pyramids Road", 7), 30);
InternationalShipment international = new InternationalShipment(
    "SH003", "Television", 8, 120, new DeliveryAddress("Berlin", "Main Street", 3), "Germany", 100);


Driver driver = new Driver(1, "Ahmed Mohamed", "01012345678");
DeliveryCenter center = new DeliveryCenter();
center.CenterName = "Cairo Center";
center.Driver = driver;




center.AddShipment(standard);
center.AddShipment(express);
center.AddShipment(international);


center.PrintAllShipments();

// i. Print tracking status of every shipment
Console.WriteLine("==========================================");
center.PrintTrackingStatuses();

// j. Print insurance cost of every shipment
Console.WriteLine("==========================================");
center.PrintInsurances();

// k. Store shipment objects in ITrackable[] and print tracking statuses
Console.WriteLine("==========================================");
Console.WriteLine("ITrackable[] Polymorphism:");
ITrackable[] trackableShipments = { standard, express, international };
foreach (ITrackable t in trackableShipments)
{
    Console.WriteLine(t.GetTrackingStatus());
}


Console.WriteLine("==========================================");
Console.WriteLine("IInsurable[] Polymorphism:");
IInsurable[] insurableShipments = { standard, express, international };
foreach (IInsurable ins in insurableShipments)
{
    Console.WriteLine($"Insurance: {ins.CalculateInsurance():0.00} EGP");
}

Console.WriteLine("==========================================");
Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");







public class Driver
{
    public int DriverId { get; set; }
    public string FullName { get; set; } = "";
    public string PhoneNumber { get; set; } = "";

    public Driver(int driverId, string fullName, string phoneNumber)
    {
        DriverId = driverId;
        FullName = fullName;
        PhoneNumber = phoneNumber;
    }
}
public static class  DeliveryHelper {
  public static void PrintShipmentDetails(Shipment shipment)
    {
        shipment.PrintShipment();

    }

}
public class DeliveryReport
{
    public void PrintShipment(ITrackable shipment)
    {
        if (shipment is null) return;
        Console.WriteLine(shipment.GetTrackingStatus());
    }

    public void PrintInsurance(IInsurable shipment)
    {
        if (shipment is null) return;
        Console.WriteLine($"Insurance Cost: {shipment.CalculateInsurance():0.00} EGP");
    }
}

public struct DeliveryAddress
{
    public string city, street;
    public int buildingNumber;

    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        this.city = city;
        this.street = street;
        this.buildingNumber = buildingNumber;
    }
    public string GetFullAddress()
    {
        return $"{buildingNumber} {street}, {city}";
    }


}
public abstract class Shipment : ITrackable , IInsurable
{

    private DeliveryAddress destination;
    private string trackingCode;
    private string description;
    private decimal weight;
    private decimal deliveryFee;
    public Shipment() { }
    public Shipment(string trackingCode, string description, decimal weight,
                  decimal deliveryFee, DeliveryAddress destination)
    {
        TrackingCode = trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;
    }

    public Shipment(string trackingCode)
    : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("Unknown", "Unknown", 1))
    {
    }


    public DeliveryAddress Destination
    {
        set
        {
            destination = value;
        }
        get => destination;

    }


    public string TrackingCode
    {
        get => trackingCode;

        private set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                trackingCode = value;
            }


        }
    }
    public string Description
    {
        get => description;

        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                description = value;
        }

    }
    public decimal Weight
    {
        get => weight;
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
        get => deliveryFee;
        private set
        {
            if (value > 0)
            {
                deliveryFee = value;

            }
        }
    }
    public abstract decimal EstimatedCost


    
    {
   get;
    }

    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
        {
            DeliveryFee = newFee;
        }

    }
    public abstract void PrintShipment();
    
        //Console.WriteLine($"TrackingCode: {TrackingCode} \nWeight : {weight}Kg \nDescription: {Description} \nDestination: {Destination.GetFullAddress()} \nDeliveryFee: {DeliveryFee}EGP \nEstimatedCost: {EstimatedCost} EGP");
    
    public void WeightUpdate(decimal newValue){
    
            Weight = newValue;
        
    
    
    }
    public void WeightUpdate(decimal newValue, decimal packingWeight)
    {
        if (packingWeight >= 0)
            Weight = newValue + packingWeight;
    }

    public abstract string GetTrackingStatus();


    public abstract decimal CalculateInsurance();
    
}
class DeliveryCenter
{

    private Shipment?[] shipments = new Shipment[21];
    public string CenterName { get => field; set { field = value; } }
    public Shipment? this[int index]
    {
        get
        {

            if (index <= 0 || index >= shipments.Length)
            {

                return null;
            }
            return shipments[index];

        }
        set
        {
            if (index >= 1 && index < shipments.Length)
                shipments[index] = value;
        }
    }
    public Driver? Driver { get; set; }

    public Shipment? this[string trackingCode]
    {


        get
        {

            foreach (Shipment? shipment in shipments)
            {
                if (shipment != null && shipment.TrackingCode == trackingCode)
                    return shipment;
            }

            return null;
        }
    }


    public bool AddShipment(Shipment shipment)
    {



        for (int i = 1; i < shipments.Length; i++)
        {
            if (shipments[i] == null)
            {
                shipments[i] = shipment;
                return true;
            }
        }
        return false;


    }

    public bool RemoveShipment(string trackingcode)
    {
        for (int i = 1; i <= 20; i++)
        {
            if (shipments[i] != null && trackingcode.Equals(shipments[i].TrackingCode))
            {
                shipments[i] = null;
                return true;
            }



        }
        return false;

    }
   
        public void PrintAllShipments()
    {
        foreach (Shipment? s in shipments)
        {
            s?.PrintShipment();
        }
    

}
    public void PrintTrackingStatuses()
    {
        Console.WriteLine("Tracking Status");
        foreach (Shipment? s in shipments)
        {
            if (s is ITrackable trackable)
            {
                Console.WriteLine(trackable.GetTrackingStatus());
            }
        }
    }
    public void PrintInsurances()
    {
        Console.WriteLine("Insurance");
        foreach (Shipment? s in shipments)
        {
            if (s is IInsurable insurable)
            {
                Console.WriteLine($"{s.TrackingCode} Insurance: {insurable.CalculateInsurance():0.00} EGP");
            }
        }
    }







}
public class StandardShipment : Shipment
{
    public StandardShipment(string trackingCode, string description, decimal weight,
               decimal deliveryFee, DeliveryAddress destination)
        : base(trackingCode, description, weight,
                deliveryFee, destination)
    {
    }
    public StandardShipment() { }



  
    public override void PrintShipment()
    {
        Console.WriteLine("==========================\n Standard Shipment");
        Console.WriteLine($"TrackingCode: {TrackingCode} \nWeight : {Weight}Kg \nDescription: {Description} \nDestination: {Destination.GetFullAddress()} \nDeliveryFee: {DeliveryFee}EGP \nEstimatedCost: {EstimatedCost} EGP");

    }

   
    public override decimal EstimatedCost
    {
        get { return DeliveryFee + (decimal)(Weight * 5); }
    }
    public override decimal CalculateInsurance()
    {
        return EstimatedCost * 0.05m; 

    }
    public override string GetTrackingStatus() => $"Shipment {TrackingCode} is Ready.";
}
public class ExpressShipment : Shipment
{
    public decimal ExtraFee
    {
        get => field;
        set
        {
            if (value < 0)
            {
                Console.WriteLine("enter a valid value");
                field = 0;
            }
            else
            {
                field = value;
            }
        }
    }
    public ExpressShipment() { }
    public ExpressShipment(string trackingCode, string description, decimal weight,
               decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
        : base(trackingCode, description, weight,
                deliveryFee, destination)
    {
        ExtraFee = extraFee;

    }


    public override decimal EstimatedCost
    {

        get
        {
            return DeliveryFee + (decimal)(Weight * 5) + ExtraFee;
        }
    }
    public override void PrintShipment()
    {
        Console.WriteLine("==========================\n Express Shipment");

        Console.WriteLine($"TrackingCode: {TrackingCode} \nWeight : {Weight}Kg \nDescription: {Description} \nDestination: {Destination.GetFullAddress()} \nDeliveryFee: {DeliveryFee}EGP \nEstimatedCost: {EstimatedCost} EGP");

        Console.WriteLine($"ExtraFee: {ExtraFee} EGP");
    }
    public override decimal CalculateInsurance()
    {
        return EstimatedCost * 0.08m;


    }
    public override string GetTrackingStatus() => $"Shipment {TrackingCode} is Out for Delivery.";



}

public class InternationalShipment : Shipment
{
    public InternationalShipment() { }
    public string DestinationCountry
    {
        get => field;
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {

                field = value;

            }
            else throw new ArgumentException("Destination country cannot be null, empty, or whitespace.", nameof(value));

        }
    }
    public decimal CustomsFee
    {
        get => field;
        set
        {
            if (value >= 0)
            {
                field = value;
            }
            else throw new ArgumentOutOfRangeException(nameof(value), "Customs fee must be >= 0.");


        }
    }

    public InternationalShipment(string trackingCode, string description, decimal weight,
               decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
    : base(trackingCode, description, weight,
                deliveryFee, destination)
    {
        DestinationCountry = destinationCountry;
        CustomsFee = customsFee;
    }



    public override decimal EstimatedCost => DeliveryFee + (decimal)(Weight * 5) + CustomsFee;
    public override void PrintShipment()
    {
        Console.WriteLine("==========================\n International Shipment");

        Console.WriteLine($"TrackingCode: {TrackingCode} \nWeight : {Weight}Kg \nDescription: {Description} \nDestination: {Destination.GetFullAddress()} \nDeliveryFee: {DeliveryFee}EGP \nEstimatedCost: {EstimatedCost} EGP");
        Console.WriteLine($"DestinationCountry: {DestinationCountry} , CustomsFee: {CustomsFee} EGP");
    }
    public virtual void GenerateCustomsReport()
    {
        Console.WriteLine("--- Customs Report ---");
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Destination   : {DestinationCountry}");
        Console.WriteLine($"Customs Fee   : {CustomsFee} EGP");
    }
    public override decimal CalculateInsurance()
    {
        return EstimatedCost * 0.12m;

    }
    public override string GetTrackingStatus() => $"Shipment {TrackingCode} has been Delivered.";

}
public class PriorityInternationalShipment : InternationalShipment
{
    public PriorityInternationalShipment(string trackingCode, string description, decimal weight,
                                         decimal deliveryFee, DeliveryAddress destination,
                                         string destinationCountry, decimal customsFee)
        : base(trackingCode, description, weight, deliveryFee, destination,
               destinationCountry, customsFee)
    {
    }

    public sealed override void GenerateCustomsReport()
    {
        Console.WriteLine("--- Priority Customs Report ---");
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Destination   : {DestinationCountry}");
        Console.WriteLine($"Customs Fee   : {CustomsFee} EGP");
        Console.WriteLine("Fast-track clearance applied.");
    }
}
public interface ITrackable
{
   public string GetTrackingStatus();

    
}
public interface IInsurable
{
    decimal CalculateInsurance();

}
static class Input
{
    public static string ReadText(string label)
    {
        while (true)
        {
            Console.Write(label);
            string? input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
                return input;
            Console.WriteLine("Invalid input. It cannot be empty.");
        }
    }

    public static int ReadInt(string label, int min = int.MinValue, int max = int.MaxValue)
    {
        while (true)
        {
            Console.Write(label);
            if (int.TryParse(Console.ReadLine(), out int value) && value > min && value <= max)
                return value;
            Console.WriteLine("Invalid input. Enter a valid whole number.");
        }
    }

    public static decimal ReadDecimal(string label, decimal min = decimal.MinValue)
    {
        while (true)
        {
            Console.Write(label);
            if (decimal.TryParse(Console.ReadLine(), out decimal value) && value >= min)
                return value;
            Console.WriteLine("Invalid input. Enter a valid number.");
        }
    }

    public static double ReadDouble(string label, double min = double.MinValue)
    {
        while (true)
        {
            Console.Write(label);
            if (double.TryParse(Console.ReadLine(), out double value) && value >= min)
                return value;
            Console.WriteLine("Invalid input. Enter a valid number.");
        }
    }
}