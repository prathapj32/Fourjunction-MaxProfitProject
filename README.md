
# Max Profit Problem

## Problem Description
Mr. X owns a large strip of land in Mars Land. He can develop the land by building **Theatres**, **Pubs**, or **Commercial Parks**. Each building type takes a fixed amount of time to build and generates earnings per time unit once built.

### Building Specifications
| Type            | Build Time (Units) | Land Coverage | Earning Rate (Per Time Unit) |
|---------------|--------------------|--------------|-------------------------------|
| Theatre (T)    | 5                  | 2x1 parcel   | $1500                         |
| Pub (P)        | 4                  | 1x1 parcel   | $1000                         |
| Commercial Park (C) | 10           | 3x1 parcel   | $3000                         |

- **Assumptions:**
    - Infinite land capacity.
    - No parallel construction: Only one property can be developed at a time.
    - Once built, a building generates earnings for the remaining time units.

## Objective
Given a total time `n`, determine the optimal combination of buildings that maximizes total earnings.

### Constraints
- A building can be developed only if the required build time fits in the remaining time units.
- Earnings are calculated based on operational time after construction is complete.

## Input
A comma-separated list of time units, e.g.:
```
7,8,13
```

## Output
For each time unit, the program prints:
- Time Unit
- Maximum Earnings
- All possible combinations of buildings that yield maximum earnings.

### Sample Output

#### Test Case 1  
```
Time Unit: 7  
Earnings: $3000  
Solutions  
1. T: 1 P: 0 C: 0  
2. T: 0 P: 1 C: 0  
```

#### Test Case 2  
```
Time Unit: 8  
Earnings: $4500  
Solutions  
1. T: 1 P: 0 C: 0  
```

#### Test Case 3  
```
Time Unit: 13  
Earnings: $16500  
Solutions  
1. T: 2 P: 0 C: 0  
```

## Approach
- The solution uses **Dynamic Programming (DP)** to track the best achievable earnings at each time unit.
- A list of choices is maintained to store all unique combinations of buildings yielding the max profit.
- No parallel development is allowed: Each building occupies consecutive time units.

## How to Run
1. Open the solution in Visual Studio or any C# compatible IDE.
2. Build and run the project.
3. Enter the time units (comma-separated) when prompted.
4. View the optimized building combinations and earnings.

## Example Input
```
Enter time units (comma separated, e.g. 7,8,13): 7,8,13
```

## Example Output
```
Time Unit: 7  
Earnings: $3000  
Solutions  
1. T: 1 P: 0 C: 0  
2. T: 0 P: 1 C: 0  

Time Unit: 8  
Earnings: $4500  
Solutions  
1. T: 1 P: 0 C: 0  

Time Unit: 13  
Earnings: $16500  
Solutions  
1. T: 2 P: 0 C: 0  
```

## Author
Prathap Jagarlamudi
"# prathapj32-Fourjunction-MaxProfitProject" 
