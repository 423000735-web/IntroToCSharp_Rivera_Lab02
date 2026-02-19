using System;

class Program
{
    static void Main()
    {
        try
        {
            // Normal cases
            Vehicle bus1 = new ElectricBus("B1", "Tesla", 80);
            Vehicle van1 = new GasPoweredVan("V1", "Toyota", 50);

            Console.WriteLine("Bus range: " + bus1.CalculateRange());
            Console.WriteLine("Van range: " + van1.CalculateRange());

            // Exception tests
            Vehicle busLow = new ElectricBus("B2", "E-Bus", 4);   // Battery < 5%
            Console.WriteLine("Bus range: " + busLow.CalculateRange());

            Vehicle vanLow = new GasPoweredVan("V2", "Van", 3);    // Fuel < 5%
            Console.WriteLine("Van range: " + vanLow.CalculateRange());

            Vehicle busNeg = new ElectricBus("B3", "BadBus", -10); // Negative battery
            Console.WriteLine("Bus range: " + busNeg.CalculateRange());
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine(ex.Message);  // will show "Battery too low!" or "Fuel too low!"
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);  // will show "Invalid battery/fuel value!"
        }
        finally
        {
            Console.WriteLine("System Shutdown");
        }
    }
}
