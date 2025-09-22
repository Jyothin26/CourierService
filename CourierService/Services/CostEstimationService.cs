using System;
using CourierService.Models;
using CourierService.Services.Interfaces;

namespace CourierService.Services;

public class CostEstimationService : ICostEstimationService
{
    private readonly IReadOnlyDictionary<string, IOffer> offers;

    public CostEstimationService(IEnumerable<IOffer> offers)
    {
        // We store offers in a dictionary for fast lookup.
        this.offers = offers.ToDictionary(o => o.OfferCode);
    }

    public void CalculateCosts(List<Package> packages, int baseCost)
    {
        foreach (var package in packages)
        {
            // Delivery Cost = Base Delivery Cost + (Package Total Weight * 10) + (Distance to Destination * 5)
            double deliveryCost = baseCost + (package.Weight * 10) + (package.Distance * 5);
            double discountPercentage = 0.0;

            // Find and apply the correct offer strategy.
            if (offers.TryGetValue(package.OfferCode, out var offer))
            {
                discountPercentage = offer.GetDiscountPercentage(package);
            }

            package.Discount = deliveryCost * discountPercentage;
            package.TotalCost = deliveryCost - package.Discount;
        }
    }
}
