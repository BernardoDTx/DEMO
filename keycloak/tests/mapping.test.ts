import jest from "@jest/globals";
import { dittoThing, dittoThingWithoutAttributes, dittoThingWithoutReferences, nodeDittoThing } from "./inputs";
import { nodeResourceUpsert, resourceUpsert } from "./outputs";

const { mapFromDittoProtocolMsgUpsert, mapFromDittoProtocolMsgDelete } = require("../src/mapping");

const _group= "things";
const _channel= "twin";
const _criterion= "events";
const _path= "path";
const _dittoHeaders= {};
const _status = 200;
const _extra = {};

jest.describe("mapFromDittoProtocolMsgUpsert tests", () => {
  jest.test("mapFromDittoProtocolMsgUpsert should fail if action merged without attributes", () => {
    // Arrange
    const expected = null;
    var input = {
      namespace: "devices",
      name: "Devices:MyDev:Dev1",
      action: "merged",
      value: dittoThingWithoutAttributes
    };

    // Act
    const obtained = mapFromDittoProtocolMsgUpsert(
      input.namespace,
      input.name,
      _group, _channel, _criterion, 
      input.action,
      _path, _dittoHeaders,
      input.value,
      _status, _extra
    );

    // Assert
    jest.expect(JSON.stringify(obtained)).toStrictEqual(JSON.stringify(expected));
  });

  jest.test("mapFromDittoProtocolMsgUpsert should fail if action merged without references", () => {
    // Arrange
    const expected = null;
    var input = {
      namespace: "devices",
      name: "Devices:MyDev:Dev1",
      action: "merged",
      value: dittoThingWithoutReferences
    };

    // Act
    const obtained = mapFromDittoProtocolMsgUpsert(
      input.namespace,
      input.name,
      _group, _channel, _criterion, 
      input.action,
      _path, _dittoHeaders,
      input.value,
      _status, _extra
    );

    // Assert
    jest.expect(JSON.stringify(obtained)).toStrictEqual(JSON.stringify(expected));
  });

  jest.test("mapFromDittoProtocolMsgUpsert should fail if action modified without attributes", () => {
    // Arrange
    const expected = null;
    var input = {
      namespace: "devices",
      name: "Devices:MyDev:Dev1",
      action: "modified",
      value: dittoThingWithoutAttributes
    };

    // Act
    const obtained = mapFromDittoProtocolMsgUpsert(
      input.namespace,
      input.name,
      _group, _channel, _criterion, 
      input.action,
      _path, _dittoHeaders,
      input.value,
      _status, _extra
    );

    // Assert
    jest.expect(JSON.stringify(obtained)).toStrictEqual(JSON.stringify(expected));
  });

  jest.test("mapFromDittoProtocolMsgUpsert should fail if action modified without references", () => {
    // Arrange
    const expected = null;
    var input = {
      namespace: "devices",
      name: "Devices:MyDev:Dev1",
      action: "modified",
      value: dittoThingWithoutReferences
    };

    // Act
    const obtained = mapFromDittoProtocolMsgUpsert(
      input.namespace,
      input.name,
      _group, _channel, _criterion, 
      input.action,
      _path, _dittoHeaders,
      input.value,
      _status, _extra
    );

    // Assert
    jest.expect(JSON.stringify(obtained)).toStrictEqual(JSON.stringify(expected));
  });

  jest.test("mapFromDittoProtocolMsgUpsert should success if action created", () => {
    // Arrange
    let bytePayload = null;
    let contentType = "application/json";
    var input = {
      namespace: "devices",
      name: "Devices:MyDev:Dev1",
      action: "created",
      value: dittoThing
    };
    const expected = Ditto.buildExternalMsg({}, JSON.stringify(resourceUpsert), bytePayload, contentType);

    // Act
    const obtained = mapFromDittoProtocolMsgUpsert(
      input.namespace,
      input.name,
      _group, _channel, _criterion, 
      input.action,
      _path, _dittoHeaders,
      input.value,
      _status, _extra
    );

    // Assert
    jest.expect(JSON.stringify(obtained)).toStrictEqual(JSON.stringify(expected));
  });

  jest.test("mapFromDittoProtocolMsgUpsert should success if action modified", () => {
    // Arrange
    let bytePayload = null;
    let contentType = "application/json";
    var input = {
      namespace: "devices",
      name: "Devices:MyDev:Dev1",
      action: "modified",
      value: dittoThing
    };
    const expected = Ditto.buildExternalMsg({}, JSON.stringify(resourceUpsert), bytePayload, contentType);

    // Act
    const obtained = mapFromDittoProtocolMsgUpsert(
      input.namespace,
      input.name,
      _group, _channel, _criterion, 
      input.action,
      _path, _dittoHeaders,
      input.value,
      _status, _extra
    );

    // Assert
    jest.expect(JSON.stringify(obtained)).toStrictEqual(JSON.stringify(expected));
  });

  jest.test("mapFromDittoProtocolMsgUpsert should success if action merged", () => {
    // Arrange
    let bytePayload = null;
    let contentType = "application/json";
    var input = {
      namespace: "devices",
      name: "Devices:MyDev:Dev1",
      action: "merged",
      value: dittoThing
    };
    const expected = Ditto.buildExternalMsg({}, JSON.stringify(resourceUpsert), bytePayload, contentType);

    // Act
    const obtained = mapFromDittoProtocolMsgUpsert(
      input.namespace,
      input.name,
      _group, _channel, _criterion, 
      input.action,
      _path, _dittoHeaders,
      input.value,
      _status, _extra
    );

    // Assert
    jest.expect(JSON.stringify(obtained)).toStrictEqual(JSON.stringify(expected));
  });

  jest.test("mapFromDittoProtocolMsgUpsert should success if node action created", () => {
    // Arrange
    let bytePayload = null;
    let contentType = "application/json";
    var input = {
      namespace: "devices",
      name: "Devices:MyDev",
      action: "created",
      value: nodeDittoThing
    };
    const expected = Ditto.buildExternalMsg({}, JSON.stringify(nodeResourceUpsert), bytePayload, contentType);


    // Act
    const obtained = mapFromDittoProtocolMsgUpsert(
      input.namespace,
      input.name,
      _group, _channel, _criterion, 
      input.action,
      _path, _dittoHeaders,
      input.value,
      _status, _extra
    );

    // Assert
    jest.expect(JSON.stringify(obtained)).toStrictEqual(JSON.stringify(expected));
  });
});

