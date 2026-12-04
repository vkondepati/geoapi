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

namespace OpenGis.Util;

/// <summary>
/// Common interface of all enumerations and code lists.
/// </summary>
public interface IControlledVocabulary
{
    /// <summary>
    /// The programmatic name of this value. For predefined values, this is the C# member name.
    /// </summary>
    string Name { get; }

    /// <summary>
    /// The UML identifier of this value, or <see langword="null"/> if none.
    /// </summary>
    string? Identifier => null;

    /// <summary>
    /// All names of this value: <see cref="Name"/>, followed by <see cref="Identifier"/> if it differs.
    /// </summary>
    IReadOnlyList<string> Names => Identifier is { } id && id != Name ? [Name, id] : [Name];

    /// <summary>
    /// The position of this value in its <see cref="Family"/>.
    /// </summary>
    int Ordinal { get; }

    /// <summary>
    /// All values of the same kind as this value, in ordinal order.
    /// </summary>
    IReadOnlyList<IControlledVocabulary> Family { get; }
}
