using System;

namespace CourierService.Models;

public class Package(string id, int weight, int distance, string offerCode)
{
    public string Id { get; } = id;
    public int Weight { get; } = weight;
    public int Distance { get; } = distance;
    public string OfferCode { get; } = offerCode;
    public double Discount { get; set; }
    public double TotalCost { get; set; }
    public double? DeliveryTime { get; set; }
}

