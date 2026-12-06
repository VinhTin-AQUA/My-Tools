export type SidebarMenuItemIcon =
    'apps' | 'package-managers' | 'find-all-files' | 'system-info' | 'about';

export interface SidebarMenuItem {
    readonly label: string;
    readonly path: string;
    readonly icon: SidebarMenuItemIcon;
}

export const sidebarMenuItems: readonly SidebarMenuItem[] = [
    { label: 'Apps', path: 'apps', icon: 'apps' },
    { label: 'Package Managers', path: 'package-managers', icon: 'package-managers' },
    { label: 'Find All Files', path: 'find-all-files', icon: 'find-all-files' },
    { label: 'System Info', path: 'system-info', icon: 'system-info' },
    { label: 'About', path: 'about', icon: 'about' },
];
