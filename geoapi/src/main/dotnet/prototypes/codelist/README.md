# Prototype: code lists and enumerations in the .NET binding

Exploratory code for the GeoAPI .NET binding, not part of the API.
It compares two ways to model ISO enumerations and code lists, as input to the GeoAPI SWG
(open questions on `IControlledVocabulary` for enumerations, and on the `CodeList<T>` registry).

## What it shows

| File | Content |
|---|---|
| `src/Util/CodeList.cs` | Reflection-free `CodeList<T>`: each value receives its name and UML identifier in its constructor and registers itself in a thread-safe, add-only list. `ValueOf` returns an existing value or creates a new one, as ISO code lists require. |
| `src/Referencing/Cs/AxisDirection.cs` | Full port of the 40 ISO 19111 axis directions, with `[Uml]` and `Opposite`. |
| `src/Annotation/ObligationExtensions.cs` | Closed enumeration kept as a plain C# `enum`, with `IControlledVocabulary` members added as C# 14 extension members. |
| `src/StructEnum/Obligation.cs` | For comparison only: the struct-based enumeration pattern suggested in review, rendered for `Obligation`. |
| `tests/` | Ordering, lookup, concurrent creation, first-access initialization, `[Uml]` consistency, and the enum vs struct trade-offs. |

The project builds with the binding's settings (warnings as errors) plus the trimming/AOT analyzers.

## Rules a code list must follow

```csharp
public sealed class Foo : CodeList<Foo>
{
    [Uml("bar", Obligation.Conditional, Specification.Iso19111)]
    public static readonly Foo Bar = new(nameof(Bar), "bar");

    static Foo() { }   // Required: creates predefined values before the first Values or ValueOf call.
    private Foo(string name, string? identifier = null) : base(name, identifier) { }

    public static IReadOnlyList<Foo> Values => GetValues();
    public static Foo ValueOf(string name) => ValueOf(name, static n => new Foo(n));
}
```

A static `Values` property in the base class would need `RuntimeHelpers.RunClassConstructor`,
which the AOT analyzer rejects (IL2059); hence each code list declares `Values` and `ValueOf` itself.

## Differences from the Java `CodeList`

- No reflection (Java uses it to find the UML identifier and to deserialize values).
- Not `IComparable` (would require ordering operators); `Ordinal` is public.
- `ValueOf` also matches the UML identifier, and ignores case and characters other than letters and digits,
  so `"NORTH_EAST"`, `"north-east"` and `"northEast"` all find `NorthEast`.
- `ToString()` returns the name (`"North"`), as for C# enumerations.

## Build and test

```bash
dotnet test geoapi/src/main/dotnet/prototypes/codelist/tests/OpenGis.Prototype.Tests.csproj
```
