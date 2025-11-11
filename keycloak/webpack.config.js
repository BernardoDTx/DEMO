const path = require("path");
const TerserPlugin = require("terser-webpack-plugin"); // Add this line

module.exports = {
  entry: {
    ["r2u-keycloak"]: "./src/r2u-index.ts",
    ["ngs-keycloak"]: "./src/ngs-index.ts",
  },
  mode: "production",
  module: {
    rules: [
      {
        test: /\.(?:ts|js|mjs|cjs)$/,
        exclude: /node_modules/,
        use: {
          loader: "babel-loader",
          options: {},
        },
      },
    ],
  },
  resolve: {
    extensions: [".ts", ".js"],
  },
  output: {
    filename: "[name].js",
    path: path.resolve(__dirname, "dist"),
    library: {
      type: "commonjs-module",
    },
  },
  target: ["node", "es5"],
  optimization: {
    minimize: true,
    minimizer: [
      new TerserPlugin({
        terserOptions: {
          mangle: true,
          compress: true,
        },
      }),
    ],
  },
};
