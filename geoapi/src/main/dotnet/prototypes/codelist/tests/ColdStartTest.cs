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
using System.Collections.Generic;
using OpenGis.Util;
using Xunit;

namespace OpenGis.Tests;

/// <summary>
/// A code list touched only by <see cref="ColdStartTest"/>, so <c>ValueOf</c> is its very first access.
/// </summary>
public sealed class ColdStartCode : CodeList<ColdStartCode>
{
    public static readonly ColdStartCode Alpha = new(nameof(Alpha), "alpha");
    public static readonly ColdStartCode Beta  = new(nameof(Beta),  "beta");

    static ColdStartCode() { }
    private ColdStartCode(string name, string? identifier = null) : base(name, identifier) { }

    public static IReadOnlyList<ColdStartCode> Values => GetValues();
    public static ColdStartCode ValueOf(string name) => ValueOf(name, static n => new ColdStartCode(n));
}

public class ColdStartTest
{
    /// <summary>
    /// <c>ValueOf</c> before any field access must return the predefined value, not create a duplicate.
    /// </summary>
    [Fact]
    public void ValueOfAsFirstAccessReturnsPredefinedValue()
    {
        ColdStartCode beta = ColdStartCode.ValueOf("beta");
        Assert.Same(ColdStartCode.Beta, beta);
        Assert.Equal(2, ColdStartCode.Values.Count);
    }
}
