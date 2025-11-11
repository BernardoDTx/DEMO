using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Params;
using DTx.Base.Common.Misc;
using R2UT.IoT.Ingestor.Entities.Common;
using R2UT.SparkplugNet.Core.Enumerations;
using R2UT.SparkplugNet.VersionB.Data;

namespace R2UT.IoT.Ingestor.Entities.Processors;

public static class Converter
{
    public static InsertDeviceParams ConvertToInsertDeviceParams(Metric metric, string AssetGroup, string NodeId, string Thing, string Name, SparkplugMessageType messageType)
    {
        string dataType = NormalizeNumericDataType(metric.DataType);

        var deviceParams = new InsertDeviceParams(
            Measurement: Constants.DefaultMeasurementName,
            Field: dataType,
            Value: NormalizeValue(metric.DataType, $"{metric.Value}"),
            Alias: metric.Alias.ToString()!,
            AssetGroup: AssetGroup,
            Name: Name,
            NodeId: NodeId,
            Thing: Thing,
            Type: dataType,
            MessageType: messageType.ToDescription()
        );

        return deviceParams;
    }

    private static string NormalizeNumericDataType(DataType datatype) => datatype switch
    {
        DataType.Int8 => nameof(DataType.Double),
        DataType.Int16 => nameof(DataType.Double),
        DataType.Int32 => nameof(DataType.Double),
        DataType.Int64 => nameof(DataType.Double),
        DataType.UInt8 => nameof(DataType.Double),
        DataType.UInt16 => nameof(DataType.Double),
        DataType.UInt32 => nameof(DataType.Double),
        DataType.UInt64 => nameof(DataType.Double),
        DataType.Float => nameof(DataType.Double),
        DataType.Double => nameof(DataType.Double),
        DataType.Boolean => nameof(DataType.Boolean),
        DataType.String => nameof(DataType.String),
        DataType.DateTime => nameof(DataType.DateTime),
        DataType.Text => nameof(DataType.Text),
        DataType.Uuid => nameof(DataType.Uuid),
        DataType.DataSet => nameof(DataType.DataSet),
        DataType.Bytes => nameof(DataType.Bytes),
        DataType.File => nameof(DataType.File),
        DataType.Template => nameof(DataType.Template),
        DataType.PropertySet => nameof(DataType.PropertySet),
        DataType.PropertySetList => nameof(DataType.PropertySetList),
        DataType.Int8Array => nameof(DataType.Int8Array),
        DataType.Int16Array => nameof(DataType.Int16Array),
        DataType.Int32Array => nameof(DataType.Int32Array),
        DataType.Int64Array => nameof(DataType.Int64Array),
        DataType.UInt8Array => nameof(DataType.UInt8Array),
        DataType.UInt16Array => nameof(DataType.UInt16Array),
        DataType.UInt32Array => nameof(DataType.UInt32Array),
        DataType.UInt64Array => nameof(DataType.UInt64Array),
        DataType.FloatArray => nameof(DataType.FloatArray),
        DataType.DoubleArray => nameof(DataType.DoubleArray),
        DataType.BooleanArray => nameof(DataType.BooleanArray),
        DataType.StringArray => nameof(DataType.StringArray),
        DataType.DateTimeArray => nameof(DataType.DateTimeArray),
        _ => nameof(DataType.Unknown)
    };

    private static dynamic NormalizeValue(DataType datatype, string value)
    {
        return datatype switch
        {
            DataType.Boolean => TryConvertToBool(value),
            DataType.Int8 => TryParseDouble(value, out var i8) ? i8 : 0.0,
            DataType.Int16 => TryParseDouble(value, out var i16) ? i16 : 0.0,
            DataType.Int32 => TryParseDouble(value, out var i32) ? i32 : 0.0,
            DataType.Int64 => TryParseDouble(value, out var i64) ? i64 : 0.0,
            DataType.UInt8 => TryParseDouble(value, out var ui8) ? ui8 : 0.0,
            DataType.UInt16 => TryParseDouble(value, out var ui16) ? ui16 : 0.0,
            DataType.UInt32 => TryParseDouble(value, out var ui32) ? ui32 : 0.0,
            DataType.UInt64 => TryParseDouble(value, out var ui64) ? ui64 : 0.0,
            DataType.Float => TryParseDouble(value, out var f) ? f : 0.0,
            DataType.Double => TryParseDouble(value, out var d) ? d : 0.0,
            DataType.String => value?.ToString() ?? string.Empty,
            DataType.Text => value?.ToString() ?? string.Empty,
            DataType.DateTime => FormatDateTime(value),
            DataType.Uuid => value?.ToString() ?? string.Empty,
            DataType.DataSet => value?.ToString() ?? string.Empty,
            DataType.Bytes => value?.ToString() ?? string.Empty,
            DataType.File => value?.ToString() ?? string.Empty,
            DataType.Template => value?.ToString() ?? string.Empty,
            DataType.PropertySet => value?.ToString() ?? string.Empty,
            DataType.PropertySetList => value?.ToString() ?? string.Empty,
            DataType.Int8Array => value?.ToString() ?? string.Empty,
            DataType.Int16Array => value?.ToString() ?? string.Empty,
            DataType.Int32Array => value?.ToString() ?? string.Empty,
            DataType.Int64Array => value?.ToString() ?? string.Empty,
            DataType.UInt8Array => value?.ToString() ?? string.Empty,
            DataType.UInt16Array => value?.ToString() ?? string.Empty,
            DataType.UInt32Array => value?.ToString() ?? string.Empty,
            DataType.UInt64Array => value?.ToString() ?? string.Empty,
            DataType.FloatArray => value?.ToString() ?? string.Empty,
            DataType.DoubleArray => value?.ToString() ?? string.Empty,
            DataType.BooleanArray => value?.ToString() ?? string.Empty,
            DataType.StringArray => value?.ToString() ?? string.Empty,
            DataType.DateTimeArray => FormatDateTime(value),
            DataType.Unknown => value?.ToString() ?? string.Empty,
            _ => TryParseDouble(value, out var def) ? def : 0.0,
        };
    }

    private static string FormatDateTime(string? value)
    {
        if (DateTime.TryParse(value, out var dateTime))
        {
            // Convert to UTC and format in ISO 8601 format that InfluxDB can parse
            return dateTime.ToUniversalTime().ToString("o");
        }
        return DateTime.MinValue.ToUniversalTime().ToString("o");
    }

    private static bool TryParseDouble(string input, out double result)
    {
        return double.TryParse(input?.ToString(), out result);
    }

    private static bool TryConvertToBool(string input)
    {
        if (bool.TryParse(input?.ToString(), out bool result))
            return result;

        return false;
    }
}