---
_layout: landing
---

# Wolfgang.Extensions.IComparable Documentation

Welcome to the Wolfgang.Extensions.IComparable documentation. This site contains the API reference and getting-started guides for the library.

## Quick Links

- [Getting Started](docs/getting-started.md) — install and first usage
- [Introduction](docs/introduction.md) — what the library solves and why
- [API Reference](api/Wolfgang.Extensions.IComparable.html) — complete API
- [GitHub Repository](https://github.com/Chris-Wolfgang/IComparable-Extensions) — source code

## About Wolfgang.Extensions.IComparable

Extension methods for `IComparable<T>` that make ordering and range checks read the way you'd say them — `value.IsBetween(low, high)` instead of `value.CompareTo(low) > 0 && value.CompareTo(high) < 0` — plus `Clamp`, `Min`, `Max` and `NearestTo` for any comparable type.

## Installation

```bash
dotnet add package Wolfgang.Extensions.IComparable
```

## Documentation Sections

### 📖 [Getting Started](docs/getting-started.md)
Step-by-step instructions for installing the package and using the range checks, comparisons, `Clamp`, `Min` / `Max` and `NearestTo` in your project.

### 📚 [API Reference](api/Wolfgang.Extensions.IComparable.html)
Complete API documentation automatically generated from source XML comments.

## Additional Resources

- [Contributing Guidelines](https://github.com/Chris-Wolfgang/IComparable-Extensions/blob/main/CONTRIBUTING.md)
- [Code of Conduct](https://github.com/Chris-Wolfgang/IComparable-Extensions/blob/main/CODE_OF_CONDUCT.md)
- [License](https://github.com/Chris-Wolfgang/IComparable-Extensions/blob/main/LICENSE)

---

*Documentation built with [DocFX](https://dotnet.github.io/docfx/)*
