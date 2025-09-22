using System;

namespace CourierService.Models;

public class Vehicle(int id)
{
    public int Id { get; } = id;
    public double AvailableAtTime { get; set; } = 0.0;
}
