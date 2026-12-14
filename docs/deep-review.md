# Deep Code Review — `omarek386/CS_Assignment_03`

> **Scope & Policy:** This review inspects every source and project file in `CS_Assignment_03` strictly on factual evidence from the repository source code, `.NET SDK 10.0.115` compiler diagnostics, and automated xUnit verification. **No application source code was modified.** All recommended changes are labeled as **Suggestions**.

---

## 1. Executive Summary & Verification Baseline

### Inspected Files

| File | Role | Lines |
| :--- | :--- | ---: |
| `Assignment_03.slnx` | Visual Studio XML solution file | 5 (6 with test project) |
| `FizzBuzzGame/FizzBuzzGame.csproj` | Console project config (`net10.0`, nullable enabled) | 11 |
| `FizzBuzzGame/Program.cs` | Interactive FizzBuzz console app (`Main`, `fizzBuzz`) | 51 |
| `PrimeNumbersDetection/PrimeNumbersDetection.csproj` | Console project config (`net10.0`, nullable enabled) | 11 |
| `PrimeNumbersDetection/Program.cs` | Interactive prime detector (`Main`, `IsPrime`) | 41 |
| `testSystem/testSystem.csproj` | Console project config (`net10.0`, nullable enabled) | 11 |
| `testSystem/Program.cs` | Login-gated math quiz entry point (`Main`) | 71 |
| `testSystem/classes/User.cs` | `User` record class and `ligonIn()` method | 31 |
| `testSystem/classes/Test.cs` | `Test` question generator (`generateQuestions`) and quiz runner (`startTest`) | 70 |

### Compiler Diagnostics (`dotnet build Assignment_03.slnx`)

Verified with `.NET SDK 10.0.115` (`net10.0`, Linux x64): **0 errors, 4 nullable-reference warnings**:

1. `PrimeNumbersDetection/Program.cs` (L10, col 21) — `CS8602`: Dereference of a possibly null reference (`input.ToLower()`).
2. `FizzBuzzGame/Program.cs` (L12, col 21) — `CS8602`: Dereference of a possibly null reference (`input.ToLower()`).
3. `testSystem/Program.cs` (L37, col 65) — `CS8604`: Possible null reference argument for parameter `s` in `short.Parse(string s)`.
4. `testSystem/classes/Test.cs` (L47, col 36) — `CS8600`: Converting null literal or possible null value to non-nullable type (`string userInput = Console.ReadLine();`).

### Automated Test Baseline (`dotnet test Assignment_03.slnx`)

- **Framework:** xUnit (`tests/Assignment_03.Tests/Assignment_03.Tests.csproj`, `net10.0`, `xunit 2.9.3`, `Microsoft.NET.Test.Sdk 17.14.1`).
- **Result against unmodified application code:** **72 total — 70 passed, 2 failed, 0 skipped.**
- The **2 failing tests** intentionally document two clear-spec defects in `testSystem/classes/Test.cs`:
  1. `GenerateQuestions_ExponentiationAnswers_ShouldMatchMathematicalPower` — confirms `**` integer overflow (`testSystem/classes/Test.cs`, L33).
  2. `GenerateQuestions_CalledTwiceOnSameInstance_ShouldReplacePreviousQuestions` — confirms stale list accumulation on repeated calls (`testSystem/classes/Test.cs`, L16–39).

---

## 2. File-by-File Technical Review

### 2.1 Solution & Project Configuration
- **Files:** `Assignment_03.slnx`, `FizzBuzzGame/FizzBuzzGame.csproj`, `PrimeNumbersDetection/PrimeNumbersDetection.csproj`, `testSystem/testSystem.csproj`
- **Facts:**
  - All three application projects target `net10.0` with `<OutputType>Exe</OutputType>`, `<ImplicitUsings>enable</ImplicitUsings>`, and `<Nullable>enable</Nullable>`, with zero external NuGet dependencies.
  - None of the application `.csproj` files declare `<InternalsVisibleTo>` or expose their core algorithms (`IsPrime`, `fizzBuzz`) as `public`, so external test projects must use reflection to test them without modifying application code.

