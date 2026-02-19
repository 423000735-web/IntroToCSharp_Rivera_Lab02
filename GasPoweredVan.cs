using System;

public class GasPoweredVan : Vehicle
{
    private double fuelLevel;

    public double FuelLevel
    {
        get => fuelLevel;
        set
        {
            if (value < 0 || value > 100)
                throw new ArgumentException("Fuel must be 0-100");
            fuelLevel = value;
        }
    }

    public GasPoweredVan(string id, string model, double fuel)
        : base(id, model)
    {
        FuelLevel = fuel;
    }

    public override double CalculateRange()
    {
        if (FuelLevel < 5)
            throw new InvalidOperationException("Fuel too low!");

        return FuelLevel * 5; // example: 5km per %
    }
}
