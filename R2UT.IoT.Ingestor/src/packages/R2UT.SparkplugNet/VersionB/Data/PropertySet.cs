// --------------------------------------------------------------------------------------------------------------------
// <copyright file="PropertySet.cs" company="Hämmer Electronics">
// The project is licensed under the MIT license.
// </copyright>
// <summary>
//   The externally used Sparkplug B property set class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace R2UT.SparkplugNet.VersionB.Data;
/// <summary>
/// The externally used Sparkplug B property set class.
/// </summary>
public sealed class PropertySet
{
    /// <summary>
    /// Gets or sets the keys.
    /// </summary>
    public List<string> Keys { get; set; } = [];

    /// <summary>
    /// Gets or sets the values.
    /// </summary>
    public List<PropertyValue> Values { get; set; } = [];
}
