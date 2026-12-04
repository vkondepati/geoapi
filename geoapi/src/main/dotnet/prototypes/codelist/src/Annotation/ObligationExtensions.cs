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
using OpenGis.Util;

namespace OpenGis.Annotation;

/// <summary>
/// Gives <see cref="Obligation"/> the members of <see cref="IControlledVocabulary"/>.
/// C# enumerations cannot implement interfaces, so the members are added as extension members,
/// and <c>AsControlledVocabulary</c> wraps a value when an <see cref="IControlledVocabulary"/> is required.
/// </summary>
public static class ObligationExtensions
{
    /// <summary>
    /// Wrapped values, created once. Index is the enumeration value.
    /// </summary>
    private static readonly Vocabulary[] vocabularies = CreateVocabularies();

    extension(Obligation obligation)
    {
        /// <summary>
        /// The UML identifier, or <see langword="null"/> for <see cref="Obligation.Forbidden"/> which is not in ISO 19115.
        /// </summary>
        public string? Identifier => obligation switch
        {
            Obligation.Mandatory   => "mandatory",
            Obligation.Optional    => "optional",
            Obligation.Conditional => "conditional",
            Obligation.Forbidden   => null,
            _ => throw new ArgumentOutOfRangeException(nameof(obligation), obligation, "Undefined obligation."),
        };

        /// <summary>
        /// This value as an <see cref="IControlledVocabulary"/>, for code that handles enumerations and code lists uniformly.
        /// </summary>
        public IControlledVocabulary AsControlledVocabulary => vocabularies[(int)obligation];

        /// <summary>
        /// All obligation values, in declaration order.
        /// </summary>
        public static IReadOnlyList<Obligation> Values => Enum.GetValues<Obligation>();
    }

    private static Vocabulary[] CreateVocabularies()
    {
        Obligation[] all = Enum.GetValues<Obligation>();
        var result = new Vocabulary[all.Length];
        for (int i = 0; i < all.Length; i++)
        {
            result[i] = new Vocabulary(all[i], result);
        }
        return result;
    }

    /// <summary>
    /// Wraps an <see cref="Obligation"/> as an <see cref="IControlledVocabulary"/>.
    /// </summary>
    private sealed class Vocabulary(Obligation value, IReadOnlyList<IControlledVocabulary> family) : IControlledVocabulary
    {
        public string Name => value.ToString();
        public string? Identifier => value.Identifier;
        public int Ordinal => (int)value;
        public IReadOnlyList<IControlledVocabulary> Family => family;
        public override string ToString() => Name;
    }
}
