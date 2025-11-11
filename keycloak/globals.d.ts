import mockDitto from './__mocks__/ditto.mock';

declare global {
  // Augment the globalThis type
  var Ditto: typeof mockDitto;
}

export {};
