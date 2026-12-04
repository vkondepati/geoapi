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
using OpenGis.Annotation;
using OpenGis.Util;
using Xunit;
using StructObligation = OpenGis.Prototype.StructEnum.Obligation;
using StructObligationKind = OpenGis.Prototype.StructEnum.ObligationKind;

namespace OpenGis.Tests;

/// <summary>
/// Side by side: the plain enum with extension members (proposed) and the struct-enum (template output).
/// </summary>
public class ObligationComparisonTest
{
    // ---- Plain enum + extension members ----

    [Fact]
    public void EnumHasUmlIdentifiers()
    {
        Assert.Equal("mandatory", Obligation.Mandatory.Identifier);
        Assert.Null(Obligation.Forbidden.Identifier);   // GeoAPI departure, not in ISO 19115.
        Assert.Equal(4, Obligation.Values.Count);        // Static extension property (C# 14).
    }

    [Fact]
    public void EnumCanBeUsedAsControlledVocabulary()
    {
        IControlledVocabulary v = Obligation.Conditional.AsControlledVocabulary;
        Assert.Equal("Conditional", v.Name);
        Assert.Equal(["Conditional", "conditional"], v.Names);
        Assert.Equal(2, v.Ordinal);
        Assert.Equal(4, v.Family.Count);
        Assert.Same(v, Obligation.Conditional.AsControlledVocabulary);
    }

    [Fact]
    public void EnumSwitchesOnConstants()
    {
        static string Describe(Obligation o) => o switch
        {
            Obligation.Mandatory   => "M",
            Obligation.Optional    => "O",
            Obligation.Conditional => "C",
            Obligation.Forbidden   => "X",
            _ => "?",
        };
        Assert.Equal("C", Describe(Obligation.Conditional));
    }

    [Fact]
    public void EnumDefaultIsFirstIsoValue()
    {
        // Caveat of plain enums: an uninitialized field silently reads as Mandatory.
        Assert.Equal(Obligation.Mandatory, default(Obligation));
    }

    // ---- Struct-enum (template output) ----

    [Fact]
    public void StructNeedsANonIsoEmptyMember()
    {
        Assert.Equal(StructObligation.None, default(StructObligation));
        Assert.Equal(5, StructObligation.Elements.Count);   // ISO 19115 + GeoAPI define 4.
        int ordinal = StructObligation.Mandatory;           // Implicit conversion: 1, not 0 as in ISO order.
        Assert.Equal(1, ordinal);
    }

    [Fact]
    public void StructSwitchesThroughCompanionEnum()
    {
        // `case StructObligation.Mandatory:` does not compile (static readonly field, not a constant).
        static string Describe(StructObligation o) => o.PredefinedValue switch
        {
            StructObligationKind.Mandatory   => "M",
            StructObligationKind.Optional    => "O",
            StructObligationKind.Conditional => "C",
            StructObligationKind.Forbidden   => "X",
            _ => "?",
        };
        Assert.Equal("C", Describe(StructObligation.Conditional));
    }

    [Fact]
    public void StructValueOfHidesUnknownNames()
    {
        // Unknown text silently becomes None instead of failing.
        Assert.Equal(StructObligation.None, StructObligation.ValueOf("mandatry"));
    }
}
