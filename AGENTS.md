# AGENTS.md - Development Guidelines for Lego2

This document provides coding standards and development guidelines for AI agents working in this repository.

## Project Overview

**LEGO Dimensions Tag Generator** - A .NET 10.0 console application that generates NFC tag data for LEGO Dimensions game characters using cryptographic operations (TEA encryption, password hashing).

**Tech Stack:**
- Language: C# (.NET 10.0)
- Type: Console Application
- SDK: 10.0.102
- Features: ImplicitUsings enabled, Nullable reference types enabled

## Build, Lint, and Test Commands

### Building the Project

```bash
# Build in Debug mode (default)
dotnet build

# Build in Release mode
dotnet build -c Release

# Clean build artifacts
dotnet clean

# Restore NuGet dependencies
dotnet restore

# Build without restoring first
dotnet build --no-restore
```

### Running the Application

```bash
# Run the application
dotnet run

# Run in Release mode
dotnet run -c Release

# Run without rebuilding
dotnet run --no-build
```

### Testing

**Note:** No test project currently exists in this codebase.

```bash
# Run all tests (when test project is added)
dotnet test

# Run tests in specific class
dotnet test --filter "FullyQualifiedName~ClassName"

# Run single test method
dotnet test --filter "FullyQualifiedName=Namespace.ClassName.MethodName"

# List all tests without running
dotnet test --list-tests
```

### Publishing

```bash
# Publish for distribution
dotnet publish -c Release

# Publish as self-contained (includes .NET runtime)
dotnet publish -c Release --self-contained -r win-x64
```

## Code Style Guidelines

### Import/Using Statements

- Place explicit `using` statements at the top of the file
- Use alphabetical ordering for using statements
- ImplicitUsings is enabled (automatically imports System, System.Collections.Generic, System.IO, System.Linq, etc.)
- Only add explicit usings for namespaces not included in implicit usings

```csharp
using System.Text;

namespace LegoDimensionsTool
{
    // Classes follow
}
```

### Formatting Conventions

**Braces and Indentation:**
- Use Allman style (opening brace on new line)
- 4-space indentation (no tabs)
- Closing braces aligned with opening statement

```csharp
if (condition)
{
    DoSomething();
}
```

**Spacing:**
- Space after control flow keywords: `if (x)`, `for (int i = 0; i < n; i++)`
- No space before opening parenthesis in method calls: `Console.WriteLine(value)`
- Space around binary operators: `x + y`, `a == b`, `i < count`
- No space around unary operators: `!flag`, `i++`

**Other:**
- Always use semicolons at end of statements (required in C#)
- Use double quotes for strings: `"text"`
- Use string interpolation: `$"Value: {value}"`
- Use verbatim strings when needed: `@"path\to\file"`

### Naming Conventions

| Element | Convention | Example |
|---------|-----------|---------|
| Files | PascalCase | `Program.cs`, `TagGenerator.cs` |
| Classes | PascalCase | `Program`, `TagEncoder` |
| Interfaces | IPascalCase | `ITagGenerator` |
| Methods | PascalCase | `CalculatePassword`, `EncryptCharacterId` |
| Local variables | camelCase | `uidHex`, `charId`, `buffer` |
| Parameters | camelCase | `uidHex`, `charId`, `value` |
| Constants | camelCase | `delta`, `sum` |
| Properties | PascalCase | `CharacterId`, `TagData` |

**Method Naming:**
- Use verb-based names describing action: `Calculate`, `Encrypt`, `Validate`, `Parse`
- Boolean methods should start with `Is`, `Has`, `Can`: `IsValid`, `HasData`

### Type Usage

- Use explicit type declarations for clarity
- Prefer specific types over `var` except for complex LINQ expressions
- Enable nullable reference types (already configured)
- Use nullable operators appropriately: `?.`, `??`, `??=`

```csharp
string uidHex = Console.ReadLine()?.Replace(":", "") ?? "";
uint charId;
byte[] uid = new byte[7];
var complexResult = Enumerable.Range(0, 14).Where(x => x % 2 == 0).Select(x => x * 2);
```

### Modern C# Features

Use modern C# features where appropriate:
- **Tuple returns**: `static (string, string) Method()` instead of out parameters
- **Expression-bodied members**: `static uint RotateLeft(uint x, int n) => (x << n) | (x >> (32 - n));`
- **Null-coalescing operators**: `?? ""`, `?.Property`
- **String interpolation**: `$"Result: {value}"`
- **TryParse pattern**: `if (!uint.TryParse(input, out uint result)) result = defaultValue;`
- **LINQ**: Use for data transformations and queries

### Error Handling

**Input Validation:**
- Use early return pattern for validation failures
- Validate input before processing
- Provide clear error messages to users

```csharp
if (uidHex.Length != 14)
{
    Console.WriteLine("Error: UID must be 7 bytes (14 hex characters).");
    return;
}
```

**TryParse Pattern:**
```csharp
if (!uint.TryParse(Console.ReadLine(), out uint charId))
{
    charId = 1; // Use default value
}
```

**Defensive Programming:**
- Use null-coalescing for potentially null values: `Console.ReadLine() ?? ""`
- Provide sensible defaults for missing data
- Currently, the codebase does not use try-catch blocks for user input errors
- For future enhancements, consider adding exception handling for file I/O or network operations

### Comments

- Use `//` for single-line comments
- Add comments for complex algorithms or non-obvious logic
- Use numbered steps for workflow clarity: `// 1. Calculate Password`
- Add section markers for logical groupings: `// Key Derivation`
- Describe the "why" rather than the "what" in comments
- Do NOT use XML documentation comments (`///`) unless creating public APIs

```csharp
// Calculate password using UID and LEGO copyright string
string pwd = CalculatePassword(uidHex);

// TEA Encryption with 32 rounds
for (int i = 0; i < 32; i++)
{
    sum += delta;
    v0 += ((v1 << 4) + k[0]) ^ (v1 + sum) ^ ((v1 >> 5) + k[1]);
}
```

## Project Structure

```
C:\dev\Lego2\
├── Program.cs           # Main application logic
├── Lego2.csproj        # Project configuration
├── Lego2.slnx          # Solution file
├── AGENTS.md           # This file
├── bin/                # Build output (not committed)
└── obj/                # Build intermediates (not committed)
```

## Best Practices

### Method Design
- Keep methods small and focused on a single responsibility
- Use static methods for utility functions without side effects
- Return tuples instead of using out parameters for multiple return values
- Prefer pure functions (no side effects) for calculation methods

### Data Transformations
- Use LINQ for data transformations: `.Where()`, `.Select()`, `.Concat()`
- Use `BitConverter` for byte/type conversions
- Chain string methods for readability: `.Replace(":").Replace(" ")`

### Console I/O Pattern
```csharp
Console.Write("Enter value: ");
string input = Console.ReadLine() ?? "";
// Validate and process...
Console.WriteLine($"Result: {result}");
```

## Future Enhancements

When extending this codebase:
- Consider separating concerns (move crypto logic to separate class)
- Add XML documentation for public methods if creating a library
- Add unit tests using xUnit: `dotnet new xunit -n Lego2.Tests`
- Add .gitignore file: `dotnet new gitignore`
- Consider adding .editorconfig for enforced code style consistency
- Implement proper exception handling for production scenarios
- Add configuration file support (appsettings.json) if needed
