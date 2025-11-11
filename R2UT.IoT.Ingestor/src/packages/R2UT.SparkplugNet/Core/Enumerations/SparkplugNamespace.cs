// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SparkplugNamespace.cs" company="Hämmer Electronics">
// The project is licensed under the MIT license.
// </copyright>
// <summary>
//   The Sparkplug namespace enumeration.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace R2UT.SparkplugNet.Core.Enumerations;

using R2UT.SparkplugNet.Core.Topics;

/// <summary>
/// The Sparkplug namespace enumeration.
/// </summary>
public enum SparkplugNamespace
{
    /// <summary>
    /// The version A namespace.
    /// </summary>
    [Description(SparkplugTopic.NamespaceSparkplugA)] // No longer used
    VersionA,

    /// <summary>
    /// The version B namespace.
    /// </summary>
    [Description(SparkplugTopic.NamespaceSparkplugB)]
    VersionB
}
