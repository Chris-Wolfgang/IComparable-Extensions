# Contributing to Wolfgang.Extensions.IComparable

Thank you for your interest in contributing to **Wolfgang.Extensions.IComparable**! We welcome contributions to help improve this project.

## How Can You Contribute?

You can contribute in several ways:
- Reporting bugs
- Suggesting enhancements
- Submitting pull requests for new features or bug fixes
- Improving documentation
- Writing or improving tests

**Please note:** Before coding anything please check with me first by entering an issue and getting approval for it. PRs are more likely to get merged if I have agreed to the changes.

---

## Getting Started

1. **Fork the repository** and clone it locally.
2. **Enable the pre-commit secret scan** (once per clone). The repository ships a
   [gitleaks](https://github.com/gitleaks/gitleaks) hook in `.githooks/pre-commit` that blocks
   commits containing credentials; CI runs the same scan, so enabling it locally only saves you a
   failed PR check:
   ```sh
   git config core.hooksPath .githooks
   ```
   Install the `gitleaks` CLI (`winget install gitleaks` / `brew install gitleaks`). Without it the
   hook prints a warning and lets the commit through. `git commit --no-verify` skips it for one commit.
3. **Create a new branch** for your feature or bug fix:
   ```sh
   git checkout -b your-feature-name
   ```
4. **Make your changes** and commit them with clear messages:
   ```sh
   git commit -m "Describe your changes"
   ```
5. **Push your branch** to your fork:
   ```sh
   git push origin your-feature-name
   ```
6. **Open a pull request** describing your changes.

7. **PR Checks:**  
   Once you create a pull request (PR), several Continuous Integration (CI) steps will run automatically. These may include:
   - Building the project
   - Running automated tests
   - Checking code style and linting
   - Running static analysis with multiple static analyzers (see list below)

   **It is important to make sure that all CI steps pass before your PR can be merged.**
   - If any CI step fails, please review the error messages and update your PR as needed.
   - Maintainers will review your PR once all checks have passed.

---

## Code Quality Standards

This project maintains **extremely high code quality standards** through multiple layers of static analysis and automated enforcement.

### The 8 Analyzers

All code is analyzed by these tools during build:

1. **Microsoft.CodeAnalysis.NetAnalyzers** (Built-in .NET SDK)
   - Correctness, performance, and security rules
   - Latest analysis level enabled

2. **Roslynator.Analyzers**
   - 500+ refactoring and code quality rules
   - Advanced C# pattern detection

3. **AsyncFixer**
   - Detects common async/await anti-patterns (AsyncFixer01–05)
   - Flags missing or incorrect cancellation-token propagation
   - Prevents fire-and-forget async calls (`async void` outside event handlers)
   - NOTE: `ConfigureAwait()` enforcement is handled by Meziantou's
     MA0004 / SonarAnalyzer S3216 / CA2007, not by AsyncFixer.

4. **Microsoft.VisualStudio.Threading.Analyzers**
   - Thread safety enforcement
   - Async method naming conventions
   - Deadlock prevention

5. **Microsoft.CodeAnalysis.BannedApiAnalyzers**
   - Blocks usage of APIs listed in `BannedSymbols.txt`
   - See [Banned APIs](#banned-apis) below

6. **Meziantou.Analyzer**
   - Comprehensive code quality checks
   - Performance optimizations
   - Best practice enforcement

7. **SonarAnalyzer.CSharp**
   - Industry-standard code analysis
   - Security vulnerability detection
   - Code smell identification

8. **Microsoft.CodeAnalysis.PublicApiAnalyzers**
   - Tracks the public API surface via `PublicAPI.Shipped.txt` /
     `PublicAPI.Unshipped.txt` alongside each src csproj
   - Adding a public member without a matching `Unshipped.txt` entry
     fails the build with RS0016; removing one without removing the
     `Shipped.txt` entry fails RS0017
   - Activates per-project via `Directory.Build.props`' `Exists(...)`
     condition — only fires for src projects that have committed
     baseline files

### Banned APIs

`BannedSymbols.txt` lists APIs that must not be used, and the reason or the replacement for each. Using
one under `src/` is a build error (`RS0030`); tests, benchmarks and examples may use them. The list covers:

- **Blocking on tasks and threads:** `Task.Wait`, `Task.Result`, `Task.WaitAll`, `Thread.Sleep`
- **Synchronous I/O:** `File.ReadAllText`, `Stream.Read`, `Console.ReadLine`
- **Obsolete or insecure APIs:** `WebClient`, `BinaryFormatter`
- **`DateTime.Now`:** use `DateTimeOffset.UtcNow`

The list is shared with other repositories, and most of it does not come up here. This library is
synchronous: its methods compare values in memory and do no I/O, so it has no `async` members and a new
comparison method should not be one.

---

## Build and Test Instructions

### Prerequisites
- .NET 11.0 SDK or later (pinned by `global.json`). That is a build-tool requirement only: your own project can target any framework the package ships for (`net462`, `netstandard2.0`, `net8.0`, `net10.0`, `net11.0`)
- PowerShell Core (optional, for formatting scripts)

### Build the Project

```bash
# Restore NuGet packages
dotnet restore

# Build in Release configuration (enforces all analyzers)
dotnet build --configuration Release
```

**Note:** Release builds treat all analyzer warnings as errors (`<TreatWarningsAsErrors>true</TreatWarningsAsErrors>`). Debug builds allow warnings to facilitate development.

### Run Tests

```bash
# Run all unit tests
dotnet test --configuration Release

# Run with coverage (if configured)
dotnet test --collect:"XPlat Code Coverage"
```

### Code Formatting

This project uses `.editorconfig` for consistent code style:

```bash
# Format all code
dotnet format

# Check formatting without changes (CI mode)
dotnet format --verify-no-changes

# PowerShell formatting script
pwsh ./scripts/format.ps1
```

See [docs/README-FORMATTING.md](docs/README-FORMATTING.md) for detailed formatting rules.

---

## .editorconfig Rules

Key style rules enforced:

- **Indentation:** 4 spaces (C#), 2 spaces (XML/JSON)
- **Line endings:** LF (Unix-style)
- **Charset:** UTF-8
- **Trim trailing whitespace:** Yes
- **Final newline:** Yes
- **Braces:** New line style (Allman)
- **Naming:** PascalCase for public members, camelCase for parameters/locals
- **File-scoped namespaces:** Required in C# 10+
- **`var` preferences:** Use for built-in types and when type is obvious
- **Null checks:** Prefer pattern matching (`is null`, `is not null`)

View the complete configuration in [.editorconfig](.editorconfig).

---

## Guidelines

- Follow the coding style used in the project.
- Write clear, concise commit messages.
- Add relevant tests for new features or bug fixes.
- Document any public APIs with XML documentation comments.
- Ensure all analyzer warnings are addressed (they're treated as errors in Release builds).
- Keep the public methods synchronous, and do not use the [banned APIs](#banned-apis).

---

## Pull Requests

- Ensure your pull request passes all tests and analyzer checks.
- Respond to review feedback in a timely manner.
- Reference related issues in your pull request description.
- Keep changes focused and atomic - one feature/fix per PR.
- Update documentation if you change public APIs.
- Add a [changelog fragment](#changelog-fragment) if you change anything under `src/`.
- Put [protected configuration files](#protected-configuration-files) in a pull request of their own.

### Changelog fragment

Do not edit `CHANGELOG.md`. A pull request that changes `src/` adds one file under `changelog/unreleased/`
with a `type:` line and a sentence for the user of the package. The `Changelog Fragment Check` fails without
it, unless a maintainer adds the `no-changelog` label for a change with no user-visible effect. See
[changelog/unreleased/README.md](changelog/unreleased/README.md) for the format and the types.

### Protected configuration files

Some files decide what CI checks: the workflows, the analyzer and code-style settings, the shared build
properties and banned-API list, the coverage, license and secret-scan settings, the pinned tool versions,
and the scripts that the CI gates run. The `Protected Files Guard` fails a pull request that changes any of
them together with anything else, so split those changes into their own pull request, which a maintainer
reviews on its own. If your code needs the configuration change, that pull request goes first. See
[docs/WORKFLOW_SECURITY.md](docs/WORKFLOW_SECURITY.md) for the exact list and the reasons.

---

## Code of Conduct

Please be respectful and considerate in all interactions. See [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md) for our community guidelines.

---

Thank you for contributing! 🎉
