import { r as __toESM } from "../_runtime.mjs";
import { n as require_react } from "../_libs/@radix-ui/react-compose-refs+[...].mjs";
import { c as Moon, i as Sun, l as Menu, t as X } from "../_libs/lucide-react.mjs";
import { n as registryResources, t as cn } from "./resources-DlfKlpc6.mjs";
import { a as useRouterState, c as Outlet, f as Link } from "../_libs/@tanstack/react-router+[...].mjs";
import { r as require_jsx_runtime } from "../_libs/react+tanstack__react-query.mjs";
import { n as useTranslation } from "../_libs/react-i18next.mjs";
import { r as ThemeContext } from "./router-BmtzaVus.mjs";
import { t as Button } from "./button-cGyFBX5Y.mjs";
//#region node_modules/.nitro/vite/services/ssr/assets/app-CcTOuODr.js
var import_react = /* @__PURE__ */ __toESM(require_react());
var import_jsx_runtime = require_jsx_runtime();
/** Access the current theme, its resolved value, and the setter. */
function useTheme() {
	const context = (0, import_react.useContext)(ThemeContext);
	if (!context) throw new Error("useTheme must be used within a ThemeProvider");
	return context;
}
var options = [{
	value: "light",
	icon: Sun,
	labelKey: "theme.light"
}, {
	value: "dark",
	icon: Moon,
	labelKey: "theme.dark"
}];
/**
* Segmented light/dark theme control. Each
* option is a labelled, keyboard-reachable button; the active one carries
* `aria-pressed` so the current theme is never conveyed by colour alone.
*/
function ThemeToggle({ className }) {
	const { resolvedTheme, setTheme } = useTheme();
	const { t } = useTranslation("common");
	return /* @__PURE__ */ (0, import_jsx_runtime.jsx)("div", {
		role: "group",
		"aria-label": t("theme.switcherAria"),
		className: cn("flex shrink-0 items-center gap-0.5 rounded-sm border border-border-subtle p-0.5", className),
		children: options.map(({ value, icon: Icon, labelKey }) => {
			const active = resolvedTheme === value;
			return /* @__PURE__ */ (0, import_jsx_runtime.jsx)("button", {
				type: "button",
				"aria-pressed": active,
				"aria-label": t(labelKey),
				title: t(labelKey),
				onClick: () => setTheme(value),
				className: cn("flex size-8 items-center justify-center rounded-xs transition-colors duration-150 ease-standard", "focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-[color:var(--focus-ring-color)]", active ? "bg-surface-brand text-text-on-brand" : "text-text-tertiary hover:bg-surface-muted hover:text-text-primary"),
				children: /* @__PURE__ */ (0, import_jsx_runtime.jsx)(Icon, {
					"aria-hidden": "true",
					className: "size-4"
				})
			}, value);
		})
	});
}
var assetUrl = (filename) => `/assets/logos/${filename}`;
/**
* Intrinsic aspect ratios of the shipped artwork. Declaring width and height on
* every `<img>` reserves layout space and prevents shift while the asset loads.
*/
var SQUARED_LOCKUP = {
	width: 1400,
	height: 415
};
var PRIMARY_LOCKUP = {
	width: 1400,
	height: 410
};
var BANK_LOCKUP = {
	width: 1200,
	height: 302
};
var BANK_MARK = {
	width: 385,
	height: 385
};
var rbiLogoAssets = {
	colour: {
		url: assetUrl("rbi-logo-col-pos.png"),
		...SQUARED_LOCKUP,
		approvedOn: "White and warm grey surfaces",
		officialName: "RBI-Logo-Bank international Make it happen-St-Squared-Col-Pos-RGB"
	},
	colourInverse: {
		url: assetUrl("rbi-logo-col-neg.png"),
		...SQUARED_LOCKUP,
		approvedOn: "Off-black and photographic surfaces",
		officialName: "RBI-Logo-Bank international Make it happen-St-Squared-Col-Neg-RGB"
	},
	mono: {
		url: assetUrl("rbi-logo-mono-pos.png"),
		...PRIMARY_LOCKUP,
		approvedOn: "Single-colour reproduction on light surfaces",
		officialName: "RBI-Logo-Bank international Make it happen-St-Mono-Pos-RGB"
	},
	monoInverse: {
		url: assetUrl("rbi-logo-mono-neg.png"),
		...PRIMARY_LOCKUP,
		approvedOn: "Single-colour reproduction on off-black or yellow surfaces",
		officialName: "RBI-Logo-Bank international Make it happen-St-Mono-Neg-RGB"
	},
	yellowInverse: {
		url: assetUrl("rbi-logo-yellow-neg.png"),
		...PRIMARY_LOCKUP,
		approvedOn: "Off-black surfaces only",
		officialName: "RBI-Logo-Bank international Make it happen-St-Yell-Neg-RGB"
	},
	bankMono: {
		url: assetUrl("rbi-bank-mono-pos.png"),
		...BANK_LOCKUP,
		approvedOn: "White and warm grey surfaces",
		officialName: "RBI-Logo-Bank-St-Mono-Pos-RGB"
	},
	bankYellowInverse: {
		url: assetUrl("rbi-bank-yellow-neg.png"),
		...BANK_LOCKUP,
		approvedOn: "Off-black surfaces only",
		officialName: "RBI-Logo-Bank-St-Yell-Neg-RGB"
	},
	bankMark: {
		url: assetUrl("rbi-bank-squared-col.png"),
		...BANK_MARK,
		approvedOn: "Any surface — the squared mark carries its own yellow field",
		officialName: "RBI-Logo-Bank-St-Squared-Col-Neg-RGB"
	}
};
/** Optical sizes, not raw pixel heights — the lock-up keeps its aspect ratio. */
var heightClass = {
	xs: "h-5",
	sm: "h-6",
	md: "h-9",
	lg: "h-12",
	xl: "h-16"
};
/** Accessible names per lock-up family, so alt text always matches the artwork. */
var altText = {
	colour: "Raiffeisen Bank International — Make it happen",
	colourInverse: "Raiffeisen Bank International — Make it happen",
	mono: "Raiffeisen Bank International — Make it happen",
	monoInverse: "Raiffeisen Bank International — Make it happen",
	yellowInverse: "Raiffeisen Bank International — Make it happen",
	bankMono: "Raiffeisen Bank",
	bankYellowInverse: "Raiffeisen Bank",
	bankMark: "Raiffeisen Bank"
};
/**
* Renders the official RBI "Make it happen" lock-up.
*
* The artwork is a supplied brand asset served as an image. It is deliberately
* not reproduced as inline SVG paths or as text, and the component exposes no
* colour props: the only way to change its appearance is to choose a different
* approved variant.
*/
function RbiLogo({ variant = "colour", size = "md", decorative = false, className, ...props }) {
	const asset = rbiLogoAssets[variant];
	return /* @__PURE__ */ (0, import_jsx_runtime.jsx)("img", {
		src: asset.url,
		width: asset.width,
		height: asset.height,
		alt: decorative ? "" : altText[variant],
		"aria-hidden": decorative || void 0,
		className: cn("w-auto object-contain", heightClass[size], className),
		...props
	});
}
function RegistryShell() {
	const { t } = useTranslation("registry");
	const pathname = useRouterState({ select: (state) => state.location.pathname });
	const [open, setOpen] = (0, import_react.useState)(false);
	return /* @__PURE__ */ (0, import_jsx_runtime.jsxs)("div", {
		className: "min-h-screen bg-surface text-text-primary",
		children: [/* @__PURE__ */ (0, import_jsx_runtime.jsx)("header", {
			className: "glass-strong sticky top-0 z-40 border-b border-border-subtle",
			children: /* @__PURE__ */ (0, import_jsx_runtime.jsxs)("div", {
				className: "flex h-16 w-full items-center gap-4 px-4 lg:px-6",
				children: [/* @__PURE__ */ (0, import_jsx_runtime.jsxs)(Link, {
					to: "/app",
					className: "flex min-w-0 items-center gap-3",
					"aria-label": t("shell.homeLabel"),
					children: [/* @__PURE__ */ (0, import_jsx_runtime.jsx)(RbiLogo, { className: "h-9 w-auto" }), /* @__PURE__ */ (0, import_jsx_runtime.jsx)("span", {
						className: "hidden truncate border-l border-border-subtle pl-3 text-sm font-bold sm:block",
						children: t("shell.product")
					})]
				}), /* @__PURE__ */ (0, import_jsx_runtime.jsxs)("div", {
					className: "ml-auto flex items-center gap-2",
					children: [/* @__PURE__ */ (0, import_jsx_runtime.jsx)(ThemeToggle, {}), /* @__PURE__ */ (0, import_jsx_runtime.jsx)(Button, {
						variant: "ghost",
						size: "icon",
						className: "lg:hidden",
						onClick: () => setOpen((value) => !value),
						"aria-label": t("shell.menu"),
						children: open ? /* @__PURE__ */ (0, import_jsx_runtime.jsx)(X, {}) : /* @__PURE__ */ (0, import_jsx_runtime.jsx)(Menu, {})
					})]
				})]
			})
		}), /* @__PURE__ */ (0, import_jsx_runtime.jsxs)("div", {
			className: "grid w-full lg:grid-cols-[17rem_minmax(0,1fr)]",
			children: [/* @__PURE__ */ (0, import_jsx_runtime.jsx)("aside", {
				className: `${open ? "block" : "hidden"} border-r border-border-subtle bg-surface-subtle p-4 lg:block lg:min-h-[calc(100vh-4rem)]`,
				children: ["testing", "administration"].map((area) => /* @__PURE__ */ (0, import_jsx_runtime.jsxs)("div", {
					className: "mb-6",
					children: [/* @__PURE__ */ (0, import_jsx_runtime.jsx)("p", {
						className: "px-3 text-eyebrow text-text-tertiary",
						children: t(`areas.${area}`)
					}), /* @__PURE__ */ (0, import_jsx_runtime.jsx)("nav", {
						className: "mt-2 space-y-1",
						"aria-label": t(`areas.${area}`),
						children: registryResources.filter((item) => item.area === area).map((item) => {
							const active = item.path === "/app" ? pathname === item.path : pathname.startsWith(item.path);
							return /* @__PURE__ */ (0, import_jsx_runtime.jsxs)(Link, {
								to: item.path,
								onClick: () => setOpen(false),
								className: `flex min-h-11 items-center gap-3 rounded-sm px-3 py-2 text-sm font-medium transition-colors ${active ? "bg-surface-brand text-text-on-brand" : "text-text-secondary hover:bg-surface-muted hover:text-text-primary"}`,
								children: [/* @__PURE__ */ (0, import_jsx_runtime.jsx)(item.icon, {
									className: "size-4 shrink-0",
									"aria-hidden": "true"
								}), t(`resources.${item.key}.title`)]
							}, item.key);
						})
					})]
				}, area))
			}), /* @__PURE__ */ (0, import_jsx_runtime.jsx)("main", {
				id: "main-content",
				className: "min-w-0 px-4 py-8 lg:px-10 lg:py-10",
				children: /* @__PURE__ */ (0, import_jsx_runtime.jsx)(Outlet, {})
			})]
		})]
	});
}
var SplitComponent = RegistryShell;
//#endregion
export { SplitComponent as component };
