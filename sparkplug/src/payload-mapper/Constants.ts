import { MESSAGE_TYPE } from "../common/Constants"

const MESSAGE_TYPE_DITTO_ACTION : Record<MESSAGE_TYPE, string> = {
    [MESSAGE_TYPE.CREATE_DEVICE]: 'modify',
    [MESSAGE_TYPE.CREATE_NODE]: 'modify',
    [MESSAGE_TYPE.DATA_DEVICE]: 'merge',
    [MESSAGE_TYPE.DATA_NODE]: 'merge',
    [MESSAGE_TYPE.DELETE_DEVICE]: 'merge',
    [MESSAGE_TYPE.DELETE_NODE]: 'merge',
    [MESSAGE_TYPE.UNKNOWN]: ''
}

const MESSAGE_TYPE_FROM_DEVICE_CONNECTION_STATUS_PROPERTIES : Record<MESSAGE_TYPE, string[]> = {
    [MESSAGE_TYPE.CREATE_DEVICE]: ['lastMetricAt', 'lastBirthAt'],
    [MESSAGE_TYPE.CREATE_NODE]: [],
    [MESSAGE_TYPE.DATA_DEVICE]: ['lastMetricAt'],
    [MESSAGE_TYPE.DATA_NODE]: [],
    [MESSAGE_TYPE.DELETE_DEVICE]: ['lastDeathAt'],
    [MESSAGE_TYPE.DELETE_NODE]: [],
    [MESSAGE_TYPE.UNKNOWN]: []
}

const MESSAGE_TYPE_FROM_NODE_CONNECTION_STATUS_PROPERTIES : Record<MESSAGE_TYPE, string[]> = {
    [MESSAGE_TYPE.CREATE_DEVICE]: ['lastMetricAt'],
    [MESSAGE_TYPE.CREATE_NODE]: ['lastMetricAt', 'lastBirthAt'],
    [MESSAGE_TYPE.DATA_DEVICE]: ['lastMetricAt'],
    [MESSAGE_TYPE.DATA_NODE]: ['lastMetricAt'],
    [MESSAGE_TYPE.DELETE_DEVICE]: ['lastMetricAt'],
    [MESSAGE_TYPE.DELETE_NODE]: ['lastDeathAt'],
    [MESSAGE_TYPE.UNKNOWN]: []
}

enum BaseFeatureNames {
    METRICS = "metrics",
    NODE_CONFIGURATION = "nodeConfiguration",
    CONNECTION_STATUS = "connectionStatus",
} 

enum MetricFeatureNames {
    SEQ = "seq",
    CONNECTION_STATUS = "connectionStatus",
}

export {
    MESSAGE_TYPE_DITTO_ACTION,
    MESSAGE_TYPE_FROM_DEVICE_CONNECTION_STATUS_PROPERTIES,
    MESSAGE_TYPE_FROM_NODE_CONNECTION_STATUS_PROPERTIES,
    BaseFeatureNames,
    MetricFeatureNames
}