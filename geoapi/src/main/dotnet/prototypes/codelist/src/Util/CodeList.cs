/*
 *    GeoAPI - .NET interfaces for OGC/ISO standards
 *    Copyright © 2026 Open Geospatial Consortium, Inc.
 *    http://www.geoapi.org
 *
 *    Licensed under the Apache License, Version 2.0 (the "License");
 *    you may not use this file except in compliance with the License.
 *    You may obtain a copy of the License at
 *
 *        http://www.apache.org/licenses/LICENSE-2.0
 *
 *    Unless required by applicable law or agreed to in writing, software
 *    distributed under the License is distributed on an "AS IS" BASIS,
 *    WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 *    See the License for the specific language governing permissions and
 *    limitations under the License.
 */
using System;
using System.Collections.Generic;
using System.Threading;

namespace OpenGis.Util;

/// <summary>
/// Base class for open enumerations (ISO code lists). Unlike a closed enumeration,
/// new values can be added at run time with the <c>ValueOf(string)</c> method of each subclass.
/// </summary>
/// <remarks>
/// <para>Each value receives its name and UML identifier in its constructor, so no reflection is needed
/// to describe a value or to look it up. Every constructed value registers itself in a thread-safe,
/// add-only list kept separately for each code list type.</para>
/// <para>Subclasses follow this pattern. The explicit static constructor, even if empty, is required:
/// it makes the runtime create the predefined values before the first call to <c>Values</c> or <c>ValueOf</c>.</para>
/// <code>
/// public sealed class Foo : CodeList&lt;Foo&gt;
/// {
///     [Uml("bar", Obligation.Conditional, Specification.Iso19111)]
///     public static readonly Foo Bar = new(nameof(Bar), "bar");
///
///     static Foo() { }
///     private Foo(string name, string? identifier = null) : base(name, identifier) { }
///
///     public static IReadOnlyList&lt;Foo&gt; Values => GetValues();
///     public static Foo ValueOf(string name) => ValueOf(name, static n => new Foo(n));
/// }
/// </code>
/// </remarks>
/// <typeparam name="T">The type of the subclass.</typeparam>
public abstract class CodeList<T> : IControlledVocabulary
    where T : CodeList<T>
{
    /// <summary>
    /// Guards additions to <see cref="values"/>. Re-entrant, so a constructor invoked by <see cref="ValueOf"/> can register itself.
    /// </summary>
    private static readonly Lock gate = new();

    /// <summary>
    /// All values created so far, in ordinal order. Replaced (never modified) on each addition, so readers need no lock.
    /// </summary>
    private static T[] values = [];

    /// <summary>
    /// Creates a new value and adds it to the list of values of type <typeparamref name="T"/>.
    /// </summary>
    /// <param name="name">The programmatic name. Must not match the name of another value of the same type.</param>
    /// <param name="identifier">The UML identifier, or <see langword="null"/> for values created at run time.</param>
    /// <exception cref="ArgumentException">If <paramref name="name"/> is blank or already used.</exception>
    protected CodeList(string name, string? identifier)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name;
        Identifier = identifier;
        lock (gate)
        {
            T[] current = values;
            if (Find(current, ToComparableName(name)) is not null)
            {
                throw new ArgumentException($"A {typeof(T).Name} named \"{name}\" already exists.", nameof(name));
            }
            Ordinal = current.Length;
            Volatile.Write(ref values, [.. current, (T)this]);
        }
    }

    /// <inheritdoc/>
    public string Name { get; }

    /// <inheritdoc/>
    public string? Identifier { get; }

    /// <inheritdoc/>
    public int Ordinal { get; }

    /// <summary>
    /// All values of the same type as this value, in ordinal order.
    /// </summary>
    public IReadOnlyList<T> Family => GetValues();

    /// <inheritdoc/>
    IReadOnlyList<IControlledVocabulary> IControlledVocabulary.Family => GetValues();

    /// <summary>
    /// Returns all values of type <typeparamref name="T"/> created so far, in ordinal order:
    /// the predefined values, followed by values added at run time.
    /// Subclasses expose this as a public static <c>Values</c> property.
    /// </summary>
    /// <returns>A snapshot of all values.</returns>
    protected static IReadOnlyList<T> GetValues() => Array.AsReadOnly(Volatile.Read(ref values));

    /// <summary>
    /// Returns the value matching the given name, or creates a new one if there is no match.
    /// The name is compared to <see cref="Name"/> and <see cref="Identifier"/>, ignoring case
    /// and ignoring characters other than letters and digits.
    /// </summary>
    /// <param name="name">The name of the value to get or create.</param>
    /// <param name="constructor">Creates a new value. Invoked at most once per new name.</param>
    /// <returns>The existing or new value.</returns>
    /// <exception cref="ArgumentException">If <paramref name="name"/> has no letters or digits.</exception>
    protected static T ValueOf(string name, Func<string, T> constructor)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(constructor);
        string search = ToComparableName(name);
        if (search.Length == 0)
        {
            throw new ArgumentException($"\"{name}\" is not a valid code name.", nameof(name));
        }
        // The predefined values are already registered: this method is called from T.ValueOf, and T has
        // an explicit static constructor, so the runtime initialized T before entering T.ValueOf.
        // The lock order is therefore always "type initialization, then gate" (no deadlock).
        if (Find(Volatile.Read(ref values), search) is { } existing)
        {
            return existing;
        }
        lock (gate)
        {
            // Check again: another thread may have added the value while we were waiting.
            return Find(values, search) ?? constructor(name);
        }
    }

    /// <summary>
    /// Returns the <see cref="Name"/> of this value, as for C# enumerations.
    /// </summary>
    /// <returns>The name of this value.</returns>
    public override string ToString() => Name;

    private static T? Find(T[] candidates, string search)
    {
        foreach (T candidate in candidates)
        {
            if (string.Equals(ToComparableName(candidate.Name), search, StringComparison.OrdinalIgnoreCase) ||
                (candidate.Identifier is { } id && string.Equals(ToComparableName(id), search, StringComparison.OrdinalIgnoreCase)))
            {
                return candidate;
            }
        }
        return null;
    }

    /// <summary>
    /// Keeps only letters and digits, so <c>"NORTH_EAST"</c>, <c>"north-east"</c> and <c>"NorthEast"</c> compare equal.
    /// </summary>
    private static string ToComparableName(string name) =>
        name.AsSpan().ContainsAnyExcept(LettersAndDigits) ? string.Concat(Array.FindAll(name.ToCharArray(), char.IsLetterOrDigit)) : name;

    private static readonly System.Buffers.SearchValues<char> LettersAndDigits =
        System.Buffers.SearchValues.Create("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789");
}
