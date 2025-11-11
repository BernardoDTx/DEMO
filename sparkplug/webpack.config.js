const path = require("path");
const TerserPlugin = require("terser-webpack-plugin"); // Add this line

module.exports = {
  entry: {
    "sparkplug": "./src/payload-mapper/DittoMessageMapper.ts",
  },
  mode: "production",
  module: {
    rules: [
      {
        test: /\.ts$/,
        use: "ts-loader",
        exclude: /node_modules/,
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
            mangle: false,
            compress: true,
        },
      }),
    ],
  },
};
