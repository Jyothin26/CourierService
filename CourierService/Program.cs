using CourierService.Models;
using CourierService.Services;
using CourierService.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;

public class Program
{
    public static void Main(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("Offers.json", optional: false, reloadOnChange: true)
            .Build();

        var offers = configuration.GetSection("Offers").Get<List<Offer>>();

        // --- Setup Dependency Injection ---
        var serviceCollection = new ServiceCollection()
            .AddSingleton<ICostEstimationService, CostEstimationService>()
            .AddSingleton<IDeliveryScheduler, DeliveryScheduler>();

        if (offers != null)
        {
            foreach (var offer in offers)
            {
                serviceCollection.AddSingleton<IOffer>(offer);
            }
        }

        var serviceProvider = serviceCollection.BuildServiceProvider();

        // --- Input Parsing with Validation ---
        
        // 1. Get Base Cost and Package Count
        var (baseCost, packageCount) = GetValidInput(
            "Enter Base Delivery Cost and Number of Packages (e.g., 100 5):",
            parts =>
            {
                if (parts.Length != 2) throw new FormatException("Please provide exactly 2 values.");
                if (!int.TryParse(parts[0], out int cost) || !int.TryParse(parts[1], out int count))
                {
                    throw new FormatException("Both values must be valid integers.");
                }
                if (cost <= 0 || count <= 0) throw new ArgumentException("Values must be positive.");
                return (cost, count);
            });

        // 2. Get Package Details (existing robust loop)
        var packages = new List<Package>();
        Console.WriteLine("Enter Package Details (pkg_id pkg_weight distance offer_code):");
        while (packages.Count < packageCount)
        {
            Console.Write($"Package {packages.Count + 1}/{packageCount}: ");
            try
            {
                var pkgLine = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(pkgLine))
                {
                    throw new FormatException("Input cannot be empty.");
                }

                var parts = pkgLine.Split(' ');
                if (parts.Length != 4)
                {
                    throw new FormatException("Please provide exactly 4 values. If no offer code, use NA.");
                }

                string id = parts[0];
                if (!int.TryParse(parts[1], out int weight) || !int.TryParse(parts[2], out int distance))
                {
                     throw new FormatException("Weight and distance must be valid integers.");
                }
                
                string offerCode = parts[3];

                if (weight <= 0 || distance <= 0)
                {
                    throw new ArgumentException("Weight and distance must be positive.");
                }
                
                packages.Add(new Package(id, weight, distance, offerCode));
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"   -> Error: {ex.Message} Please try again.");
                Console.ResetColor();
            }
        }
        
        // 3. Get Vehicle Details
        var (vehicleCount, maxSpeed, maxWeight) = GetValidInput(
             "Enter Number of Vehicles, Max Speed, and Max Weight (e.g., 2 70 200):",
             parts =>
             {
                 if (parts.Length != 3) throw new FormatException("Please provide exactly 3 values.");
                 if (!int.TryParse(parts[0], out int vCount) || !int.TryParse(parts[1], out int speed) || !int.TryParse(parts[2], out int weight))
                 {
                     throw new FormatException("All values must be valid integers.");
                 }
                 if (vCount <= 0 || speed <= 0 || weight <= 0) throw new ArgumentException("All values must be positive.");
                 return (vCount, speed, weight);
             });


        // --- Service Execution ---
        var costService = serviceProvider.GetRequiredService<ICostEstimationService>();
        costService.CalculateCosts(packages, baseCost);

        var schedulerService = serviceProvider.GetRequiredService<IDeliveryScheduler>();
        schedulerService.ScheduleDeliveries(packages, vehicleCount, maxSpeed, maxWeight);

        // --- Output ---
        Console.WriteLine("\n--- Output ---");
        foreach (var package in packages.OrderBy(p => p.Id))
        {
            string deliveryTime = package.DeliveryTime.HasValue ? $"{package.DeliveryTime:F2}" : "N/A";
            Console.WriteLine($"{package.Id} {package.Discount:F2} {package.TotalCost:F2} {deliveryTime}");
        }
    }

    /// <summary>
    /// A reusable helper method to prompt for and validate user input.
    /// It will continue to prompt the user until the input is valid.
    /// </summary>
    /// <typeparam name="T">The type of the expected parsed result.</typeparam>
    /// <param name="prompt">The message to display to the user.</param>
    /// <param name="parser">A function that takes the split input and returns the parsed value or throws an exception.</param>
    /// <returns>The successfully parsed value.</returns>
    private static T GetValidInput<T>(string prompt, Func<string[], T> parser)
    {
        while (true)
        {
            Console.WriteLine(prompt);
            try
            {
                var line = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(line))
                {
                    throw new FormatException("Input cannot be empty.");
                }
                return parser(line.Split(' '));
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"   -> Error: {ex.Message} Please try again.");
                Console.ResetColor();
            }
        }
    }
}
