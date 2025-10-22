// src/setupTests.js
import '@testing-library/jest-dom';
jest.mock('axios', () => require('./mocks/axios').default);
