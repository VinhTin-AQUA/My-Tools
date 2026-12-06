import { Component, signal } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';

import { SidebarMenuItem, sidebarMenuItems } from './sidebar.model';

@Component({
    selector: 'app-sidebar',
    imports: [RouterLink, RouterLinkActive],
    templateUrl: './sidebar.component.html',
})
export class SidebarComponent {
    protected readonly collapsed = signal(false);
    protected readonly menuItems: readonly SidebarMenuItem[] = sidebarMenuItems;

    protected toggle(): void {
        this.collapsed.update((collapsed) => !collapsed);
    }
}
