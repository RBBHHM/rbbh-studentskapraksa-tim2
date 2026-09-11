import assert from "node:assert/strict";
import { readFile } from "node:fs/promises";
import test from "node:test";

const packageJson = JSON.parse(await readFile(new URL("../../package.json", import.meta.url), "utf8"));
const workspace = await readFile(new URL("../../pnpm-workspace.yaml", import.meta.url), "utf8");
const webpackConfig = await readFile(new URL("../../webpack.config.cjs", import.meta.url), "utf8");
const webConfig = await readFile(new URL("../../deploy/iis/web.config", import.meta.url), "utf8");
const publicWebConfig = await readFile(new URL("../../public/web.config", import.meta.url), "utf8");
const runtimeGenerator = await readFile(new URL("../../scripts/config/generate-runtime-config.mjs", import.meta.url), "utf8");
const publishScript = await readFile(new URL("../../../../scripts/Publish-FrontendIis.ps1", import.meta.url), "utf8");

test("frontend toolchain does not depend on blocked native Vite tooling", () => {
  const dependencies = { ...packageJson.dependencies, ...packageJson.devDependencies };
  for (const name of ["vite", "nitro", "esbuild", "@vitejs/plugin-react", "@tailwindcss/vite", "@tanstack/react-start"]) {
    assert.equal(dependencies[name], undefined, `${name} must not be installed`);
  }
  assert.doesNotMatch(workspace, /esbuild/u);
});

test("Webpack serves the SPA and proxies backend routes", () => {
  assert.match(packageJson.scripts.dev, /webpack serve/u);
  assert.match(packageJson.scripts.build, /webpack/u);
  assert.match(webpackConfig, /filename:\s*production\s*\?\s*"_shell\.html"\s*:\s*"index\.html"/u);
  assert.match(webpackConfig, /historyApiFallback:\s*true/u);
  assert.match(webpackConfig, /"\/api"/u);
  assert.match(webpackConfig, /ts-loader/u);
});

test("global styles are preserved by Webpack tree shaking", () => {
  assert.deepEqual(packageJson.sideEffects, ["**/*.css"]);
  assert.match(webpackConfig, /style-loader/u);
  assert.match(webpackConfig, /MiniCssExtractPlugin/u);
});

test("IIS package proxies API and OIDC routes", () => {
  assert.match(webConfig, /name="OCP backend reverse proxy"/u);
  for (const route of ["api", "authentication", "health", "openapi", "signin-oidc", "signout-callback-oidc"]) {
    assert.match(webConfig, new RegExp(`\\b${route}\\b`, "u"));
  }
  assert.match(webConfig, /HTTP_X_FORWARDED_HOST/u);
  assert.match(webConfig, /HTTP_X_FORWARDED_PROTO/u);
  assert.match(publishScript, /BackendOrigin/u);
});

test("IIS serves browser localization requests and packaged fonts", () => {
  assert.match(webConfig, /fileExtension="\.json" mimeType="application\/json"/u);
  assert.doesNotMatch(webConfig, /application\/json; charset=/u);
  assert.match(webConfig, /fileExtension="\.woff2" mimeType="font\/woff2"/u);
});

test("IIS security headers replace inherited values before being added", () => {
  for (const config of [webConfig, publicWebConfig]) {
    for (const header of ["X-Frame-Options", "X-Content-Type-Options", "Referrer-Policy"]) {
      const remove = config.indexOf(`<remove name="${header}" />`);
      const add = config.indexOf(`<add name="${header}"`);
      assert.ok(remove >= 0, `${header} must remove an inherited value`);
      assert.ok(add > remove, `${header} must be added after removing an inherited value`);
    }
  }
});

test("deployment config overrides local environment and uses same-origin API", () => {
  assert.match(runtimeGenerator, /process\.env\[sourceKey\] \?\? values\[sourceKey\]/u);
  assert.match(runtimeGenerator, /--same-origin/u);
  assert.match(publishScript, /--environment production/u);
  assert.match(publishScript, /\/localization\/manifests\/production\.json/u);
});
