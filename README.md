<div align="center">

<!-- Header Banner (Brand Palette: Navy #21384A · Blue #396685 · Teal #79ADAD) -->
<img src="https://capsule-render.vercel.app/api?type=waving&color=0:21384A,55:396685,100:79ADAD&height=210&section=header&text=CS%20Assignment%2003&fontSize=46&fontColor=F0F6FC&fontAlignY=38&desc=C%23%20%26%20.NET%2010%20Interactive%20Console%20Applications&descSize=17&descAlignY=60&animation=fadeIn" width="100%" alt="CS Assignment 03 Header" />

<br />

<!-- Stack Badges (Actual Repository Stack Only) -->
[![.NET 10](https://img.shields.io/badge/.NET-10.0-396685?style=for-the-badge&logo=dotnet&logoColor=FFFFFF&labelColor=21384A)](https://dotnet.microsoft.com/)
![C#](https://img.shields.io/badge/Language-C%23-79ADAD?style=for-the-badge&labelColor=21384A)
![Console Projects](https://img.shields.io/badge/Projects-3%20Console%20Apps-396685?style=for-the-badge&labelColor=21384A)
![Solution Format](https://img.shields.io/badge/Solution-.slnx-79ADAD?style=for-the-badge&labelColor=21384A)

<br />

**A multi-project C# / .NET 10 solution (`Assignment_03.slnx`) containing three interactive console applications: a FizzBuzz sequence generator, a prime number detector, and a login-gated random arithmetic test system.**

[Overview](#overview) · [Projects & Features](#projects--features) · [Tech Stack](#tech-stack) · [Project Structure](#project-structure) · [Getting Started](#getting-started) · [Code Review Notes](#code-review-notes) · [Author](#author)

</div>

---

## Overview

`CS_Assignment_03` is a C# assignment repository structured as a single Visual Studio XML solution ([`Assignment_03.slnx`](Assignment_03.slnx)) targeting **`.NET 10` (`net10.0`)** with no external NuGet dependencies. Each exercise is isolated into its own executable console project demonstrating control flow, integer input validation, basic algorithms, and object-oriented separation using classes and record classes.

| Project | Entry Point | Core Focus |
| :--- | :--- | :--- |
| **`FizzBuzzGame`** | [`FizzBuzzGame/Program.cs`](FizzBuzzGame/Program.cs) | Loop control flow, modulo conditionals, and `int.TryParse` input handling |
| **`PrimeNumbersDetection`** | [`PrimeNumbersDetection/Program.cs`](PrimeNumbersDetection/Program.cs) | Primality check up to $\sqrt{n}$ (`Math.Sqrt`) and interactive loop termination |
| **`testSystem`** | [`testSystem/Program.cs`](testSystem/Program.cs) | Authentication attempt tracking (`User` record class), random math quiz generation, and scoring (`Test` class) |

---

## Projects & Features

### 1. `FizzBuzzGame`
- Runs an interactive console loop prompting for an integer or `'exit'` (case-insensitive) to quit.
- Validates user input with `int.TryParse`, prompting `"Please enter a valid integer."` on invalid input.
- Iterates from `1` through the entered integer in `fizzBuzz(int number)` and outputs:
  - `"FizzBuzz"` for numbers divisible by both `3` and `5`
  - `"Fizz"` for numbers divisible by `3`
  - `"Buzz"` for numbers divisible by `5`
  - The number itself otherwise

### 2. `PrimeNumbersDetection`
- Runs an interactive console loop prompting for an integer or `'exit'` (case-insensitive) to quit.
- Validates user input with `int.TryParse`, prompting `"Please enter a valid integer."` on invalid input.
- Evaluates primality via `IsPrime(int number)`:
  - Returns `false` for values `<= 1`
  - Checks divisibility from `2` up to `Math.Sqrt(number)` and reports whether the number is prime

### 3. `testSystem` (*Omar Random Mathmatical Test System*)
- **Access Gate (`User` record class — [`testSystem/classes/User.cs`](testSystem/classes/User.cs)):**
  - Defines a `record class User` with `required` `userName` and `password` fields and a `ligonIn()` method.
  - Allows up to **3 login attempts** (`numberOfTries = 3`), decrementing remaining tries on failed logins and exiting when attempts reach `0`.
  - Local demo credentials are configured in [`testSystem/Program.cs`](testSystem/Program.cs).
- **Random Quiz Generation (`Test.generateQuestions` — [`testSystem/classes/Test.cs`](testSystem/classes/Test.cs)):**
  - Prompts for the desired number of questions (`short`).
  - Generates random integer operands in the range `1` to `100` (`rand.Next(1, 101)`).
  - Randomly selects an operator from six supported operations: `+`, `-`, `*`, `/`, `**` (integer-cast `Math.Pow`), and `%`.
  - Computes and stores integer expected answers for each generated question.
- **Interactive Quiz & Scoring (`Test.startTest`):**
  - Displays each generated question and parses user responses as integers via `int.TryParse`.
  - Reports `"Correct!"`, `"Wrong! The correct answer is ..."`, or `"Invalid input! The correct answer is ..."` for each question.
  - Prints the final score (`score` out of `numberOfQuestions`) and starts a new test prompt loop.

---

## Tech Stack

| Layer | Technology | Details |
| :--- | :--- | :--- |
| **Language** | C# | `<ImplicitUsings>enable</ImplicitUsings>`, `<Nullable>enable</Nullable>` |
| **Runtime & SDK** | .NET 10 (`net10.0`) | `Microsoft.NET.Sdk`, `OutputType: Exe` across all 3 projects |
| **Solution Format** | `.slnx` | Visual Studio XML solution ([`Assignment_03.slnx`](Assignment_03.slnx)) |
| **Libraries** | .NET Base Class Library | `System`, `System.Collections.Generic`, `Console`, `Random`, `Math` (zero third-party NuGet packages) |

---

## Project Structure

```text
CS_Assignment_03/
├── Assignment_03.slnx                         # Multi-project .NET solution
├── README.md                                  # Project documentation
├── .gitattributes
├── .gitignore
├── FizzBuzzGame/
│   ├── FizzBuzzGame.csproj                    # Console app targeting net10.0
│   └── Program.cs                             # Interactive FizzBuzz loop & fizzBuzz()
├── PrimeNumbersDetection/
│   ├── PrimeNumbersDetection.csproj           # Console app targeting net10.0
│   └── Program.cs                             # Interactive prime check & IsPrime()
└── testSystem/
    ├── testSystem.csproj                      # Console app targeting net10.0
    ├── Program.cs                             # Login flow & continuous test loop
    └── classes/
        ├── User.cs                            # User record class & ligonIn()
        └── Test.cs                            # Question generator & quiz runner
```

---

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) *(verified with `.NET SDK 10.0.115`)*

### 1. Clone the Repository

```bash
git clone https://github.com/omarek386/CS_Assignment_03.git
cd CS_Assignment_03
```

### 2. Build the Solution

```bash
dotnet build Assignment_03.slnx
```

> Verified output: builds all three projects (`FizzBuzzGame`, `PrimeNumbersDetection`, and `testSystem`) with **0 errors** (4 nullable-reference compiler warnings; see [Code Review Notes](#code-review-notes)).

### 3. Run Any Console Application

```bash
# Run FizzBuzzGame (type an integer, or 'exit' to quit)
dotnet run --project FizzBuzzGame/FizzBuzzGame.csproj

# Run PrimeNumbersDetection (type an integer, or 'exit' to quit)
dotnet run --project PrimeNumbersDetection/PrimeNumbersDetection.csproj

# Run testSystem (check local demo credentials in testSystem/Program.cs)
dotnet run --project testSystem/testSystem.csproj
```

### 4. Run Unit Tests

```bash
dotnet test Assignment_03.slnx
```

> Runs the xUnit suite in [`tests/Assignment_03.Tests/`](tests/Assignment_03.Tests/Assignment_03.Tests.csproj) against the unmodified application projects (72 tests total: 70 passing, 2 intentionally failing tests documenting confirmed defects in `testSystem/classes/Test.cs`; see [`docs/deep-review.md`](docs/deep-review.md)).

---

## Code Review Notes

> **Note:** The observations below are factual code-review notes and **non-breaking suggestions** based strictly on inspecting the current source files and `dotnet build` output. No source code has been modified in this documentation update.
>
> For the full file-by-file correctness, edge-case, complexity, error-handling, and prioritized fix analysis, see **[`docs/deep-review.md`](docs/deep-review.md)**.

### Strengths
- **Clean multi-project organization:** Each assignment exercise is cleanly isolated into its own `.csproj` under `Assignment_03.slnx` with zero unnecessary dependencies.
- **Modern target & compiler settings:** All projects target `net10.0` with `<Nullable>enable</Nullable>` and `<ImplicitUsings>enable</ImplicitUsings>`.
- **Efficient primality bound:** `PrimeNumbersDetection.Program.IsPrime` stops divisor checks at `Math.Sqrt(number)` rather than iterating up to `number - 1`.
- **Safe parsing & exit flow in two apps:** Both `FizzBuzzGame` and `PrimeNumbersDetection` use `int.TryParse` for numeric input validation and support an `'exit'` command.
- **Separation of concerns in `testSystem`:** User authentication (`User` record class with `required` members) and quiz logic (`Test`) are separated from `Program.cs`.

### Observed Risks & Issues
- **Nullable reference warnings (4 compiler warnings during `dotnet build`):**
  - `FizzBuzzGame/Program.cs` (L12) & `PrimeNumbersDetection/Program.cs` (L10): `input.ToLower()` triggers `CS8602` and can throw `NullReferenceException` if `Console.ReadLine()` returns `null` (e.g., EOF / redirected input).
  - `testSystem/Program.cs` (L37): `short.Parse(Console.ReadLine())` triggers `CS8604` and throws `FormatException` / `OverflowException` on invalid input; the `catch` block re-throws (`throw;`), terminating the process.
  - `testSystem/classes/Test.cs` (L47): `string userInput = Console.ReadLine();` triggers `CS8600` (`string?` assigned to non-nullable `string`).
- **32-bit integer overflow in `**` exponentiation (`testSystem/classes/Test.cs`, L22–L33):** Operands `num1` and `num2` are both generated in `1..100`, so `(int)Math.Pow(num1, num2)` overflows `int` for most generated pairs, yielding invalid/saturated integer answers.
- **Hardcoded demo credentials & plaintext console entry (`testSystem`):** Demo credentials are stored directly in `testSystem/Program.cs` (L11), and `User.ligonIn()` reads the password with `Console.ReadLine()`, echoing characters in plaintext.
- **No post-login exit path or count validation (`testSystem/Program.cs`, L31–L47):** After logging in, the `while (true)` loop has no exit command, and `numberOfQuestions <= 0` is not rejected before starting a test.
- **Silent no-op on non-positive numbers (`FizzBuzzGame/Program.cs`, L28):** Entering `0` or a negative integer produces no output and no validation message.
- **Naming conventions & typos:** Non-PascalCase methods (`fizzBuzz`, `ligonIn`, `generateQuestions`, `startTest`), typos (`ligonIn` in `User.cs`, `"Mathmatical"` in `testSystem/Program.cs`), and public fields instead of properties in `User`.
- **No automated tests:** There is currently no unit test project in the solution.

### Suggested Improvements *(Suggestions Only)*
1. **Resolve nullable & parse safety:** Guard `Console.ReadLine()` against `null` (e.g., `string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase)`), and replace `short.Parse` with `short.TryParse` plus a `> 0` bounds check so invalid input re-prompts instead of crashing.
2. **Bound exponentiation operands:** In `Test.generateQuestions`, restrict operands for `**` to small ranges (e.g., base `1..10`, exponent `0..4`) so `(int)Math.Pow(num1, num2)` stays accurate and within `int` range.
3. **Add graceful exit & bounds feedback:** Provide an `'exit'` option inside the post-login loop of `testSystem`, and print a helpful message when `number <= 0` in `FizzBuzzGame`.
4. **Harden demo login UX:** Keep demo credentials clearly externalized (e.g., environment variables or configuration) and optionally mask terminal input using `Console.ReadKey(intercept: true)`.
5. **Align with C# naming conventions:** Rename `ligonIn` → `Login`, `fizzBuzz` → `FizzBuzz`, `generateQuestions` → `GenerateQuestions`, `startTest` → `StartTest`, fix `"Mathematical"`, and convert `User` public fields to `{ get; init; }` properties.
6. **Add a unit test project:** Add an xUnit/NUnit/MSTest project testing `IsPrime` edge cases (`<= 1`, `2`, primes, composites), FizzBuzz output rules, and `Test` answer calculation.

---

## Author

<div align="center">

### **Omar Khalifa**
**Mobile & Full-Stack Developer** · Alexandria, Egypt

[![Website](https://img.shields.io/badge/Website-omarkhalifa.me-396685?style=for-the-badge&labelColor=21384A)](https://omarkhalifa.me)
[![LinkedIn](https://img.shields.io/badge/LinkedIn-linkedin.omarkhalifa.me-79ADAD?style=for-the-badge&labelColor=21384A)](https://linkedin.omarkhalifa.me)
[![Email](https://img.shields.io/badge/Email-omar%40omarkhalifa.me-396685?style=for-the-badge&labelColor=21384A)](mailto:omar@omarkhalifa.me)

<br />

<!-- Footer Banner -->
<img src="https://capsule-render.vercel.app/api?type=waving&color=0:79ADAD,45:396685,100:21384A&height=120&section=footer" width="100%" alt="CS Assignment 03 Footer" />

</div>