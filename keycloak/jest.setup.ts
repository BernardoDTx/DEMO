// jest.setup.ts
import mockDitto from './tests/__mocks__/ditto.mock';

(global as any).Ditto = mockDitto; // Cast `any` if global typing isn't strict
