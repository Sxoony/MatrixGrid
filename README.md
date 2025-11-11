# Matrix Pattern Generator
A C# console application that generates and displays a custom 5x5 matrix pattern with conditional character replacement.

## Description
This project creates a 5x5 matrix populated with sequential numbers (1-5) and displays it with a unique pattern. The program replaces specific interior matrix values with the character 'R', creating a bordered effect where only the outer edges show numbers while the interior displays 'R' characters. This demonstrates fundamental concepts of multi-dimensional arrays, nested loops, and conditional formatting in C#.

## Features
- **5x5 Matrix Generation** - Automatically populates a two-dimensional array with sequential values
- **Pattern Display** - Conditional output showing numbers on borders and 'R' in the interior
- **Nested Loop Implementation** - Efficient iteration through matrix rows and columns
- **Conditional Formatting** - Dynamic character replacement based on position

## Technologies
- **Language/Framework:** C# / .NET (compatible with .NET 6+)
- **Libraries:** 
  - System (Console I/O)

## How to Run (Local)
1. **Clone:** `git clone https://github.com/Sxoony/Matrix-Pattern-Generator.git`
2. **Navigate:** `cd Matrix-Pattern-Generator`
3. **Setup:**
   - Open the solution in Visual Studio 2022 or later
   - Or open in Visual Studio Code with C# extension
4. **Run:**
   - Press F5 in Visual Studio, or
   - Run `dotnet run` in terminal

## Expected Output
The program generates and displays the following pattern:
```
12345
1RRR5
1RRR5
1RRR5
12345
```

## How It Works
1. **Array Initialization** - Creates three arrays: two 1D arrays (arrX, arrY) and one 2D array (arrXY)
2. **Population** - Fills the 2D array with values 1-5 in each row and column
3. **Display Logic:**
   - First and last rows (i=0, i=4) display actual numbers
   - First and last columns (j=0, j=4) display actual numbers
   - Interior cells (i=1-3, j=1-3) display 'R' character
   - Creates a "border" effect around a center of 'R' characters

## Code Structure
```
MatrixBonus/
└── Program.cs         # Main program with matrix generation and display logic
```

## Learning Objectives
- Multi-dimensional array manipulation
- Nested loop iteration
- Conditional output formatting
- Matrix boundary detection
- Console-based pattern generation

## Author
**Zamir Kruger**  
Matrix Bonus Project