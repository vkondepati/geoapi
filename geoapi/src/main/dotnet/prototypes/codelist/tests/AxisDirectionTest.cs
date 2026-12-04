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
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using OpenGis.Annotation;
using OpenGis.Referencing.Cs;
using OpenGis.Util;
using Xunit;

namespace OpenGis.Tests;

public class AxisDirectionTest
{
    private const int PredefinedCount = 40;

    [Fact]
    public void PredefinedValuesAreInDeclarationOrder()
    {
        Assert.Same(AxisDirection.North, AxisDirection.Values[0]);
        Assert.Same(AxisDirection.Unspecified, AxisDirection.Values[PredefinedCount - 1]);
        for (int i = 0; i < PredefinedCount; i++)
        {
            Assert.Equal(i, AxisDirection.Values[i].Ordinal);
        }
    }

    /// <summary>
    /// The UML identifier is given twice: in [Uml] and in the constructor. This test (reflection in tests only)
    /// guarantees both agree, and that the name given to the constructor is the field name.
    /// </summary>
    [Fact]
    public void UmlAttributeMatchesConstructorArguments()
    {
        FieldInfo[] fields = typeof(AxisDirection).GetFields(BindingFlags.Public | BindingFlags.Static);
        Assert.Equal(PredefinedCount, fields.Length);
        foreach (FieldInfo field in fields)
        {
            var value = (AxisDirection)field.GetValue(null)!;
            UmlAttribute uml = field.GetCustomAttribute<UmlAttribute>()!;
            Assert.Equal(field.Name, value.Name);
            Assert.Equal(uml.Identifier, value.Identifier);
            Assert.Equal(Obligation.Conditional, uml.Obligation);
        }
    }

    [Theory]
    [InlineData("NorthEast")]
    [InlineData("northEast")]
    [InlineData("NORTH_EAST")]   // Java constant name
    [InlineData("north-east")]
    public void ValueOfFindsPredefinedValue(string name)
    {
        Assert.Same(AxisDirection.NorthEast, AxisDirection.ValueOf(name));
    }

    [Fact]
    public void ValueOfCreatesNewValueOnce()
    {
        AxisDirection created = AxisDirection.ValueOf("PrototypeCustomDirection");
        Assert.Equal("PrototypeCustomDirection", created.Name);
        Assert.Null(created.Identifier);
        Assert.Null(created.Opposite);
        Assert.True(created.Ordinal >= PredefinedCount);
        Assert.Same(created, AxisDirection.Values[created.Ordinal]);
        Assert.Same(created, AxisDirection.ValueOf("prototype_custom_direction"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("__")]
    public void ValueOfRejectsNamesWithoutLettersOrDigits(string name)
    {
        Assert.Throws<ArgumentException>(() => AxisDirection.ValueOf(name));
    }

    [Fact]
    public void ConcurrentValueOfCreatesASingleValue()
    {
        var results = new AxisDirection[64];
        Parallel.For(0, results.Length, i => results[i] = AxisDirection.ValueOf("PrototypeConcurrentDirection"));
        Assert.Single(results.Distinct());
        Assert.Single(AxisDirection.Values, v => v.Name == "PrototypeConcurrentDirection");
    }

    [Fact]
    public void OppositesAreSymmetric()
    {
        Assert.Same(AxisDirection.South, AxisDirection.North.Opposite);
        Assert.Same(AxisDirection.Past, AxisDirection.Future.Opposite);
        Assert.Same(AxisDirection.Unspecified, AxisDirection.Unspecified.Opposite);
        Assert.Null(AxisDirection.GeocentricX.Opposite);
        foreach (AxisDirection value in AxisDirection.Values)
        {
            if (value.Opposite is { } opposite)
            {
                Assert.Same(value, opposite.Opposite);
            }
        }
    }

    [Fact]
    public void ImplementsControlledVocabulary()
    {
        IControlledVocabulary north = AxisDirection.North;
        Assert.Equal(["North", "north"], north.Names);
        Assert.Equal(AxisDirection.Values, north.Family);
        Assert.Equal("North", north.ToString());
    }

    /// <summary>
    /// Every code list must declare a static constructor (no <c>beforefieldinit</c>), otherwise
    /// <c>Values</c> or <c>ValueOf</c> could run before the predefined values are created.
    /// </summary>
    [Fact]
    public void EveryCodeListDeclaresStaticConstructor()
    {
        Type[] codeLists = [.. typeof(AxisDirection).Assembly.GetTypes().Where(t => !t.IsAbstract && IsCodeList(t))];
        Assert.NotEmpty(codeLists);
        foreach (Type type in codeLists)
        {
            Assert.False(type.Attributes.HasFlag(TypeAttributes.BeforeFieldInit), $"{type.Name} needs a static constructor.");
        }
    }

    private static bool IsCodeList(Type type)
    {
        for (Type? t = type.BaseType; t is not null; t = t.BaseType)
        {
            if (t.IsGenericType && t.GetGenericTypeDefinition() == typeof(CodeList<>)) return true;
        }
        return false;
    }
}
