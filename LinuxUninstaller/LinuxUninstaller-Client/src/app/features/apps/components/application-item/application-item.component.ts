import { Component, input, output, signal } from '@angular/core';

import { ApplicationInfo } from '../../models/apps.model';

@Component({
    selector: 'app-application-item',
    imports: [],
    templateUrl: './application-item.component.html',
})
export class ApplicationItemComponent {
    readonly application = input.required<ApplicationInfo>();
    readonly selected = input(false);
    readonly select = output<ApplicationInfo>();

    protected readonly menuOpen = signal(false);

    protected selectApplication(): void {
        this.select.emit(this.application());
    }

    protected toggleMenu(): void {
        this.menuOpen.update((open) => !open);
    }

    protected closeMenu(): void {
        this.menuOpen.set(false);
    }

    protected copyPackageName(): void {
        void navigator.clipboard?.writeText(this.application().PackageName);
        this.closeMenu();
    }

    protected uninstall(): void {
        // TODO: implement.
    }

    protected findExecutable(): void {
        // TODO: implement.
    }

    protected findUserFiles(): void {
        // TODO: implement.
    }

    protected findServices(): void {
        // TODO: implement.
    }

    protected clearCache(): void {
        // TODO: implement.
    }

    protected clearTemp(): void {
        // TODO: implement.
    }

    protected clearAllData(): void {
        // TODO: implement.
    }
}
