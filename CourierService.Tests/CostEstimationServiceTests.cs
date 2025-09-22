using System;
using CourierService.Models;
using CourierService.Services;
using CourierService.Services.Interfaces;

namespace CourierService.Tests;

public class CostEstimationServiceTests
{
    private readonly ICostEstimationService _costService;

    public CostEstimationServiceTests()
    {
        // Arrange: Create a known list of offers for our test environment.
        // This isolates the test from the external offers.json file.
        var offers = new List<IOffer>
        {
            new Offer
            {
                OfferCode = "OFR001", DiscountPercentage = 0.10,
                MinDistance = 0, MaxDistance = 199,
                MinWeight = 70, MaxWeight = 200
            },
            new Offer
            {
                OfferCode = "OFR003", DiscountPercentage = 0.05,
                MinDistance = 50, MaxDistance = 250,
                MinWeight = 10, MaxWeight = 150
            }
        };

        // Create the service instance with our test offers.
        _costService = new CostEstimationService(offers);
    }

    [Fact]
    public void CalculateCosts_WithValidOffer_AppliesCorrectDiscount()
    {
        // Arrange
        var package = new Package("PKG1", 100, 100, "OFR001");
        var packages = new List<Package> { package };
        int baseCost = 100;
        // Expected cost: 100 + (100 * 10) + (100 * 5) = 1600
        // Expected discount: 1600 * 10% = 160
        // Expected total: 1600 - 160 = 1440

        // Act
        _costService.CalculateCosts(packages, baseCost);

        // Assert
        Assert.Equal(160, package.Discount);
        Assert.Equal(1440, package.TotalCost);
    }

    [Fact]
    public void CalculateCosts_WithUnmetCriteria_AppliesZeroDiscount()
    {
        // Arrange: Weight is too low for OFR001 (min 70)
        var package = new Package("PKG1", 50, 100, "OFR001");
        var packages = new List<Package> { package };
        int baseCost = 100;
        // Expected cost: 100 + (50 * 10) + (100 * 5) = 1100
        
        // Act
        _costService.CalculateCosts(packages, baseCost);

        // Assert
        Assert.Equal(0, package.Discount);
        Assert.Equal(1100, package.TotalCost);
    }
}
