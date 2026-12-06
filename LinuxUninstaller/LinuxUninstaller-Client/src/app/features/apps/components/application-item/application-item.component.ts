import { Component, input, output, signal } from '@angular/core';

import { FindResultDialogComponent } from '../find-result-dialog/find-result-dialog.component';
import {
    ApplicationInfo,
    ApplicationRequestDto,
    FindExecutableResponse,
    FindPathsResponse,
} from '../../models/apps.model';
import { WebUIResponse } from '../../../../core/webui.core';
import { WebuiService } from '../../../../services/webui-service';

@Component({
    selector: 'app-application-item',
    imports: [FindResultDialogComponent],
    templateUrl: './application-item.component.html',
})
export class ApplicationItemComponent {
    readonly application = input.required<ApplicationInfo>();
    readonly selected = input(false);
    readonly select = output<ApplicationInfo>();

    protected readonly menuOpen = signal(false);
    protected readonly menuPosition = signal({ top: 0, left: 0 });
    protected readonly findOpen = signal(false);
    protected readonly findTitle = signal('');
    protected readonly findLoading = signal(false);
    protected readonly findResults = signal<string[]>([]);
    protected readonly findError = signal<string | null>(null);

    constructor(private webuiService: WebuiService) {}

    protected selectApplication(): void {
        this.select.emit(this.application());
    }

    protected toggleMenu(event: MouseEvent): void {
        if (this.menuOpen()) {
            this.closeMenu();
            return;
        }

        const trigger = event.currentTarget as HTMLElement;
        const rect = trigger.getBoundingClientRect();

        const menuWidth = 192;
        const menuHeight = 336;
        const gap = 4;
        const margin = 8;

        const left = Math.min(
            Math.max(rect.right - menuWidth, margin),
            window.innerWidth - menuWidth - margin,
        );

        const openAbove =
            rect.bottom + gap + menuHeight > window.innerHeight &&
            rect.top - gap - menuHeight > margin;
        const top = openAbove ? rect.top - gap - menuHeight : rect.bottom + gap;

        this.menuPosition.set({
            top: Math.max(margin, Math.min(top, window.innerHeight - menuHeight - margin)),
            left,
        });
        this.menuOpen.set(true);
    }

    protected closeMenu(): void {
        this.menuOpen.set(false);
    }

    protected copyPackageName(): void {
        void navigator.clipboard?.writeText(this.application().packageName);
        this.closeMenu();
    }

    protected findExecutable(): void {
        void this.runFind<FindExecutableResponse>('FindExecutable', 'Executable', (data) =>
            data ? [data] : [],
        );
    }

    protected findUserFiles(): void {
        void this.runFind<FindPathsResponse>('FindUserFiles', 'User files', (data) => data ?? []);
    }

    protected findServices(): void {
        void this.runFind<FindPathsResponse>('FindServices', 'Services', (data) => data ?? []);
    }

    protected findRemainingFiles(): void {
        void this.runFind<FindPathsResponse>(
            'FindRemainingFiles',
            'Remaining files',
            (data) => data ?? [],
        );
    }

    protected closeFind(): void {
        this.findOpen.set(false);
    }

    protected uninstall(): void {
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

    private async runFind<T>(
        functionName: string,
        title: string,
        toValues: (data: T | undefined) => string[],
    ): Promise<void> {
        this.closeMenu();
        this.findTitle.set(title);
        this.findResults.set([]);
        this.findError.set(null);
        this.findLoading.set(true);
        this.findOpen.set(true);

        try {
            const request: ApplicationRequestDto = {
                appName: this.application().name,
            };
            const response = await this.webuiService.callJson<WebUIResponse<T>>(
                functionName,
                request,
            );

            if (response.success === false) {
                this.findError.set(response.description || 'Unable to load results.');
                return;
            }

            this.findResults.set(toValues(response.data));
        } catch {
            this.findError.set('Unable to load results.');
        } finally {
            this.findLoading.set(false);
        }
    }
}
