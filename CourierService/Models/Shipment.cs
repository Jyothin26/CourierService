using System;

namespace CourierService.Models;

public class Shipment(List<Package> packages)
{
    public List<Package> Packages { get; } = packages;
    public int TotalWeight => Packages.Sum(p => p.Weight);
    public int PackageCount => Packages.Count;
    public int MaxDistance => Packages.Count != 0 ? Packages.Max(p => p.Distance) : 0;
}
