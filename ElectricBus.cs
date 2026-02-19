using System;

public class ElectricBus : Vehicle
{
    private double batteryPercentage;

    public double BatteryPercentage
    {
        get => batteryPercentage;
        set
        {
            if (value < 0 || value > 100)
                throw new ArgumentException("Battery must be 0-100");
            batteryPercentage = value;
        }
    }

    public ElectricBus(string id, string model, double battery)
        : base(id, model) // Inheritance
    {
        BatteryPercentage = battery;
    }

    // Override
    public override double CalculateRange()
    {
        if (BatteryPercentage < 5)
            throw new InvalidOperationException("Battery too low!");

        return BatteryPercentage * 2; // example: 2km per %
    }
}