jest.describe("mapFromDittoProtocolMsgDelete tests", () => {
    jest.test("mapFromDittoProtocolMsgDelete should success if delete action", () => {
      // Arrange
      let bytePayload = null;
      let contentType = "application/json";
      var input = {
        namespace: "devices",
        name: "Devices:MyDev:Dev1",
        action: "deleted",
        value: {}
      };
      const expected = Ditto.buildExternalMsg({}, "{}", bytePayload, contentType);

      // Act
      const obtained = mapFromDittoProtocolMsgDelete(
        input.namespace,
        input.name,
        _group, _channel, _criterion, 
        input.action,
        _path, _dittoHeaders,
        input.value,
        _status, _extra
      );

      // Assert
      jest.expect(JSON.stringify(obtained)).toStrictEqual(JSON.stringify(expected));
    });

    jest.test("mapFromDittoProtocolMsgDelete should fail if created action", () => {
      // Arrange
      var input = {
        namespace: "devices",
        name: "Devices:MyDev:Dev1",
        action: "created",
        value: {}
      };
      const expected = null;

      // Act
      const obtained = mapFromDittoProtocolMsgDelete(
        input.namespace,
        input.name,
        _group, _channel, _criterion, 
        input.action,
        _path, _dittoHeaders,
        input.value,
        _status, _extra
      );

      // Assert
      jest.expect(JSON.stringify(obtained)).toStrictEqual(JSON.stringify(expected));
    });

    jest.test("mapFromDittoProtocolMsgDelete should fail if merged action", () => {
      // Arrange
      var input = {
        namespace: "devices",
        name: "Devices:MyDev:Dev1",
        action: "merged",
        value: {}
      };
      const expected = null;

      // Act
      const obtained = mapFromDittoProtocolMsgDelete(
        input.namespace,
        input.name,
        _group, _channel, _criterion, 
        input.action,
        _path, _dittoHeaders,
        input.value,
        _status, _extra
      );

      // Assert
      jest.expect(JSON.stringify(obtained)).toStrictEqual(JSON.stringify(expected));
    });

    jest.test("mapFromDittoProtocolMsgDelete should fail if modified action", () => {
      // Arrange
      var input = {
        namespace: "devices",
        name: "Devices:MyDev:Dev1",
        action: "modified",
        value: {}
      };
      const expected = null;

      // Act
      const obtained = mapFromDittoProtocolMsgDelete(
        input.namespace,
        input.name,
        _group, _channel, _criterion, 
        input.action,
        _path, _dittoHeaders,
        input.value,
        _status, _extra
      );

      // Assert
      jest.expect(JSON.stringify(obtained)).toStrictEqual(JSON.stringify(expected));
    });
  });