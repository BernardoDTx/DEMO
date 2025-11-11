using System.Buffers;

namespace R2UT.SparkplugNet.Core.Application;

/// <summary>
/// Provides utility methods for converting Sparkplug primitive types.
/// </summary>
/// <remarks>This class contains methods to facilitate the conversion of Sparkplug-related data types, such as
/// handling sequences of bytes and converting them into usable formats.</remarks>
public static class SparkplugPrimitiveTypeConverter
{
    /// <summary>
    /// Converts the specified <see cref="ReadOnlySequence{T}"/> of bytes into a single byte array.
    /// </summary>
    /// <param name="data">The <see cref="ReadOnlySequence{T}"/> containing the sequence of bytes to convert.</param>
    /// <returns>A byte array containing the data from the <paramref name="data"/> sequence. If the sequence consists of multiple
    /// segments, the segments are concatenated into a single array.</returns>
    public static byte[] GetPayloadBytes(ReadOnlySequence<byte> data)
    {
        if (data.IsSingleSegment)
        {
            return  data.First.ToArray();
        }
        
        return data.ToArray();
    }
}