---

### 2.2 `FizzBuzzGame/Program.cs`

#### `Program.Main(string[] args)` (`FizzBuzzGame/Program.cs`, L5–24)
- **Apparent Spec:** Repeatedly prompt the user for an integer or `'exit'` (case-insensitive) to terminate; invoke `fizzBuzz(number)` for valid integers, or print `"Please enter a valid integer."` for invalid input.
- **Correctness & Edge Cases:**
  - **Null dereference crash on EOF (`CS8602`, L10–12):** `Console.ReadLine()` returns `null` when standard input reaches EOF (piped input ending without `"exit"`, Ctrl+D on Linux/macOS, Ctrl+Z on Windows). Calling `input.ToLower()` immediately throws `NullReferenceException` (verified by `FizzBuzzGameTests.Main_EofInput_ThrowsNullReferenceException`).
  - **Culture-sensitive case folding (L12):** `input.ToLower()` uses `CultureInfo.CurrentCulture`. Under Turkish (`tr-TR`) locale, `"EXIT".ToLower()` produces `"exıt"` (dotless `ı`, U+0131), which does not match `"exit"`.
  - **Untrimmed exit command vs trimmed integer parsing (L12, L15):** `" exit "` is not trimmed before comparing to `"exit"`, so it falls through to `int.TryParse` and outputs `"Please enter a valid integer."` (verified by `FizzBuzzGameTests.Main_WhitespaceAroundExit_IsNotTrimmedAndTreatedAsInvalidInteger`). By contrast, `int.TryParse` permits leading/trailing whitespace (`" 15 "` parses as `15`).
  - **Out-of-range integers (L15):** Inputs outside `[-2147483648, 2147483647]` (e.g., `"2147483648"`) fail `int.TryParse` safely and print `"Please enter a valid integer."`.
- **Error Handling:** Numeric parsing is exception-safe (`int.TryParse`), but EOF/null input is unhandled.
- **Code Quality:** `string[] args` (L5) is unused.

#### `Program.fizzBuzz(int number)` (`FizzBuzzGame/Program.cs`, L26–47)
- **Apparent Spec:** Print one line per integer `i` from `1` to `number` inclusive: `"FizzBuzz"` if divisible by both 3 and 5, `"Fizz"` if divisible by 3, `"Buzz"` if divisible by 5, otherwise `i`.
- **Correctness & Edge Cases:**
  - **Standard positive inputs (`1 <= number < int.MaxValue`):** Correct. Testing `i % 3 == 0 && i % 5 == 0` before the individual `% 3` and `% 5` branches ensures multiples of 15 emit `"FizzBuzz"` (verified for `1`, `15`, and `30` in `FizzBuzzGameTests`).
  - **Infinite loop on `number == int.MaxValue` (`2147483647`) (L28):** In `for (int i = 1; i <= number; i++)`, C# defaults to an `unchecked` arithmetic context. When `i` reaches `int.MaxValue`, `i <= number` is `true`, and `i++` wraps to `int.MinValue` (`-2147483648`), which remains `<= int.MaxValue`. The loop therefore never terminates and prints negative numbers and `0` (`"FizzBuzz"`) indefinitely.
  - **Silent no-op on `number <= 0` (`0`, negatives, `int.MinValue`) (L28):** The loop executes zero times and prints nothing, giving the user no feedback that a positive integer (`>= 1`) was expected. Because no comment specifies whether non-positive input should print an error or be ignored, `FizzBuzzGameTests.FizzBuzz_NonPositiveNumber_ProducesNoOutput` tests the current no-op behavior and notes this ambiguity.
- **Complexity:**
  - Time: $O(n)$ for $1 \le n < 2^{31}-1$ (dominated by $n$ console writes); $O(1)$ for $n \le 0$; non-terminating ($\infty$) for $n = 2^{31}-1$.
  - Space: $O(1)$ auxiliary memory.
- **Code Quality:**
  - Method name `fizzBuzz` is camelCase instead of PascalCase (`FizzBuzz`).
  - Pure FizzBuzz token mapping is coupled directly to `Console.WriteLine` inside a `private static` method on `internal class Program`, hindering reuse and direct unit testing.
  - Minor formatting: trailing space after `}` on L48 and trailing blank lines (L50–51).

