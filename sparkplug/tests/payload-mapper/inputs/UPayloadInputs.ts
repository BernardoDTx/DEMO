import { UPayload } from "sparkplug-payload/lib/sparkplugbpayload";

const payloadDDATA: UPayload = {
    metrics: [
      {
        name: "Temperature",
        value: 22.5,
        type: "Double",
        timestamp: 1694790843000
      },
      {
        name: "Properties/DeviceType",
        type: "String",
        value: "TemperatureSensor",
        timestamp: 1694790843000
      },
      {
        name: "Humidity",
        value: 45.3,
        type: "Double",
        timestamp: 1694790843000
      },
      {
        name: "DeviceStatus",
        value: "Running",
        type: "String",
        timestamp: 1694790843000
      }
    ],
    "seq": 123,
    "timestamp": 1694790843000
}

const payloadNDATA: UPayload = {
    metrics: [
    ],
    "seq": 123,
    "timestamp": 1694790843000
}

const payloadDDATAwithCommand: UPayload = {
    metrics: [
      {
        name: "Meeting room switch",
        alias: 11,
        timestamp: 1694790843000,
        type: "Boolean",
        value: false,
        properties: {
          permission: {
            value:"read-write",
            type: "String"
          }
        }
      },
      {
        name: "Properties/Model",
        type: "String",
        value: "ModelX",
        timestamp: 1694790843000
      },
      {
        name: "Humidity",
        value: 45.3,
        type: "Double",
        timestamp: 1694790843000
      }
    ],
    "seq": 123,
    "timestamp": 1694790843000
}

const payloadDDATAwithMultipleCommands: UPayload = { 
    timestamp: 1694790843000,
    metrics:[
        {
            name: "Device Control/Rebirth",
            alias: 10,
            timestamp: 1694790843000,
            type: "Boolean",
            value: false
        },
        {
            name: "Meeting room switch",
            alias: 11,
            timestamp: 1694790843000,
            type: "Boolean",
            properties:{
                permission: {
                    value:"read-write",
                    type: "String"
                }
            },
            value: false
        },
        {
            name: "Room temperature",
            alias: 12,
            timestamp: 1694790843000,
            type: "Float",
            properties:{
                permission: {
                    value:"read-only",
                    type: "String"
                }
            },
            value: 20.110000610351562
        },
        {
            name: "Light Dimming",
            alias: 13,
            timestamp: 1694790843000,
            type: "Float",
            isNull: true,
            value: null,
            properties:{
                permission: {
                    value:"read-write",
                    type: "String"
                }
            }
        },
        {
            name: "Temperature",
            alias: 14,
            timestamp: 1694790843000,
            type: "Float",
            properties:{
                permission: {
                    value:"read-only",
                    type: "String"
                }
            },
            value: 20.100000381469727
        },
        {
            name: "Wind Force",
            alias: 15,
            timestamp: 1694790843000,
            type: "Float",
            properties:{
                permission: {
                    value:"read-only",
                    type: "String"
                }
            },
            value: 35
        },
        {
            name: "Brightness",
            alias:16,
            timestamp: 1694790843000,
            type: "Float",
            properties:{
                permission: {
                    value:"read-write",
                    type: "String"
                },
                unit_quantity: {
                    value: "voltage",
                    type: "String"
                }
            },
            value: 112
        },
        {
            name: "GPS Date & Time synchronized",
            alias: 17,
            timestamp: 1694790843000,
            type: "Boolean",
            properties:{
                permission: {
                    value:"read-only",
                    type: "String"
                }
            },
            value:false
        }
    ],
    seq: 123
}

const payloadDDEATH: UPayload = {
    metrics: [
    ],
    "seq": 123,
    "timestamp": 1694790843000
}

const payloadNDEATH: UPayload = {
    metrics: [
    ],
    "seq": 123,
    "timestamp": 1694790843000
}

const payloadNBIRTH: UPayload = {
    metrics: [
    ],
    "seq": 123,
    "timestamp": 1694790843000
}

const payloadDBIRTH: UPayload = {
    metrics: [
      {
        name: "Temperature",
        value: 22.5,
        type: "Double",
        timestamp: 1694790843000
      }
    ],
    "seq": 123,
    "timestamp": 1694790843000
}

const payloadDBIRTHwithProtocolName: UPayload = {
    metrics: [
      {
        name: "Temperature",
        value: 22.5,
        type: "Double",
        timestamp: 1694790843000
      },
      {
        name: "Properties/ProtocolName",
        value: "Knx",
        type: "String",
        timestamp: 1694790843000
      }
    ],
    "seq": 123,
    "timestamp": 1694790843000
}

export { 
    payloadDDATA,
    payloadNDATA,
    payloadDDATAwithCommand,
    payloadDDATAwithMultipleCommands,
    payloadDDEATH,
    payloadNDEATH,
    payloadNBIRTH,
    payloadDBIRTH,
    payloadDBIRTHwithProtocolName
};