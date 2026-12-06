import { Component, signal } from '@angular/core';

import { ApplicationDetailDialogComponent } from './components/application-detail-dialog/application-detail-dialog.component';
import { ApplicationItemComponent } from './components/application-item/application-item.component';
import { ApplicationInfo, ApplicationRequestDto } from './models/apps.model';
import { WebuiService } from '../../services/webui-service';
import { WebUIResponse } from '../../core/webui.core';

@Component({
    selector: 'app-apps',
    imports: [ApplicationItemComponent, ApplicationDetailDialogComponent],
    templateUrl: './apps.html',
    styleUrl: './apps.css',
})
export class Apps {
    protected readonly selected = signal<ApplicationInfo | null>(null);
    protected readonly query = signal('');
    protected readonly applications = signal<ApplicationInfo[]>([]);
    protected readonly loading = signal(false);

    constructor(private webuiService: WebuiService) {}

    async ngOnInit() {
        await this.searchApps('');
    }

    private async searchApps(appName: string | null = null) {
        this.loading.set(true);

        try {
            const request: ApplicationRequestDto = {
                appName: appName,
            };
            const res = await this.webuiService.callJson<WebUIResponse<ApplicationInfo[]>>(
                'SearchApps',
                request,
            );
            this.applications.set(res.data ?? []);
        } finally {
            this.loading.set(false);
        }
    }

    protected updateQuery(event: Event): void {
        this.query.set((event.target as HTMLInputElement).value);
    }

    protected async search(event: Event) {
        event.preventDefault();
        this.selected.set(null);
        const query = this.query().trim().toLowerCase();
        await this.searchApps(query);
    }

    protected select(application: ApplicationInfo): void {
        this.selected.set(application);
    }

    protected closeDetail(): void {
        this.selected.set(null);
    }
}
