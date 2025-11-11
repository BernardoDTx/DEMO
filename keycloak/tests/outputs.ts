const resourceUpsert = 
{
    id:"459ba91e651120896dc63941f8862ba3",
    name:"devices:Devices:MyDev:Dev1",
    displayName:"devices:Devices:MyDev:Dev1",
    type:"device",
    uris:[
        "devices",
        "devices/devices:Devices:MyDev:Dev1",
        "group/Devices/devices",
        "group/Devices/devices/devices:Devices:MyDev:Dev1",
        "node/devices:Devices:MyDev/devices",
        "node/devices:Devices:MyDev/devices/devices:Devices:MyDev:Dev1",
        "parentId/devices:Devices:MyDev/devices",
        "parentId/devices:Devices:MyDev/devices/devices:Devices:MyDev:Dev1"
    ],
    scopes:[
        "devices.read",
        "devices.update",
        "devices.delete",
        "devices.command"
    ],
    parentId:null,
    parentName:"devices:Devices:MyDev"
};

const nodeResourceUpsert = 
{
    id:"24c8a0a2f8b018f251fb57ce4004567b",
    name:"devices:Devices:MyDev",
    displayName:"devices:Devices:MyDev",
    type:"device",
    uris:[
        "devices",
        "devices/devices:Devices:MyDev",
        "group/Devices/devices",
        "group/Devices/devices/devices:Devices:MyDev",
        "parentId/Devices/devices",
        "parentId/Devices/devices/devices:Devices:MyDev"
    ],
    scopes:[
        "devices.read",
        "devices.update",
        "devices.delete",
        "devices.command"
    ],
    parentId:null,
    parentName:"Devices"
};

export { 
    resourceUpsert,
    nodeResourceUpsert
};