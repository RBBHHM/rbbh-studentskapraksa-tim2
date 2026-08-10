import { s as RefreshCw, y as CircleAlert } from "../_libs/lucide-react.mjs";
import { r as resourcesBySlug } from "./resources-DlfKlpc6.mjs";
import { _ as notFound } from "../_libs/@tanstack/react-router+[...].mjs";
import { r as require_jsx_runtime, t as useQuery } from "../_libs/react+tanstack__react-query.mjs";
import { n as useTranslation } from "../_libs/react-i18next.mjs";
import { n as Route } from "./router-BmtzaVus.mjs";
import { t as Button } from "./button-cGyFBX5Y.mjs";
import { n as Text, t as Heading } from "./typography-B8Fld1ns.mjs";
//#region node_modules/.nitro/vite/services/ssr/assets/app._resource-zyfbOBRT.js
var import_jsx_runtime = require_jsx_runtime();
var ApiError = class extends Error {
	status;
	code;
	traceId;
	details;
	constructor(status, failure, traceId) {
		super(failure.message);
		this.name = "ApiError";
		this.status = status;
		this.code = failure.code;
		this.traceId = traceId;
		this.details = failure.details;
	}
};
var apiBaseUrl = {
	"BASE_URL": "/",
	"DEV": false,
	"MODE": "production",
	"PROD": true,
	"SSR": true,
	"TSS_DEV_SERVER": "false",
	"TSS_DEV_SSR_STYLES_BASEPATH": "/",
	"TSS_DEV_SSR_STYLES_ENABLED": "true",
	"TSS_DISABLE_CSRF_MIDDLEWARE_WARNING": "false",
	"TSS_INLINE_CSS_ENABLED": "false",
	"TSS_ROUTER_BASEPATH": "",
	"TSS_SERVER_FN_BASE": "/_serverFn/"
}["VITE_API_BASE_URL"]?.replace(/\/$/, "") ?? "";
var REQUEST_TIMEOUT_MS = 15e3;
var csrfTokenPromise;
function buildUrl(path, query) {
	const params = new URLSearchParams();
	for (const [key, value] of Object.entries(query ?? {})) {
		if (value === void 0 || value === null || value === "") continue;
		params.set(key, String(value));
	}
	const search = params.toString();
	return `${apiBaseUrl}${path}${search ? `?${search}` : ""}`;
}
function isEnvelope(body) {
	if (!body || typeof body !== "object") return false;
	const value = body;
	return typeof value.success === "boolean" && typeof value.traceId === "string";
}
async function getCsrfToken() {
	csrfTokenPromise ??= fetch(`${apiBaseUrl}/api/security/csrf`, {
		credentials: "include",
		headers: { accept: "application/json" }
	}).then(async (response) => {
		const envelope = await response.json();
		if (!response.ok || !isEnvelope(envelope) || !envelope.success || !envelope.data?.token) throw new ApiError(response.status, {
			code: "csrf_initialization_failed",
			message: "The secure request token could not be created."
		}, isEnvelope(envelope) ? envelope.traceId : "unknown");
		return envelope.data.token;
	}).catch((error) => {
		csrfTokenPromise = void 0;
		throw error;
	});
	return csrfTokenPromise;
}
function createApiClient() {
	async function request(method, path, options = {}, envelopeRequired = true) {
		const controller = new AbortController();
		const abort = () => controller.abort(options.signal?.reason);
		const timeout = setTimeout(() => controller.abort(/* @__PURE__ */ new Error("Request timed out")), options.timeoutMs ?? REQUEST_TIMEOUT_MS);
		options.signal?.addEventListener("abort", abort, { once: true });
		const isFormData = options.body instanceof FormData;
		const headers = {
			accept: "application/json",
			...options.headers
		};
		if (options.body !== void 0 && !isFormData) headers["content-type"] = "application/json";
		if (method !== "GET") headers["X-CSRF-TOKEN"] = await getCsrfToken();
		try {
			const requestBody = options.body === void 0 ? void 0 : isFormData ? options.body : JSON.stringify(options.body);
			const init = {
				method,
				credentials: "include",
				headers,
				signal: controller.signal
			};
			if (requestBody !== void 0) init.body = requestBody;
			const response = await fetch(buildUrl(path, options.query), init);
			const body = response.status === 204 ? null : await response.json().catch(() => null);
			if (!envelopeRequired) {
				if (!response.ok) throw new ApiError(response.status, {
					code: "legacy_request_failed",
					message: "The legacy service request failed."
				}, response.headers.get("x-correlation-id") ?? "unknown");
				return body;
			}
			if (!isEnvelope(body)) throw new ApiError(response.status, {
				code: "invalid_response",
				message: "The server returned an invalid response."
			}, response.headers.get("x-correlation-id") ?? "unknown");
			if (!response.ok || !body.success || body.data === null) throw new ApiError(response.status, body.error ?? {
				code: "request_failed",
				message: "The request could not be completed."
			}, body.traceId);
			return body.data;
		} finally {
			clearTimeout(timeout);
			options.signal?.removeEventListener("abort", abort);
		}
	}
	return {
		get: (path, options) => request("GET", path, options),
		getLegacy: (path, options) => request("GET", path, options, false),
		post: (path, options) => request("POST", path, options),
		put: (path, options) => request("PUT", path, options),
		patch: (path, options) => request("PATCH", path, options),
		delete: (path, options) => request("DELETE", path, options)
	};
}
var apiClient = createApiClient();
/**
* Temporary anti-corruption boundary for the existing service. Legacy
* controllers return several response shapes; that inconsistency is handled
* once here and never leaks into screens. Remove the normaliser when the
* backend adopts the template ApiResponse<T> contract.
*/
async function getLegacyRecords(path) {
	const candidate = unwrapCollection(await apiClient.getLegacy(path));
	if (!Array.isArray(candidate)) throw new ApiError(502, {
		code: "legacy_response_shape",
		message: "The service did not return a collection."
	}, "legacy-boundary");
	return candidate.filter(isRecord);
}
function unwrapCollection(payload) {
	if (Array.isArray(payload)) return payload;
	if (!isRecord(payload)) return payload;
	const envelope = payload;
	for (const candidate of [
		envelope.data,
		envelope.items,
		envelope.results,
		envelope.value
	]) {
		if (Array.isArray(candidate)) return candidate;
		if (isRecord(candidate)) {
			const nested = unwrapCollection(candidate);
			if (Array.isArray(nested)) return nested;
		}
	}
	return payload;
}
function isRecord(value) {
	return typeof value === "object" && value !== null && !Array.isArray(value);
}
function ResourcePage({ resource }) {
	const { t } = useTranslation("registry");
	const query = useQuery({
		queryKey: ["registry", resource.key],
		queryFn: () => getLegacyRecords(resource.endpoint),
		enabled: Boolean(resource.endpoint)
	});
	const records = query.data ?? [];
	const firstRecord = records[0];
	const columns = firstRecord ? Object.keys(firstRecord).filter((key) => isReadable(firstRecord[key])).slice(0, 6) : [];
	return /* @__PURE__ */ (0, import_jsx_runtime.jsxs)("section", {
		"aria-labelledby": `${resource.key}-heading`,
		children: [/* @__PURE__ */ (0, import_jsx_runtime.jsxs)("div", {
			className: "flex flex-col gap-4 sm:flex-row sm:items-start sm:justify-between",
			children: [/* @__PURE__ */ (0, import_jsx_runtime.jsxs)("div", { children: [
				/* @__PURE__ */ (0, import_jsx_runtime.jsx)("p", {
					className: "text-eyebrow text-text-tertiary",
					children: t(`areas.${resource.area}`)
				}),
				/* @__PURE__ */ (0, import_jsx_runtime.jsx)(Heading, {
					level: 1,
					size: 4,
					id: `${resource.key}-heading`,
					className: "mt-2",
					children: t(`resources.${resource.key}.title`)
				}),
				/* @__PURE__ */ (0, import_jsx_runtime.jsx)(Text, {
					tone: "secondary",
					className: "mt-2 max-w-prose",
					children: t(`resources.${resource.key}.description`)
				})
			] }), /* @__PURE__ */ (0, import_jsx_runtime.jsxs)(Button, {
				variant: "secondary",
				onClick: () => query.refetch(),
				disabled: query.isFetching,
				children: [/* @__PURE__ */ (0, import_jsx_runtime.jsx)(RefreshCw, { className: `size-4 ${query.isFetching ? "animate-spin" : ""}` }), t("actions.refresh")]
			})]
		}), /* @__PURE__ */ (0, import_jsx_runtime.jsxs)("div", {
			className: "mt-8 overflow-hidden rounded-sm border border-border-subtle bg-surface-default",
			children: [
				!resource.endpoint && /* @__PURE__ */ (0, import_jsx_runtime.jsx)("div", {
					className: "px-6 py-14 sm:px-10",
					children: /* @__PURE__ */ (0, import_jsx_runtime.jsxs)("div", {
						className: "max-w-2xl",
						children: [
							/* @__PURE__ */ (0, import_jsx_runtime.jsx)("p", {
								className: "text-eyebrow text-text-tertiary",
								children: t("states.integrationEyebrow")
							}),
							/* @__PURE__ */ (0, import_jsx_runtime.jsx)("h2", {
								className: "mt-3 text-xl font-bold text-text-primary",
								children: t("states.integrationTitle")
							}),
							/* @__PURE__ */ (0, import_jsx_runtime.jsx)(Text, {
								tone: "secondary",
								className: "mt-3",
								children: t("states.integrationBody")
							}),
							/* @__PURE__ */ (0, import_jsx_runtime.jsx)("code", {
								className: "mt-5 block rounded-xs bg-surface-sunken p-4 font-mono text-xs text-text-secondary",
								children: `GET /api/frontend/${resource.key}`
							})
						]
					})
				}),
				query.isLoading && /* @__PURE__ */ (0, import_jsx_runtime.jsx)("div", {
					className: "space-y-3 p-6",
					"aria-label": t("states.loading"),
					children: [
						1,
						2,
						3,
						4
					].map((item) => /* @__PURE__ */ (0, import_jsx_runtime.jsx)("div", { className: "h-10 animate-pulse rounded-xs bg-surface-muted" }, item))
				}),
				query.isError && /* @__PURE__ */ (0, import_jsx_runtime.jsxs)("div", {
					className: "flex flex-col items-center px-6 py-16 text-center",
					children: [
						/* @__PURE__ */ (0, import_jsx_runtime.jsx)(CircleAlert, { className: "size-8 text-feedback-danger" }),
						/* @__PURE__ */ (0, import_jsx_runtime.jsx)("h2", {
							className: "mt-4 font-bold",
							children: t("states.errorTitle")
						}),
						/* @__PURE__ */ (0, import_jsx_runtime.jsx)(Text, {
							tone: "secondary",
							className: "mt-2 max-w-prose",
							children: t("states.errorBody")
						}),
						/* @__PURE__ */ (0, import_jsx_runtime.jsx)(Button, {
							className: "mt-5",
							onClick: () => query.refetch(),
							children: t("actions.tryAgain")
						})
					]
				}),
				query.isSuccess && records.length === 0 && /* @__PURE__ */ (0, import_jsx_runtime.jsxs)("div", {
					className: "px-6 py-16 text-center",
					children: [/* @__PURE__ */ (0, import_jsx_runtime.jsx)("h2", {
						className: "font-bold",
						children: t("states.emptyTitle")
					}), /* @__PURE__ */ (0, import_jsx_runtime.jsx)(Text, {
						tone: "secondary",
						className: "mt-2",
						children: t("states.emptyBody")
					})]
				}),
				query.isSuccess && records.length > 0 && /* @__PURE__ */ (0, import_jsx_runtime.jsx)("div", {
					className: "overflow-x-auto",
					children: /* @__PURE__ */ (0, import_jsx_runtime.jsxs)("table", {
						className: "w-full text-left text-sm",
						children: [/* @__PURE__ */ (0, import_jsx_runtime.jsx)("thead", {
							className: "bg-surface-subtle text-text-secondary",
							children: /* @__PURE__ */ (0, import_jsx_runtime.jsx)("tr", { children: columns.map((column) => /* @__PURE__ */ (0, import_jsx_runtime.jsx)("th", {
								className: "whitespace-nowrap px-4 py-3 font-semibold",
								children: humanize(column)
							}, column)) })
						}), /* @__PURE__ */ (0, import_jsx_runtime.jsx)("tbody", {
							className: "divide-y divide-border-subtle",
							children: records.map((record, index) => /* @__PURE__ */ (0, import_jsx_runtime.jsx)("tr", {
								className: "hover:bg-surface-subtle",
								children: columns.map((column) => /* @__PURE__ */ (0, import_jsx_runtime.jsx)("td", {
									className: "max-w-72 truncate px-4 py-3 text-text-primary",
									children: formatValue(record[column])
								}, column))
							}, String(record["id"] ?? record["Id"] ?? index)))
						})]
					})
				})
			]
		})]
	});
}
function isReadable(value) {
	return value == null || [
		"string",
		"number",
		"boolean"
	].includes(typeof value);
}
function humanize(value) {
	return value.replace(/([a-z])([A-Z])/g, "$1 $2").replaceAll("_", " ").replace(/^./, (letter) => letter.toUpperCase());
}
function formatValue(value) {
	if (value == null || value === "") return "—";
	if (typeof value === "boolean") return value ? "Da" : "Ne";
	return String(value);
}
function MigratedResourceRoute() {
	const { resource: slug } = Route.useParams();
	const resource = resourcesBySlug.get(slug);
	if (!resource) throw notFound();
	return /* @__PURE__ */ (0, import_jsx_runtime.jsx)(ResourcePage, { resource });
}
//#endregion
export { MigratedResourceRoute as component };
