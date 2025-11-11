// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SparkplugBase.Events.cs" company="Hämmer Electronics">
// The project is licensed under the MIT license.
// </copyright>
// <summary>
//   A base class for all Sparkplug applications, nodes and devices.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace R2UT.SparkplugNet.Core;

using R2UT.SparkplugNet.Core.Interfaces;

/// <inheritdoc cref="ISparkplugConnection{T}"/>
/// <summary>
/// A base class for all Sparkplug applications, nodes and devices.
/// </summary>
/// <seealso cref="ISparkplugConnection{T}"/>
public partial class SparkplugBase<T> : ISparkplugConnection<T> where T : IMetric, new()
{
    #region Disconnected
    /// <summary>
    /// The disconnected event.
    /// </summary>
    protected AsyncEvent<SparkplugEventArgs> disconnectedEvent = new();

    /// <summary>
    /// Occurs when the disconnected event was received.
    /// </summary>
    public event Func<SparkplugEventArgs, Task> Disconnected
    {
        add => this.disconnectedEvent.AddHandler(value);
        remove => this.disconnectedEvent.RemoveHandler(value);
    }

    /// <summary>
    /// Fires the disconnected event asynchronously.
    /// </summary>
    protected Task FireDisconnected()
    {
        return this.disconnectedEvent.InvokeAsync(new SparkplugEventArgs(this));
    }
    #endregion

    #region Connected
    /// <summary>
    /// The connected event.
    /// </summary>
    protected AsyncEvent<SparkplugEventArgs> connectedEvent = new();

    /// <summary>
    /// Occurs when the connected event was received.
    /// </summary>
    public event Func<SparkplugEventArgs, Task> Connected
    {
        add => this.connectedEvent.AddHandler(value);
        remove => this.connectedEvent.RemoveHandler(value);
    }

    /// <summary>
    /// Fires the disconnected event asynchronously.
    /// </summary>
    protected Task FireConnected()
    {
        return this.connectedEvent.InvokeAsync(new SparkplugEventArgs(this));
    }
    #endregion
}
