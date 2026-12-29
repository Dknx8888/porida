import { Moon, Sun, ArrowRightArrowLeft, Bookmark, ChartColumn, ChartLineArrowUp, LogoGithub, Gear } from "@gravity-ui/icons"
import { Link, Switch, Tooltip } from "@heroui/react"
import { useTheme } from "next-themes";
import { useEffect, useState } from "react";
import Image from "next/image";

const upcomingFeatures = [
    { label: "Watchlist", icon: Bookmark },
    { label: "Market Overview", icon: ChartLineArrowUp },
    { label: "Portfolio Comparison", icon: ChartColumn },
    { label: "Transactions", icon: ArrowRightArrowLeft },
    { label: "Settings", icon: Gear }
];

export function Sidebar() {

    const { resolvedTheme, setTheme } = useTheme();
    const [mounted, setMounted] = useState(false);
    
    // The browser schedules the mount to run once, after the current JS finishes
    useEffect(() => {
        const timer = window.setTimeout(() => {
            setMounted(true);
        }, 0);

        // If the sidebar is removed while callback is still pending, React calls this cleanup function and cancels it. Has no effect otherwise.
        return () => window.clearTimeout(timer);
    }, []);
    
    return (
        <aside
            className={`flex overflow-hidden shrink-0 bg-surface text-surface-foreground border-r border-separator w-16`}>
                
            <div className="w-full shrink-0 flex flex-col overflow-y-auto bg-surface-secondary">

                <Link href="/" aria-label="Go to homepage" className="flex h-18 w-full shrink-0 items-center justify-center">
                    <Image
                        src="/logoipsum-381.svg"
                        alt="PoRiDa"
                        width={40}
                        height={40}
                        className="object-contain"
                    />
                </Link>

                <div aria-hidden="true" className="mx-auto h-px w-10 shrink-0 bg-foreground/15" />

                <div className="flex flex-1 flex-col items-center gap-2 py-3">
                    {upcomingFeatures.map(({ label, icon: Icon }) => (
                        <Tooltip key={label} delay={200}>
                            <Tooltip.Trigger
                                aria-label={label}
                                aria-disabled="true"
                                className="flex size-10 cursor-default items-center justify-center rounded-xl text-muted transition-colors hover:bg-default focus-visible:outline-2 focus-visible:outline-accent"
                            >
                                <Icon aria-hidden="true" className="size-6" />
                            </Tooltip.Trigger>
                            <Tooltip.Content placement="right" offset={10}>
                                {label} · Coming soon
                            </Tooltip.Content>
                        </Tooltip>
                    ))}
                </div>

                <Tooltip delay={200}>
                    <Link
                        href="https://github.com/Dknx8888/porida"
                        target="_blank"
                        rel="noopener noreferrer"
                        aria-label="PoRiDa on GitHub (opens in a new tab)"
                        className="mx-auto flex size-10 shrink-0 items-center justify-center rounded-xl text-foreground transition-colors hover:bg-default"
                    >
                        <LogoGithub aria-hidden="true" className="size-6" />
                    </Link>
                    <Tooltip.Content placement="right" offset={10}>
                        PoRiDa on GitHub
                    </Tooltip.Content>
                </Tooltip>

                {/*Theme Button*/}
                <div className="p-2 flex items-center justify-center">
                    {mounted && (
                        <Switch
                            isSelected={resolvedTheme === "light"}
                            aria-label="Theme switcher"
                            size="lg"
                            onChange={(selected) => {
                                setTheme(selected ? "light" : "dark");
                            }}
                        >
                            {({ isSelected }) => (
                                <Switch.Content>
                                    <Switch.Control className="bg-zinc-300 dark:bg-zinc-600">
                                        <Switch.Thumb>
                                            <Switch.Icon>
                                                {isSelected ? 
                                                    <Sun className="size-3 opacity-100" /> :
                                                    <Moon className="size-3 opacity-70" />
                                                }
                                            </Switch.Icon>
                                        </Switch.Thumb>
                                    </Switch.Control>
                                </Switch.Content>
                            )}
                        </Switch>
                    )}
                </div>

            </div>
        </aside>
    );
}