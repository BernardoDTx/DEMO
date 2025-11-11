const dittoThing: DittoThing = {
    thingId: "devices:Devices:MyDev:Dev1",
    policyId: "devices:global",
    definition: "",
    attributes: {
      name: "Dev1",
      deviceType: "device",
      description: "description",
      tags: [],
      resource: {
        id: "459ba91e651120896dc63941f8862ba3",
        type: "device"
      },
      protocol: {
        type: "sparkplug",
        deviceType: "device",
        group: "Devices",
        node: "MyDev",
        device: "Dev1"
      },
      referenceKeys: [
        "device"
      ],
      references: {
        group: "Devices",
        node: "devices:Devices:MyDev",
        parentId: "devices:Devices:MyDev"
      }
    },
    features: {}
}

const nodeDittoThing: DittoThing = {
  thingId: "devices:Devices:MyDev",
  policyId: "devices:global",
  definition: "",
  attributes: {
    name: "MyDev",
    deviceType: "device",
    description: "description",
    tags: [],
    resource: {
      id: "24c8a0a2f8b018f251fb57ce4004567b",
      type: "device"
    },
    protocol: {
      type: "sparkplug",
      deviceType: "node",
      group: "Devices",
      node: "MyDev"
    },
    referenceKeys: [
      "node",
      "parentId"
    ],
    references: {
      group: "Devices",
      parentId: "Devices"
    }
  },
  features: {}
}

const dittoThingWithoutReferences: DittoThing = {
  thingId: "devices:Devices:MyDev:Dev1",
  policyId: "devices:global",
  definition: "",
  attributes: {
    name: "Dev1",
    deviceType: "device",
    description: "description",
    tags: [],
    resource: {
      id: "459ba91e651120896dc63941f8862ba3",
      type: "device"
    },
    protocol: {
      type: "sparkplug",
      deviceType: "device",
      group: "Devices",
      node: "MyDev",
      device: "Dev1"
    },
    referenceKeys: [
      "device"
    ]
  },
  features: {}
}

const dittoThingWithoutAttributes: DittoThing = {
  thingId: "devices:Devices:MyDev:Dev1",
  policyId: "devices:global",
  definition: "",
  attributes: {},
  features: {}
}

export {
    dittoThing,
    nodeDittoThing,
    dittoThingWithoutReferences,
    dittoThingWithoutAttributes
}