---

### 2.3 `PrimeNumbersDetection/Program.cs`

#### `Program.Main(string[] args)` (`PrimeNumbersDetection/Program.cs`, L5–28)
- **Apparent Spec:** Interactive console loop prompting for an integer or `'exit'` (case-insensitive) to quit; prints `"{number} is a prime number."` or `"{number} is not a prime number."`, or `"Please enter a valid integer."` on parse failure.
- **Correctness & Edge Cases:**
  - **Null dereference crash on EOF (`CS8602`, L9–10):** Identical defect to `FizzBuzzGame`: `input.ToLower()` throws `NullReferenceException` when `Console.ReadLine()` returns `null` (verified by `PrimeNumbersDetectionConsoleTests.Main_EofInput_ThrowsNullReferenceException`).
  - **Culture-sensitive `ToLower()` & untrimmed `"exit"` (L10):** Same Turkish-I and `" exit "` issues as `FizzBuzzGame` (verified by `PrimeNumbersDetectionConsoleTests.Main_WhitespaceAroundExit_IsNotTrimmedAndTreatedAsInvalidInteger`).
- **Error Handling:** `int.TryParse` safely handles non-integer and out-of-range inputs; EOF is unhandled.
- **Code Quality:** Unused `string[] args` (L5); L7 uses 11-space indentation and K&R opening brace (`while (true) {`) while the rest of the file uses Allman brace style.

#### `Program.IsPrime(int number)` (`PrimeNumbersDetection/Program.cs`, L30–38)
- **Apparent Spec:** Return `true` if `number` is a prime integer, otherwise `false`.
- **Correctness & Edge Cases:**
  - **Correct across the entire 32-bit `int` domain:**
    - `number <= 1` (`int.MinValue`, negatives, `0`, `1`): returns `false` immediately (L32).
    - `2` and `3`: `Math.Sqrt(2) ≈ 1.414` and `Math.Sqrt(3) ≈ 1.732`, so loop `i = 2` does not execute; returns `true`.
    - `4`: `Math.Sqrt(4) == 2.0`, `4 % 2 == 0`, returns `false`.
    - **Upper-bound `double` precision check:** IEEE 754 `double` has 53 bits of significand precision, so every 32-bit `int` ($\le 2^{31}-1$) is represented exactly, and `Math.Sqrt(k * k)` is exact for every perfect square fitting in `int` (up to $46340^2 = 2,147,395,600$ and the largest prime square $46337^2 = 2,147,117,569$).
    - `int.MaxValue` ($2^{31}-1 = 2,147,483,647$, Mersenne prime $M_{31}$): loop terminates at `i = 46341` (no `int` overflow) and returns `true`.
    - Verified across 34 test cases in `PrimeNumbersDetectionPureTests` (including `int.MinValue`, `-1`, `0`, `1`, `2`, `3`, `4`, Carmichael number `561`, `46337^2`, `46340^2`, `1000000007`, `int.MaxValue - 1`, and `int.MaxValue`).
- **Complexity:**
  - Time: $O(\sqrt{n})$ worst case (for prime $n$; 46,339 iterations for `int.MaxValue`); $O(1)$ for $n \le 1$ or even $n > 2$.
  - Space: $O(1)$.
  - **Constant-factor inefficiencies (non-bug):** `Math.Sqrt(number)` is recomputed on every loop iteration (L33), and all even candidate divisors (`4, 6, 8, ...`) are tested redundantly after `i = 2`.
- **Code Quality:** Clean, pure, PascalCase function, though marked `private static` on `internal class Program` (requiring reflection to unit test without modifying source).

---

### 2.4 `testSystem/classes/User.cs`

