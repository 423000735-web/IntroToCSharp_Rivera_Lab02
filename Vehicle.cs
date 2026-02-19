using System;

public class Vehicle
{
    private string vehicleID;
    private string modelName;

    // Encapsulation via Properties
    public string VehicleID
    {
        get => vehicleID;
        set => vehicleID = value ?? throw new ArgumentException("Invalid ID");
    }

    public string ModelName
    {
        get => modelName;
        set => modelName = value ?? throw new ArgumentException("Invalid model");
    }

    // Constructor
    public Vehicle(string id, string model)
    {
        VehicleID = id;
        ModelName = model;
    }

    // Polymorphism (virtual)
    public virtual double CalculateRange()
    {
        return 0;
    }
}
