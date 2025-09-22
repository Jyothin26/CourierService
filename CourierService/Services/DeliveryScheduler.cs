using System;
using CourierService.Models;
using CourierService.Services.Interfaces;

namespace CourierService.Services;

public class DeliveryScheduler : IDeliveryScheduler
{
    public void ScheduleDeliveries(List<Package> packages, int vehicleCount, int maxSpeed, int maxWeight)
    {
        var vehicles = Enumerable.Range(1, vehicleCount).Select(id => new Vehicle(id)).ToList();
        var remainingPackages = new HashSet<Package>(packages);

        while (remainingPackages.Count != 0)
        {
            double currentTime = vehicles.Min(v => v.AvailableAtTime);
            var vehicle = vehicles.First(v => v.AvailableAtTime <= currentTime);
            
            var bestShipment = FindBestShipmentGreedy([.. remainingPackages], maxWeight);

            if (bestShipment != null && bestShipment.Packages.Count != 0)
            {
                foreach (var pkg in bestShipment.Packages)
                {
                    // Truncation applied to final delivery time
                    pkg.DeliveryTime = TruncateToTwoDecimals(currentTime + (double)pkg.Distance / maxSpeed);
                    remainingPackages.Remove(pkg);
                }

                // Truncation applied to trip duration calculation
                double oneWayTime = TruncateToTwoDecimals((double)bestShipment.MaxDistance / maxSpeed);
                double tripDuration = 2 * oneWayTime;

                // Truncation applied to the vehicle's next available time
                vehicle.AvailableAtTime = TruncateToTwoDecimals(currentTime + tripDuration);
            }
        }
    }

    private static Shipment? FindBestShipmentGreedy(List<Package> availablePackages, int maxWeight)
    {
        var sortedPackages = availablePackages.OrderByDescending(p => p.Weight).ToList();
        Shipment bestShipment = new([]);

        for (int i = 0; i < sortedPackages.Count; i++)
        {
            var currentPackage = sortedPackages[i];
            if (currentPackage.Weight > maxWeight) continue;

            var currentShipmentPackages = new List<Package> { currentPackage };
            int currentWeight = currentPackage.Weight;

            for (int j = i + 1; j < sortedPackages.Count; j++)
            {
                var nextPackage = sortedPackages[j];
                if (currentWeight + nextPackage.Weight <= maxWeight)
                {
                    currentShipmentPackages.Add(nextPackage);
                    currentWeight += nextPackage.Weight;
                }
            }
            
            var currentShipment = new Shipment(currentShipmentPackages);

            if (IsBetterShipment(currentShipment, bestShipment))
            {
                bestShipment = currentShipment;
            }
        }
        
        return bestShipment.Packages.Count != 0 ? bestShipment : null;
    }
    
    private static bool IsBetterShipment(Shipment candidate, Shipment best)
    {
        if (candidate.PackageCount > best.PackageCount) return true;
        if (candidate.PackageCount < best.PackageCount) return false;
        
        if (candidate.TotalWeight > best.TotalWeight) return true;
        if (candidate.TotalWeight < best.TotalWeight) return false;

        return false;
    }

    /// <summary>
    /// Truncates a double to two decimal places by cutting off remaining digits, to match given output format.
    /// Ideally this is not the right approach. We must use Math.Round or similar for financial calculations.
    /// But the problem statement's example output suggests truncation is expected.
    /// </summary>
    private static double TruncateToTwoDecimals(double value)
    {
        return Math.Truncate(value * 100) / 100.0;
    }
}
