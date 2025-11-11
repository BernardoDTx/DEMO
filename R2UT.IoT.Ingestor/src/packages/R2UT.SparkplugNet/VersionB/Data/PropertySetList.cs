// --------------------------------------------------------------------------------------------------------------------
// <copyright file="PropertySetList.cs" company="Hämmer Electronics">
// The project is licensed under the MIT license.
// </copyright>
// <summary>
//   The externally used Sparkplug B property set list class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace R2UT.SparkplugNet.VersionB.Data;
/// <summary>
/// The externally used Sparkplug B property set list class.
/// </summary>
public sealed class PropertySetList
{
    /// <summary>
    /// Gets or sets the property sets.
    /// </summary>
    public List<PropertySet> PropertySets { get; set; } = [];
}
