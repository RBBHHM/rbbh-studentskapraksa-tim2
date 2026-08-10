import { S as BookOpen, _ as FileCodeCorner, a as ShieldCheck, b as CalendarClock, f as KeyRound, g as FolderKanban, h as Gauge, m as History, n as Users, o as Settings, p as Import, r as TestTubeDiagonal, v as FileClock, x as Boxes } from "../_libs/lucide-react.mjs";
import { n as clsx } from "../_libs/class-variance-authority+clsx.mjs";
import { t as twMerge } from "../_libs/tailwind-merge.mjs";
//#region node_modules/.nitro/vite/services/ssr/assets/resources-DlfKlpc6.js
function cn(...inputs) {
	return twMerge(clsx(inputs));
}
var registryResources = [
	{
		key: "dashboard",
		path: "/app",
		icon: Gauge,
		area: "testing"
	},
	{
		key: "scenarios",
		path: "/app/scenarios",
		icon: TestTubeDiagonal,
		area: "testing"
	},
	{
		key: "groups",
		path: "/app/groups",
		icon: Boxes,
		area: "testing"
	},
	{
		key: "projects",
		path: "/app/projects",
		icon: FolderKanban,
		area: "testing"
	},
	{
		key: "generator",
		path: "/app/generator",
		icon: FileCodeCorner,
		area: "testing"
	},
	{
		key: "apiImport",
		path: "/app/api-import",
		icon: Import,
		area: "testing"
	},
	{
		key: "schedules",
		path: "/app/schedules",
		icon: CalendarClock,
		area: "testing"
	},
	{
		key: "history",
		path: "/app/history",
		icon: History,
		area: "testing"
	},
	{
		key: "users",
		path: "/app/users",
		icon: Users,
		area: "administration"
	},
	{
		key: "roles",
		path: "/app/roles",
		icon: ShieldCheck,
		area: "administration"
	},
	{
		key: "apiKeys",
		path: "/app/api-keys",
		icon: KeyRound,
		area: "administration"
	},
	{
		key: "codeLists",
		path: "/app/code-lists",
		icon: BookOpen,
		area: "administration"
	},
	{
		key: "audit",
		path: "/app/audit",
		icon: FileClock,
		area: "administration"
	},
	{
		key: "settings",
		path: "/app/settings",
		icon: Settings,
		area: "administration"
	}
];
var resourcesBySlug = new Map(registryResources.filter((resource) => resource.path !== "/app").map((resource) => [resource.path.split("/").at(-1), resource]));
//#endregion
export { registryResources as n, resourcesBySlug as r, cn as t };
