# Dynamic Mapping System (.NET)

## Overview
This project implements a dynamic, extensible mapping system in .NET for converting
internal DIRS21 data models to partner-specific models and vice versa.

The solution is designed to be scalable, maintainable, and easily extendable,
allowing new partners and mappings to be added without modifying existing code.

---

1. Bi-directional model mapping (DIRS21 ⇄ Partner)
2. Strategy-based mapping architecture
3. Centralized MapHandler as a single mapping entry point
4. Dependency Injection using Microsoft.Extensions.DependencyInjection
5. Easy to extend with new partners and models
6. Robust error handling for unsupported mappings

## Architecture

The system is based on the **Strategy Pattern**.

### Core Components

- **IMappingStrategy**
  - Contract for all mapping implementations
  - Each strategy defines its supported source and target types

This ensures:

1. Loose coupling
2. Clear responsibilities
3. Easy extensibility

- **MapHandler**
  - Central mapping engine

  - Dynamically selects and executes the correct mapping strategy at runtime
  Validate input data

  - Execute the mapping

   - Throw meaningful errors when mappings are missing

- **Concrete Mapping Strategies**
  - Encapsulate mapping logic between specific model pairs
  - Example:
    - DIRS21 Reservation → Google Reservation
    - Google Reservation → DIRS21 Reservation

---

###  Dependency Injection

//services.AddSingleton<IMappingStrategy, ModelToGoogleReservationMapper>();
//services.AddSingleton<IMappingStrategy, GoogleToModelReservationMapper>();
//services.AddSingleton<MapHandler>();

This allows:
- Automatic discovery of mappings
- No manual wiring inside MapHandler
- Easy testing and extension

## Supported Mappings

- `Domain.Reservation` → `Google.Reservation`
- `Google.Reservation` → `Domain.Reservation`

---

## How Mapping Works

```csharp
_mapHandler.Map(object data, string sourceType, string targetType);

### Error Handling

The system throws clear runtime exceptions for:
- Null input data
- Unsupported source/target mappings
- Missing strategy registrations

```
### Extending the System

To add support for a new data model:

1. Create a new model class in the appropriate namespace
2. Implement a new mapping strategy.
3. Implement IMappingStrategy.
4. Define SourceType and TargetType.
5. Implement the Map() method.
6. Register the Strategy


### Conclusion

The Dynamic Mapping System provides a robust, flexible, and easily extendable framework for mapping data between internal DIRS21 models and partner-specific models. Its design adheres to SOLID principles, enabling clean separation of concerns, maintainability, and scalability.

### Additional Task

created Unit tests by using xunit Framework.



