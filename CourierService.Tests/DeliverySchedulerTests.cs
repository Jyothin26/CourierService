using System;
using CourierService.Models;
using CourierService.Services;

namespace CourierService.Tests;

public class DeliverySchedulerTests
{
    private readonly DeliveryScheduler _scheduler;

    public DeliverySchedulerTests()
    {
        _scheduler = new DeliveryScheduler();
    }

    [Fact]
    public void ScheduleDeliveries_WithGreedyAlgorithm_CorrectlySchedulesPackages()
    {
        // Arrange
        var packages = new List<Package>
        {
            new("PKG1", 50, 30, "NA"),  // Lightest
            new("PKG2", 75, 125, "NA"), // Heaviest
            new("PKG3", 175, 100, "NA"),// 2nd Heaviest
            new("PKG4", 110, 60, "NA")  // 3rd Heaviest
        };
        int vehicleCount = 2;
        int maxSpeed = 70;
        int maxWeight = 200;

        // Act
        _scheduler.ScheduleDeliveries(packages, vehicleCount, maxSpeed, maxWeight);

        // Assert
        // The greedy algorithm prioritizes heavier packages.
        // Trip 1 (Vehicle 1): PKG3 (175kg). Can't fit anything else.
        //     - Farthest distance is 100km. Trip time = (100/70) * 2 = 2.86 hrs.
        //     - PKG3 delivery time = 100 / 70 = 1.43 hrs.
        // Trip 2 (Vehicle 2): PKG2 (75kg) + PKG4 (110kg) = 185kg. (It picks heaviest remaining)
        //     - Farthest distance is 125km. Trip time = (125/70) * 2 = 3.57 hrs.
        //     - PKG2 delivery time = 125 / 70 = 1.79 hrs.
        //     - PKG4 delivery time = 60 / 70 = 0.86 hrs.
        // Trip 3 (Vehicle 1, now free at 2.86 hrs): PKG1 (50kg)
        //     - Delivery time = 2.86 (start time) + (30 / 70) = 3.29 hrs.
        
        var pkg1 = packages.First(p => p.Id == "PKG1");
        var pkg2 = packages.First(p => p.Id == "PKG2");
        var pkg3 = packages.First(p => p.Id == "PKG3");
        var pkg4 = packages.First(p => p.Id == "PKG4");

        Assert.Equal(3.29, pkg1.DeliveryTime ?? 0, 2);
        Assert.Equal(1.79, pkg2.DeliveryTime ?? 0, 2);
        Assert.Equal(1.43, pkg3.DeliveryTime ?? 0, 2);
        Assert.Equal(0.86, pkg4.DeliveryTime ?? 0, 2);
    }
}
