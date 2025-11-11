import { JSONSchema4TypeName } from "json-schema";

const DEVICES_NAMESPACE: string = "devices";
const DEVICE_TYPE: string = "device";
const DEVICE_CONTROL_METRIC: string = "Device Control/Rebirth";
const DEVICE_TYPE_KEY: string = "DeviceType";
const PROTOCOL_NAME_KEY: string = "ProtocolName";
const DEVICE_PROPERTIES: string = "Properties/";
const POLICY_ID: string = "devices:global";

enum MESSAGE_TYPE {
    CREATE_DEVICE,
    CREATE_NODE,
    DATA_NODE,
    DATA_DEVICE,
    DELETE_DEVICE,
    DELETE_NODE,
    UNKNOWN
}

enum SPARKPLUG_THING_TYPE {
    DEVICE,
    NODE
}

enum METRIC_PERMISSION_TYPE {
    READ = "read-only",
    WRITE = "write-only",
    READ_WRITE = "read-write"
}

const TOPIC_TYPE_MESSAGE_TYPE : { [key: string]: MESSAGE_TYPE } = {
    "DBIRTH": MESSAGE_TYPE.CREATE_DEVICE,
    "NBIRTH" : MESSAGE_TYPE.CREATE_NODE,
    "DDATA": MESSAGE_TYPE.DATA_DEVICE,
    "NDATA": MESSAGE_TYPE.DATA_NODE,
    "DDEATH": MESSAGE_TYPE.DELETE_DEVICE,
    "NDEATH": MESSAGE_TYPE.DELETE_NODE
}

const MESSAGE_TYPE_TOPIC_TYPE = {
    [MESSAGE_TYPE.CREATE_DEVICE]: "DBIRTH",
    [MESSAGE_TYPE.CREATE_NODE]: "NBIRTH",
    [MESSAGE_TYPE.DATA_DEVICE]: "DDATA",
    [MESSAGE_TYPE.DATA_NODE]: "NDATA",
    [MESSAGE_TYPE.DELETE_DEVICE]: "DDEATH",
    [MESSAGE_TYPE.DELETE_NODE]: "NDEATH"
};

const METRIC_DATA_TYPE : { [key: string]: JSONSchema4TypeName } = {
    "Int8": 'number',
    "Int16" : 'number',
    "Int32": 'number',
    "Int64": 'number',
    "UInt8": 'number',
    "UInt16" : 'number',
    "UInt32": 'number',
    "UInt64": 'number',
    "Float": 'number',
    "Double": 'number',
    "Boolean": 'boolean',
    "String": 'string',
    "DateTime": 'string',
    "Text": 'string',
    "UUID": 'string',
    "DataSet": 'object',
    "Bytes": 'string',
    "File": 'string',
    "Template": 'object',
    "PropertySet": 'object',
    "PropertySetList": 'object'
}

const commandMetricsPrefix: string[] = [
    "Device Control/",
    "Node Control/"
  ];


const propertiesMetricsPrefix: string[] = [
    "Properties/"
  ];

export {
    SPARKPLUG_THING_TYPE,
    DEVICE_TYPE,
    MESSAGE_TYPE,
    METRIC_DATA_TYPE,
    TOPIC_TYPE_MESSAGE_TYPE,
    MESSAGE_TYPE_TOPIC_TYPE,
    DEVICES_NAMESPACE,
    DEVICE_CONTROL_METRIC,
    POLICY_ID,
    commandMetricsPrefix,
    propertiesMetricsPrefix,
    METRIC_PERMISSION_TYPE,
    DEVICE_TYPE_KEY,
    DEVICE_PROPERTIES,
    PROTOCOL_NAME_KEY
} 