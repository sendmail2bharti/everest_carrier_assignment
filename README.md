# Carrier Cost Estimation

A simple console application written in C# to estimate shipping costs for different carrier types.

## Features

- Supports two carrier types: Standard and Express
- Calculates cost based on package weight and shipping distance
- Input validation for carrier type, weight, and distance
- Unit tests included

## Requirements

- .NET Framework (compatible with the project settings)
- Visual Studio or .NET CLI

## How to Build and Run

### Using Visual Studio

1. Open the `carriercostestimation.sln` file in Visual Studio.
2. Build the solution (F6 or Build > Build Solution).
3. Set `carriercostestimation` as the startup project.
4. Run the application (F5 or Debug > Start Debugging).

### Using .NET CLI

1. Navigate to the project directory:
   ```
   cd carriercostestimation
   ```
2. Build the project:
   ```
   dotnet build
   ```
3. Run the application:
   ```
   dotnet run
   ```

## Usage

When you run the application, it will prompt you for:

1. Carrier type: Enter "standard" or "express" (case-insensitive)
2. Package weight: Enter a positive number in kilograms
3. Distance: Enter a positive number in kilometers

The application will then display the estimated shipping cost.

Example:
```
Courier Cost Estimation
Enter carrier type (standard/express): standard
Enter package weight (kg): 10
Enter distance (km): 100
Estimated cost: $10.00
```

## Cost Calculation Formulas

- **Standard Carrier**: $5.00 base + $0.50 per kg + $0.05 per km
- **Express Carrier**: $10.00 base + $1.00 per kg + $0.10 per km

## Running Tests

### Using Visual Studio

1. Open Test Explorer (Test > Windows > Test Explorer)
2. Run all tests or select specific tests

### Using .NET CLI

1. Navigate to the test project directory:
   ```
   cd carriercostestimationtest
   ```
2. Run the tests:
   ```
   dotnet test
   ```

## Project Structure

- `ICarrier.cs`: Interface defining the carrier contract
- `CarrierFactory.cs`: Factory class for creating carrier instances
- `StandardCarrier.cs`: Implementation for standard shipping
- `ExpressCarrier.cs`: Implementation for express shipping
- `Program.cs`: Main application entry point
- `CarrierCost_UnitTest.cs`: Unit tests for the application

## Exception Handling

The application includes comprehensive exception handling:

- Invalid carrier types throw `ArgumentException`
- Non-numeric inputs for weight/distance are handled gracefully
- Negative or zero values for weight/distance throw `ArgumentException`