#### `User` record class (`testSystem/classes/User.cs`, L7–27)
- **Apparent Spec:** Hold required credentials (`userName`, `password`) and provide console login verification via `ligonIn()`.
- **Correctness & Edge Cases:**
  - **Mutable public fields on a `record class` (L9–10):** `userName` and `password` are declared as mutable `public required string` fields rather than `{ get; init; }` properties. Mutating a field after creation changes `GetHashCode()`, breaking hash-based collections (`Dictionary`, `HashSet`) and violating standard C# record immutability conventions.
  - **Plaintext password leaked by synthesized `ToString()` (L7, L10):** Because `User` is a `record class` with a public `password` field, calling `user.ToString()` automatically emits `User { userName = ..., password = ... }` (verified by `UserRecordTests.User_ToString_IncludesPlaintextPasswordByDefault`), risking accidental credential disclosure in logs or diagnostics.
  - **Null-safe equality unless stored credentials are null (L20):** During `ligonIn()`, `Console.ReadLine()` returning `null` (EOF) safely causes `this.userName == userName && this.password == password` to return `false` when `this.userName` / `this.password` are non-null (verified by `UserLoginTests`). However, if initialized with `null!` values, EOF would match `null == null`.

#### `User.ligonIn()` (`testSystem/classes/User.cs`, L13–26)
- **Apparent Spec:** Prompt for username and password via console; if both match the stored values, print `"Login successful! Starting the test..."` and return `true`; otherwise return `false`.
- **Correctness & Edge Cases:**
  - Exact case-sensitive ordinal string comparison (`==`): `"Admin"` != `"admin"`, `" admin "` != `"admin"` (verified in `UserLoginTests`).
  - **Plaintext password echo (L18):** Uses `Console.ReadLine()`, which echoes typed password characters visibly to the terminal.
  - **Tight console coupling (L15–22):** Mixes terminal I/O directly into the domain model method instead of taking `(string? userName, string? password)` parameters.
- **Complexity:** Time $O(|u| + |p|)$ for string comparison (plus blocking console I/O); Space $O(|u| + |p|)$.
- **Code Quality:**
  - Typo and camelCase method name: `ligonIn()` (intended `Login` / `LogIn`).
  - Non-PascalCase namespace (`testSystem.classes`) and field names (`userName`, `password`).
  - Local variables `var userName` (L16) and `var password` (L18) shadow the instance fields, requiring `this.` qualification on L20.
  - Redundant/unused `using` directives (L1–3: `System`, `System.Collections.Generic`, `System.Text`, while `<ImplicitUsings>enable</ImplicitUsings>` is active).
  - Indentation inconsistencies: L10 has 7 spaces instead of 8; L26 closing `}` has 12 spaces instead of 8.

---

### 2.5 `testSystem/classes/Test.cs`

#### `Test` Fields (`testSystem/classes/Test.cs`, L9–12)
- `short numberOfQuestions;`, `List<String> questions`, `List<int> answers`, `List<string> operations = new List<string>() { "+", "-", "*", "/", "**", "%" };`
- All fields are `private` with no read-only properties or accessors, so callers cannot inspect generated questions, expected answers, or scores programmatically.
- `operations` is re-allocated on every `Test` instantiation rather than shared as `private static readonly`.
- Inconsistent alias usage: `List<String>` (L10) vs `List<string>` (L12).

