using System;
using CourierService.Models;

namespace CourierService.Services.Interfaces;

public interface ICostEstimationService
{
void CalculateCosts(List<Package> packages, int baseCost);
}
