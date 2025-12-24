# Formulatrix Repository Manager

A thread-safe, extensible in-memory repository manager implemented as a .NET class library.  
Designed to demonstrate object-oriented principles, lifecycle management, extensibility, and testability.

---

## Features

- Thread-safe initialization and operations  
- Strong lifecycle enforcement (cannot operate before initialization)  
- In-memory storage with clean abstraction  
- Extensible content type system (JSON, XML, future types)  
- No external dependencies  
- Unit tested  

---

## Architecture Overview

### Project Structure

```text
FormulatrixRepositoryManager/
  IItemType.cs
  InMemoryRepository.cs
  IRepository.cs
  Item.cs
  JsonItemType.cs
  RepositoryManager.cs
  XmlItemType.cs

FormulatrixRepository.Tests/
  RepositoryManagerTests.cs
```

### External Libraries
The core implementation uses only the standard .NET Base Class Library.  
No external libraries were used in the main solution.  
(Optional: xUnit was used only for unit testing, if retained.)

---

## Getting Started

### Build the solution

```bash
dotnet build
```

### Run all tests

```bash
dotnet test
```

---

## Example Usage

```csharp
var repo = new RepositoryManager();
repo.Initialize();

repo.Register("config", "{}", 1); // 1 = JSON
var content = repo.Retrieve("config");
var type = repo.GetType("config");
repo.Deregister("config");
```

---

## Design Highlights

### Lifecycle Enforcement

```text
NotInitialized → Initializing → Initialized
```

Operations are impossible before initialization and initialization can only occur once — even across threads.

---

### Extensible Content Types

```csharp
public interface IItemType
{
    int TypeId { get; }
    void Validate(string content);
}
```

New types can be added without modifying repository logic.

---

### Thread Safety

- Atomic initialization  
- Safe publication  
- Serialized access to internal state  
- No partial initialization is observable  

---

## Notes

- JSON/XML validation is intentionally stubbed as permitted by the assignment specification.
- The system is designed for future storage backends (database, file system, etc.).
- Public API is designed based on the specs.

### External Reference

- https://learn.microsoft.com/en-us/dotnet/standard/threading/managed-threading-best-practices.
- https://learn.microsoft.com/en-us/dotnet/standard/threading/overview-of-synchronization-primitives
- https://learn.microsoft.com/en-us/dotnet/api/system.threading.volatile?view=net-10.0

---