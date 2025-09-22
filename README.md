# Courier Service Cost & Delivery Estimator

This is a .NET console application that calculates the cost and estimated delivery time for a set of packages based on their weight, distance, available offers, and vehicle availability.

The application first calculates the delivery cost for each package, applying discounts based on configurable offer codes. It then schedules the deliveries by loading packages onto a fleet of vehicles in the most optimal way to ensure timely delivery.

## Core Logic

The solution is divided into two main services:

1.  **Cost Estimation Service**:
    * Calculates the base cost for each package using the formula: `BaseCost + (Weight * 10) + (Distance * 5)`.
    * Applies a discount if a package's properties (weight, distance) match the criteria for its provided offer code.
    * Offer criteria are loaded from the `Offers.json` file.

2.  **Delivery Scheduler Service**:
    * Simulates a fleet of vehicles to deliver packages.
    * At any given time, it identifies the next available vehicle.
    * It then determines the **optimal shipment** for that vehicle from the pool of remaining packages. The optimization prioritizes:
        1.  The shipment with the maximum number of packages.
        2.  The heaviest shipment (if package counts are equal).
    * Delivery times are calculated based on the vehicle's availability and the travel distance at a maximum speed.

## Project Structure

The solution follows a standard .NET project structure, separating application code from testing code.

* **CourierService/**: The main console application project.
    * `Program.cs`: The application's entry point, responsible for handling user input and coordinating the services.
    * **Models/**: Contains the data structures (`Package.cs`, `Vehicle.cs`, `Shipment.cs`).
    * **Services/**: Contains the core logic (`CostEstimationService.cs`, `DeliveryScheduler.cs`).
    * **Interfaces/**: Defines the contracts for the services (`ICostEstimationService.cs`, `IDeliveryScheduler.cs`).
    * `Offers.json`: A configurable JSON file defining the available discount offers.
* **CourierService.Tests/**: A separate xUnit test project.
    * `CostEstimationServiceTests.cs`: Unit tests for the cost calculation and discount logic.
    * `DeliverySchedulerTests.cs`: Unit tests for the delivery scheduling logic.

## How to Set Up and Run

### Prerequisites

* [.NET 8.0 SDK](https://dotnet.microsoft.com/download)

### Running the Application

1.  **Clone the repository:**
    ```bash
    git clone https://github.com/Jyothin26/CourierService.git
    cd CourierService
    ```

2.  **Run the project:**
    From the root directory of the solution, use the `dotnet run` command and specify the main project:
    ```bash
    dotnet run --project CourierService
    ```

3.  **Follow the on-screen prompts** to enter the base delivery cost, number of packages, package details, and vehicle information.

    **Example Input:**
    ```
    Enter Base Delivery Cost and Number of Packages (e.g., 100 5):
    100 5
    Enter Package Details (pkg_id pkg_weight distance offer_code):
    Package 1/5: PKG1 50 30 OFR001
    Package 2/5: PKG2 75 125 OFR008
    Package 3/5: PKG3 175 100 OFR003
    Package 4/5: PKG4 110 60 OFR002
    Package 5/5: PKG5 155 95 NA
    Enter Number of Vehicles, Max Speed, and Max Weight (e.g., 2 70 200):
    2 70 200
    ```

    **Example Output:**
    ```
    --- Output ---
    PKG1 0.00 750.00 3.98
    PKG2 0.00 1475.00 1.78
    PKG3 0.00 2350.00 1.42
    PKG4 105.00 1395.00 0.85
    PKG5 0.00 2125.00 4.19
    ```

### Running the Tests

To run the unit tests, navigate to the root directory of the solution and run the `dotnet test` command:

```bash
dotnet test