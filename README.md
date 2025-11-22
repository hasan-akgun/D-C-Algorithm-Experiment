# Dock Optimization Algorithm Project

A C# application that implements and compares two algorithmic approaches (Sequential and Divide & Conquer) for optimizing dock operations based on truck scheduling data.

## Environment

- **Language:** C# (.NET 10.0)
- **Platform:** Windows
- **Runtime:** .NET Runtime
- **Build Tool:** dotnet CLI

## Dependencies

- **.NET SDK 10.0** - Required to build and run the project
- **CsvHelper 33.1.0** - NuGet package for reading and parsing CSV files
  - Automatically installed during project build

## Project Structure

```
Assignment/
├── README.md                    # This file
├── run_experiment.bat           # Batch script to run the experiment
├── data/
│   └── dock_logs.csv           # Sample dock operations data (1408 records)
└── src/
    ├── algorithm-project.csproj # Project configuration
    ├── algorithm-project.sln    # Solution file
    ├── Program.cs              # Main entry point
    ├── AlgorithmMethods.cs      # Abstract base class for algorithms
    ├── SequantialMethod.cs      # Sequential algorithm implementation
    ├── DivideConquerMethod.cs   # Divide & Conquer algorithm implementation
    ├── MatrixCreator.cs         # Converts CSV data to optimization matrix
    ├── DocksCreator.cs          # Dock data parsing from CSV
    └── Dock.cs                  # Dock model class
```

## How to Run

### Method 1: Using the Batch Script (Recommended)

Simply double-click or run the batch file:

```batch
run_experiment.bat
```

This will compile the project in Release mode and execute it interactively.

### Method 2: Using Command Line

Navigate to the workspace directory and run:

```powershell
dotnet run --configuration Release --project "./src" --property:WarningLevel=0
```

### Interactive Execution

Once the program starts, follow the prompts:

1. **Enter slot length (in minutes):** Specify the time slot duration for analysis (e.g., 30, 60)
2. **Enter a day of month:** Specify the day of the month (e.g, 10, 22) 
3. **Select algorithm method:**
   - Enter `1` for Sequential Method
   - Enter `2` for Divide & Conquer Method

## Expected Outputs

### Console Output

The program will display:

1. **Matrix Display:** Visualization of the dock assignment matrix for the specified slot length

2. **Performance Measurements:** 
   - 20 consecutive runs of the selected algorithm
   - Execution time in milliseconds for each run
   - Example:
     ```
     1. Run: 45.32 - Sequential
     2. Run: 43.18 - Sequential
     ...
     20. Run: 44.75 - Sequential
     ```

3. **Performance Statistics:**
   - **Best Count:** Optimal number of docks needed for the given configuration
   - **Best Row Index:** The dock assignment that achieves the best count
   - **Alternative Solutions:** Other row indices with the same optimal count (if any)
   - **Mean Time:** Average execution time across all 20 runs (in milliseconds)
   - **Standard Deviation (StDev):** Measure of performance consistency

### Example Output

```
Choose a slot length(minute): 60
[Matrix Display...]

Choose a method(sequential: 1, d&c: 2): 1

1. Run: 42.15 - Sequential
2. Run: 41.89 - Sequential
...
20. Run: 43.22 - Sequential
Best Count: 3, Best Row Index: 2, Mean Time: 42.51, StDev: 0.87
```

## Data Format

The `dock_logs.csv` file contains truck dock operation records with the following fields:

- **date:** Date of operation (YYYY-MM-DD)
- **dock_id:** Identifier of the dock (Dock-1, Dock-2, etc.)
- **truck_id:** Identifier of the truck (TRK-XXXX)
- **carrier:** Logistics company name
- **order_id:** Order identifier (ORD-XXXXX)
- **arrival_time:** Truck arrival timestamp
- **departure_time:** Truck departure timestamp
- **load_type:** Type of operation (inbound/outbound)
- **weight_kg:** Weight of cargo in kilograms
- **priority:** Priority level (high/normal)
- **facility_timezone:** Timezone of the facility

## Algorithm Comparison

### Sequential Method
- Iterative approach that processes dock assignments linearly
- Suitable for smaller datasets
- Baseline performance metric

### Divide & Conquer Method
- Recursive approach that divides the problem into smaller subproblems
- Optimized for larger datasets
- Potentially better performance characteristics

Both methods aim to find the minimum number of docks required to handle all truck operations without conflicts.

## Building the Project

To build the project manually:

```powershell
dotnet build --configuration Release
```

## Troubleshooting

- **"Invalid method choice" error:** Ensure you enter either `1` or `2` when selecting the algorithm
- **CSV file not found:** Verify that `dock_logs.csv` exists in the `data/` directory
- **.NET Runtime error:** Ensure .NET 10.0 SDK is installed on your system

## Notes

- The Release configuration is used for performance measurements as it provides optimized compilation
- Results are averaged over 20 runs to ensure statistical reliability
- Performance metrics exclude garbage collection time by forcing collection before each measurement
