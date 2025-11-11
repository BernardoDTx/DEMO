global using System.Buffers.Binary;
global using System.Collections.Concurrent;
global using System.ComponentModel;
global using System.Diagnostics;
global using System.Diagnostics.CodeAnalysis;
global using System.Runtime.InteropServices;
global using System.Text;
global using System.Text.Json;
global using System.Text.Json.Serialization;
global using System.Xml.Serialization;

global using Microsoft.Extensions.Logging;

global using MQTTnet;
global using MQTTnet.Formatter;
global using MQTTnet.Internal;
global using MQTTnet.Protocol;

global using ProtoBuf;
global using R2UT.SparkplugNet.Core.Application;
global using R2UT.SparkplugNet.Core.Node;

global using VersionBProtoBuf = R2UT.SparkplugNet.VersionB.ProtoBuf;

global using VersionBDataTypeEnum = R2UT.SparkplugNet.VersionB.Data.DataType;
global using SystemCancellationToken = System.Threading.CancellationToken;
