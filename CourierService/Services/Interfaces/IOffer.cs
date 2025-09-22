using System;
using CourierService.Models;

namespace CourierService.Services.Interfaces;

public interface IOffer
{
    string OfferCode { get; }
    bool IsApplicable(int weight, int distance);
    double GetDiscountPercentage(Package package);
}
