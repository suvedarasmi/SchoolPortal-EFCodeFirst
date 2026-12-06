
module.exports = {
  testEnvironment: 'jsdom',

  transform: {
    '^.+\\.[jt]sx?$': 'babel-jest'
  },

  setupFilesAfterEnv: ['<rootDir>/src/setupTests.js'],

  testMatch: ['**/__tests__/**/*.test.{js,jsx}'],

  moduleNameMapper: {
    '^axios$': '<rootDir>/node_modules/axios/dist/node/axios.cjs',

    '^\\./baseUrl$': '<rootDir>/src/test/baseUrl.mock.js',

    '\\.(css|less|scss|sass)$': '<rootDir>/src/test/styleMock.js'
  }
};
