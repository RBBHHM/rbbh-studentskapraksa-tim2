import { Link, Outlet, useRouterState } from "@tanstack/react-router";
import { Menu, X } from "lucide-react";
import { useState } from "react";
import { useTranslation } from "react-i18next";

import { RbiLogo } from "@/components/brand/rbi-logo";
import { Button } from "@/components/ui/button";
import { ThemeToggle } from "@/design-system/theme/theme-toggle";
import { registryResources } from "@/lib/registry/resources";

export function RegistryShell() {
  const { t } = useTranslation("registry");
  const pathname = useRouterState({ select: (state) => state.location.pathname });
  const [open, setOpen] = useState(false);

  return (
    <div className="min-h-screen bg-surface text-text-primary">
      <header className="glass-strong sticky top-0 z-40 border-b border-border-subtle">
        <div className="flex h-16 w-full items-center gap-4 px-4 lg:px-6">
          <Link
            to="/app"
            className="flex min-w-0 items-center gap-3"
            aria-label={t("shell.homeLabel")}
          >
            <RbiLogo className="h-9 w-auto" />
            <span className="hidden truncate border-l border-border-subtle pl-3 text-sm font-bold sm:block">
              {t("shell.product")}
            </span>
          </Link>
          <div className="ml-auto flex items-center gap-2">
            <ThemeToggle />
            <Button
              variant="ghost"
              size="icon"
              className="lg:hidden"
              onClick={() => setOpen((value) => !value)}
              aria-label={t("shell.menu")}
            >
              {open ? <X /> : <Menu />}
            </Button>
          </div>
        </div>
      </header>

      <div className="grid w-full lg:grid-cols-[17rem_minmax(0,1fr)]">
        <aside
          className={`${open ? "block" : "hidden"} border-r border-border-subtle bg-surface-subtle p-4 lg:block lg:min-h-[calc(100vh-4rem)]`}
        >
          {(["testing", "administration"] as const).map((area) => (
            <div key={area} className="mb-6">
              <p className="px-3 text-eyebrow text-text-tertiary">{t(`areas.${area}`)}</p>
              <nav className="mt-2 space-y-1" aria-label={t(`areas.${area}`)}>
                {registryResources
                  .filter((item) => item.area === area)
                  .map((item) => {
                    const active =
                      item.path === "/app"
                        ? pathname === item.path
                        : pathname.startsWith(item.path);
                    return (
                      <Link
                        key={item.key}
                        to={item.path}
                        onClick={() => setOpen(false)}
                        className={`flex min-h-11 items-center gap-3 rounded-sm px-3 py-2 text-sm font-medium transition-colors ${active ? "bg-surface-brand text-text-on-brand" : "text-text-secondary hover:bg-surface-muted hover:text-text-primary"}`}
                      >
                        <item.icon className="size-4 shrink-0" aria-hidden="true" />
                        {t(`resources.${item.key}.title` as never)}
                      </Link>
                    );
                  })}
              </nav>
            </div>
          ))}
        </aside>
        <main id="main-content" className="min-w-0 px-4 py-8 lg:px-10 lg:py-10">
          <Outlet />
        </main>
      </div>
    </div>
  );
}
