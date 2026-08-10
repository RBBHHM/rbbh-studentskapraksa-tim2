import { C as ArrowRight, d as Layers } from "../_libs/lucide-react.mjs";
import { n as registryResources } from "./resources-DlfKlpc6.mjs";
import { f as Link } from "../_libs/@tanstack/react-router+[...].mjs";
import { r as require_jsx_runtime } from "../_libs/react+tanstack__react-query.mjs";
import { n as useTranslation } from "../_libs/react-i18next.mjs";
import { n as Text, t as Heading } from "./typography-B8Fld1ns.mjs";
//#region node_modules/.nitro/vite/services/ssr/assets/app.index-CXgkkreo.js
var import_jsx_runtime = require_jsx_runtime();
function Dashboard() {
	const { t } = useTranslation("registry");
	const resources = registryResources.filter((item) => item.key !== "dashboard");
	return /* @__PURE__ */ (0, import_jsx_runtime.jsxs)("section", { children: [/* @__PURE__ */ (0, import_jsx_runtime.jsxs)("div", {
		className: "rounded-sm bg-surface-inverse p-6 text-text-inverse sm:p-10",
		children: [
			/* @__PURE__ */ (0, import_jsx_runtime.jsx)(Layers, { className: "size-8" }),
			/* @__PURE__ */ (0, import_jsx_runtime.jsx)("p", {
				className: "mt-6 text-eyebrow text-text-inverse-muted",
				children: t("dashboard.eyebrow")
			}),
			/* @__PURE__ */ (0, import_jsx_runtime.jsx)(Heading, {
				level: 1,
				size: 5,
				className: "mt-2 text-text-inverse",
				children: t("dashboard.title")
			}),
			/* @__PURE__ */ (0, import_jsx_runtime.jsx)(Text, {
				className: "mt-3 max-w-prose text-text-inverse-muted",
				children: t("dashboard.description")
			})
		]
	}), /* @__PURE__ */ (0, import_jsx_runtime.jsx)("div", {
		className: "mt-8 grid gap-4 sm:grid-cols-2 xl:grid-cols-3",
		children: resources.map((resource) => /* @__PURE__ */ (0, import_jsx_runtime.jsxs)(Link, {
			to: resource.path,
			className: "group rounded-sm border border-border-subtle bg-surface-default p-5 transition hover:border-border-brand hover:shadow-sm",
			children: [
				/* @__PURE__ */ (0, import_jsx_runtime.jsx)(resource.icon, { className: "size-5" }),
				/* @__PURE__ */ (0, import_jsx_runtime.jsx)("h2", {
					className: "mt-5 font-bold",
					children: t(`resources.${resource.key}.title`)
				}),
				/* @__PURE__ */ (0, import_jsx_runtime.jsx)("p", {
					className: "mt-2 line-clamp-2 text-sm text-text-secondary",
					children: t(`resources.${resource.key}.description`)
				}),
				/* @__PURE__ */ (0, import_jsx_runtime.jsxs)("span", {
					className: "mt-5 flex items-center gap-2 text-sm font-semibold",
					children: [t("actions.open"), /* @__PURE__ */ (0, import_jsx_runtime.jsx)(ArrowRight, { className: "size-4 transition-transform group-hover:translate-x-1" })]
				})
			]
		}, resource.key))
	})] });
}
//#endregion
export { Dashboard as component };