#### `Test.generateQuestions(short numberOfQuestions)` (`testSystem/classes/Test.cs`, L16–39)
- **Apparent Spec:** Generate `numberOfQuestions` random arithmetic questions (`"{num1} {operation} {num2} = ?"`) with `num1, num2` in `[1, 100]` and operator in `{"+", "-", "*", "/", "**", "%"}`, and store the corresponding integer answers.
- **Correctness & Edge Cases:**
  - **[CRITICAL BUG] 32-bit `int` overflow in `**` exponentiation (L22–23, L33):**
    - `num1` and `num2` are both drawn uniformly from `1..100`, and L33 computes `(int)Math.Pow(num1, num2)`.
    - Out of $100 \times 100 = 10,000$ equally likely `(num1, num2)` pairs, **9,310 pairs (93.10%)** exceed `int.MaxValue` ($2,147,483,647$); only **690 pairs (6.90%)** fit within `int`. (Maximum value is $100^{100} = 10^{200}$, which remains finite in IEEE 754 `double`.)
    - Casting an overflowing `double` to `int` in an `unchecked` context yields an unspecified value per the C# language specification; on `.NET 10` x64 it saturates to `int.MaxValue` (`2147483647`), e.g. `91 ** 18 = ?` stores `2147483647` instead of `183123913839120657539940631629904921` (verified by failing test `TestQuestionGenerationTests.GenerateQuestions_ExponentiationAnswers_ShouldMatchMathematicalPower`).
  - **[HIGH BUG] State corruption when called more than once on the same `Test` instance (L18, L26, L37):**
    - `this.numberOfQuestions = numberOfQuestions;` overwrites the count without clearing `questions` or `answers`, then appends new entries.
    - Calling `generateQuestions(3)` followed by `generateQuestions(2)` leaves `questions.Count == 5` and `answers.Count == 5` while `this.numberOfQuestions == 2`, causing `startTest()` to iterate `i = 0..1` and ask the **old** questions instead of the newly generated ones (verified by failing test `TestQuestionGenerationTests.GenerateQuestions_CalledTwiceOnSameInstance_ShouldReplacePreviousQuestions`, Expected `2`, Actual `5`).
    - Note: `testSystem/Program.cs` L35 currently avoids this in the CLI only because it allocates `new Test()` inside the `while (true)` loop, but `Test` is a `public` class whose public API breaks its own invariant on reuse.
  - **[MEDIUM BUG] Non-positive `numberOfQuestions` accepted silently (L18, L20):**
    - Passing `0` or a negative `short` (e.g., `-5`) stores the non-positive value, executes 0 loop iterations, and causes `startTest()` to print `"Test completed! Your score is 0 out of -5"` (verified in `TestQuestionGenerationTests` and `TestExecutionAndProgramTests`).
  - **Truncating integer division & UX ambiguity (L32):**
    - `"/" => num2 != 0 ? num1 / num2 : 0` uses truncating integer division. For `4,950 / 10,000` (**49.50%**) of pairs, `num1 < num2`, yielding answer `0`. While `testSystem/Program.cs` L20 states `"Warning: The answers are Integers only."`, it does not clarify truncation vs rounding, nor does it explain `**` (not a C# operator) or `%`.
    - `num2 != 0` on L32 is a dead branch because `num2 = rand.Next(1, 101)` is always in `[1, 100]`.
    - The default switch arm `_ => 0` (L35) is unreachable unless `operations` is modified, and silently returns `0` instead of throwing.
  - **Other operators (`+`, `-`, `*`, `/`, `%`):**
    - Maximum magnitudes: `+` $\le 200$, `-` $\in [-99, 99]$, `*` $\le 10,000$, `/` $\in [0, 100]$, `%` $\in [0, 99]$. None can overflow `int` (verified across 300 generated questions in `TestQuestionGenerationTests.GenerateQuestions_NonExponentiationOperators_ComputeExactIntegerAnswers`).
  - **Randomness & testability (L19):**
    - `Random rand = new Random();` is instantiated per call. On `.NET 10` (since .NET 6), `new Random()` is cryptographically seeded per instance (avoiding the legacy .NET Framework clock-seed collision), though `Random.Shared` avoids unnecessary allocations, and constructor/parameter injection of `Random` is needed for deterministic tests.
- **Complexity:** Time $O(n)$ for $n > 0$ ($O(1)$ for $n \le 0$); Space $O(n)$ (accumulates across repeated calls due to missing `.Clear()`).

#### `Test.startTest()` (`testSystem/classes/Test.cs`, L41–67)
- **Apparent Spec:** Display each generated question, parse an integer answer from console input, print per-question feedback (`"Correct!"`, `"Wrong! The correct answer is ..."`, or `"Invalid input! The correct answer is ..."`), track score, and print `"Test completed! Your score is {score} out of {numberOfQuestions}"`.
- **Correctness & Edge Cases:**
  - **Nullable warning `CS8600` (L47):** `string userInput = Console.ReadLine();` assigns `string?` to `string`. Because `int.TryParse(null, out _)` returns `false` without throwing, EOF mid-quiz does not crash, but it iterates through all remaining questions printing `"Invalid input! The correct answer is ..."` and finishes with a partial score (verified by `TestExecutionAndProgramTests.StartTest_EofDuringQuiz_TreatsRemainingAsInvalidWithoutThrowing`).
  - **Calling before `generateQuestions()`:** `numberOfQuestions` defaults to `0`, so the loop is skipped and `"Test completed! Your score is 0 out of 0"` is printed.
  - **Scoring logic:** Accurate for all valid, wrong, and non-integer inputs (verified in `TestExecutionAndProgramTests`).
- **Complexity:** Time $O(n)$ (I/O-bound); Space $O(1)$ auxiliary memory.
- **Code Quality:** CamelCase method names (`generateQuestions`, `startTest`); redundant `using` directives (L1–3); returns `void` instead of returning the computed score or a result object.

---

### 2.6 `testSystem/Program.cs`

#### `Program.Main()` (`testSystem/Program.cs`, L7–68)
- **Apparent Spec:** Initialize user credentials and 3 login retries, print welcome banner, authenticate via `user.ligonIn()`, lock out after 3 failed attempts, and on success repeatedly prompt for question count, generate questions, and run tests.
- **Correctness & Edge Cases:**
  - **[HIGH BUG] Unhandled crash on invalid, out-of-range, or EOF question count (L37, L42–46):**
    - `var numberOfQuestions = short.Parse(Console.ReadLine());` triggers `CS8604` and throws `ArgumentNullException` (on EOF), `FormatException` (on non-integer text like `"abc"` or `""`), or `OverflowException` (outside `[-32768, 32767]`).
    - The `catch (Exception)` block prints `"An error occurred while generating the test."` (misleading when the failure is input parsing or EOF) and immediately executes `throw;` (L45), terminating the process with an unhandled exception (verified by `ProgramMain_InvalidQuestionCountAfterLogin_RethrowsFormatException` and `ProgramMain_EofForQuestionCountAfterLogin_RethrowsArgumentNullException`).
  - **[HIGH BUG] Infinite post-login loop with no exit path (L31–47):**
    - After successful login, `while (true)` has no exit command (L40 `continue;` is also redundant). The only ways to exit are Ctrl+C, killing the process, or triggering an unhandled exception at L37.
    - Furthermore, even if a `break;` were added inside `while (true)`, control would return to the outer `while (numberOfTries > 0)` loop (L24) and re-prompt for login rather than exiting.
  - **[MEDIUM] Hardcoded plaintext credentials (L11):** `new User() { userName = "admin", password = "admin" }` is embedded directly in source. Acceptable only as classroom/demo placeholder credentials; unsafe if promoted beyond local demos.
  - **[MEDIUM] No `numberOfQuestions > 0` check (L37–38):** Entering `0` or a negative `short` proceeds into `generateQuestions` and `startTest` silently.
  - **Login lockout flow (L24–66):** Correctly decrements `numberOfTries` from `3` → `2` → `1` → `0`, prints remaining tries, prints `"No more tries left. Exiting the system."`, and exits cleanly (verified by `ProgramMain_ThreeFailedLogins_ExitsGracefullyAfterLockout`). Minor grammar issue: `"You have 1 tries left."` when `numberOfTries == 1`.
- **Complexity:** Login retry loop is $O(1)$ (at most 3 attempts); post-login loop is unbounded until external termination or unhandled exception, $O(n)$ per quiz of $n$ questions.
- **Code Quality:**
  - Typos: `#region system configrations` (L10), `"Welcome to Omar Random Mathmatical Test System"` (L17), `#region login succesfuly` (L28).
  - Redundant `continue;` on L40; mixed K&R brace on L24 vs Allman style elsewhere; excessive `#region` blocks and extra blank lines inside a single 60-line method.

---

## 3. Complexity & Behavior Summary

| Project / File | Symbol | Time Complexity | Space Complexity | Core Logic Status |
| :--- | :--- | :--- | :--- | :--- |
| `FizzBuzzGame/Program.cs` | `Program.Main` | $O(\text{queries} \cdot n)$ | $O(1)$ | Crashes on EOF (`CS8602`); untrimmed/culture-sensitive `"exit"` |
| `FizzBuzzGame/Program.cs` | `Program.fizzBuzz` | $O(n)$ ($1 \le n < 2^{31}-1$); $\infty$ at `int.MaxValue` | $O(1)$ | Correct for $1 \le n < \text{int.MaxValue}$; infinite loop at `int.MaxValue`; silent no-op for $n \le 0$ |
| `PrimeNumbersDetection/Program.cs` | `Program.Main` | $O(\text{queries} \cdot \sqrt{n})$ | $O(1)$ | Crashes on EOF (`CS8602`); untrimmed/culture-sensitive `"exit"` |
| `PrimeNumbersDetection/Program.cs` | `Program.IsPrime` | $O(\sqrt{n})$ | $O(1)$ | Correct across full 32-bit `int` range; minor constant-factor redundancy |
| `testSystem/classes/User.cs` | `User.ligonIn` | $O(\|u\| + \|p\|)$ | $O(\|u\| + \|p\|)$ | Exact match works & EOF-safe; plaintext echo; `record.ToString()` exposes password |
| `testSystem/classes/Test.cs` | `Test.generateQuestions` | $O(n)$ | $O(n)$ | **`**` overflows `int` 93.10% of the time**; **stale list bug on repeat calls**; accepts $n \le 0$ |
| `testSystem/classes/Test.cs` | `Test.startTest` | $O(n)$ | $O(1)$ aux | Scoring correct; `CS8600` on `ReadLine()`; prints negative denominator if $n < 0$ |
| `testSystem/Program.cs` | `Program.Main` | $O(1)$ login; unbounded quiz loop | $O(n)$ per quiz | Lockout works; crashes on invalid/EOF question count (`throw;`); no post-login exit |

---

## 4. Unit Test Suite & Verification Notes

An xUnit test project was added at `tests/Assignment_03.Tests/` and registered in `Assignment_03.slnx` without modifying any application source file:

- `tests/Assignment_03.Tests/PrimeNumbersDetectionTests.cs` — 34 pure `IsPrime` test cases (non-positives, small/large primes, composites, prime squares up to $46337^2$, Carmichael number `561`, `int.MaxValue`) + 3 console `Main` tests.
- `tests/Assignment_03.Tests/FizzBuzzGameTests.cs` — `fizzBuzz` output verification (`1`, `15`, `30`, non-positives `0`, `-1`, `-15`, `int.MinValue`) + 3 console `Main` tests. (`int.MaxValue` is deliberately excluded to prevent hanging the test runner.)
- `tests/Assignment_03.Tests/UserTests.cs` — `User` record equality, `ToString()` behavior, and 7 `ligonIn()` credential/case/whitespace/EOF scenarios.
- `tests/Assignment_03.Tests/TestSystemTests.cs` — `Test.generateQuestions` format/range/operator verification, `Test.startTest` scoring scenarios, `testSystem.Program.Main` lockout & parse-exception flows, plus 2 failing expected-behavior tests documenting the clear-spec bugs in `Test.cs`.

Run the full suite from the repository root:

```bash
dotnet test Assignment_03.slnx
```

---

## 5. Prioritized Fixes *(Suggestions Only)*

> All items below are **non-breaking design/fix suggestions** for future PRs; none have been applied to application code in this review.

### P0 — Critical (Broken Core Functionality / Infinite Loop)
1. **Fix `**` exponentiation overflow in `testSystem/classes/Test.cs` (L22–23, L33):**
   - When `operation == "**"`, restrict base and exponent ranges so `Math.Pow(num1, num2)` cannot overflow `int` (for example, base `1..10`, exponent `0..4`, or use `checked` arithmetic / `long` with bounded exponents).
   - Also clarify operator meanings (`**`, `%`, integer truncation for `/`) in the welcome banner or per-question instructions.
2. **Prevent `int.MaxValue` infinite loop in `FizzBuzzGame/Program.cs` (L28):**
   - Avoid unchecked `int` overflow in `for (int i = 1; i <= number; i++)` by iterating with `long i = 1; i <= number; i++` or checking `if (i == number) break;` inside the loop.

### P1 — High (Runtime Crashes, State Corruption, Unreachable Exit)
3. **Fix EOF `NullReferenceException` (`CS8602`) & culture-sensitive exit checks in `FizzBuzzGame/Program.cs` (L10–13) and `PrimeNumbersDetection/Program.cs` (L9–11):**
   - Check `if (input is null || string.Equals(input.Trim(), "exit", StringComparison.OrdinalIgnoreCase)) break;`.
4. **Clear `questions` and `answers` before regenerating in `testSystem/classes/Test.cs` (L16–39):**
   - Call `questions.Clear(); answers.Clear();` at the start of `generateQuestions`, and validate `if (numberOfQuestions <= 0) throw new ArgumentOutOfRangeException(nameof(numberOfQuestions));` (or return a validation failure).
5. **Fix input parsing crash (`CS8604`) and add post-login exit in `testSystem/Program.cs` (L24–48):**
   - Replace `short.Parse(Console.ReadLine())` + `catch { throw; }` with a null check (exit on EOF), `'exit'` command handling that breaks/returns out of `Main()`, and `short.TryParse(input, out var count) && count > 0` re-prompting on invalid input.

### P2 — Medium (Security Hygiene, Error Handling, Testability)
6. **Fix `CS8600` & EOF handling in `testSystem/classes/Test.cs` (L47):**
   - Change `string userInput = Console.ReadLine();` to `string? userInput = Console.ReadLine();` and break cleanly if `userInput is null`.
7. **Harden `User` model & login UX (`testSystem/classes/User.cs`, L7–26; `testSystem/Program.cs`, L11):**
   - Convert `userName` and `password` fields to `{ get; init; }` properties (`UserName`, `Password`), override `PrintMembers` / `ToString()` so `Password` is never emitted in plaintext, separate credential verification (`bool VerifyCredentials(string? userName, string? password)`) from console I/O, mask terminal password input (`Console.ReadKey(intercept: true)`), and externalize demo credentials (e.g., environment variables or clearly labeled dev config).
8. **Clarify non-positive input in `FizzBuzzGame/Program.cs` (L15–18, L28) and division semantics in `testSystem/classes/Test.cs` (L32):**
   - Print a clear message when `number <= 0` in `FizzBuzzGame`.
   - For `/` in `Test.cs`, either generate divisible pairs (`num1 = num2 * quotient`) so answers are exact integers, or explicitly inform users that division truncates toward zero.
9. **Decouple pure logic from `Console` I/O and inject `Random`:**
   - Extract pure methods (e.g., `public static string FormatFizzBuzz(int value)` and `public static bool IsPrime(int number)`), expose read-only views on `Test`, and accept an optional `Random` parameter (defaulting to `Random.Shared`) so tests don't require reflection or console stream redirection.

### P3 — Low (Performance Micro-Optimizations & Code Quality)
10. **Optimize `IsPrime` loop in `PrimeNumbersDetection/Program.cs` (L33):**
    - Handle `number == 2` and `number % 2 == 0` upfront, hoist `int limit = (int)Math.Sqrt(number);`, and iterate `for (int i = 3; i <= limit; i += 2)` to halve worst-case iterations and eliminate repeated `Math.Sqrt` calls.
11. **Clean up naming, typos, dead code, and formatting:**
    - Rename `fizzBuzz` → `FizzBuzz`, `ligonIn` → `LogIn`, `generateQuestions` → `GenerateQuestions`, `startTest` → `StartTest`, `testSystem.classes` → `TestSystem.Classes`.
    - Fix typos: `"Mathmatical"` → `"Mathematical"`, `#region system configrations` → `configurations`, `#region login succesfuly` → `successfully`, `"1 tries left"` → singular/plural formatting.
    - Make `Test.operations` `private static readonly string[]`, use consistent `string` alias (`List<string>`), remove redundant `using` directives, unused `string[] args`, redundant `continue;`, dead `num2 != 0` check (if `num2 >= 1` invariant holds), and normalize indentation/brace style.
