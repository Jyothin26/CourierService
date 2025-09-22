using System;
using CourierService.Models;
using CourierService.Services.Interfaces;

namespace CourierService.Services;

public class Offer: IOffer
{
    // Properties to hold the rules, loaded from JSON
    public string OfferCode { get; set; } = string.Empty;
    public double DiscountPercentage { get; set; }
    public int MinDistance { get; set; }
    public int MaxDistance { get; set; }
    public int MinWeight { get; set; }
    public int MaxWeight { get; set; }

    public bool IsApplicable(int weight, int distance)
    {
        return distance >= MinDistance && distance <= MaxDistance &&
               weight >= MinWeight && weight <= MaxWeight;
    }

    public double GetDiscountPercentage(Package package)
    {
        return IsApplicable(package.Weight, package.Distance) ? DiscountPercentage : 0.0;
    }
}

