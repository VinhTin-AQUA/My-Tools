import { Component, signal } from '@angular/core';

import { WebUIResponse } from '../../core/webui.core';
import { WebuiService } from '../../services/webui-service';
import { DetectPackageManagersResponse } from './models/package-managers.model';

@Component({
    selector: 'app-package-managers',
    imports: [],
    templateUrl: './package-managers.html',
    styleUrl: './package-managers.css',
})
export class PackageManagers {
    protected readonly packageManagers = signal<string[]>([]);
    protected readonly loading = signal(false);

    constructor(private webuiService: WebuiService) {}

    async ngOnInit(): Promise<void> {
        await this.detect();
    }

    private async detect(): Promise<void> {
        this.loading.set(true);

        try {
            const response = await this.webuiService.callJson<
                WebUIResponse<DetectPackageManagersResponse>
            >('Detect', {});
            this.packageManagers.set(response.data ?? []);
        } catch {
            this.packageManagers.set([]);
        } finally {
            this.loading.set(false);
        }
    }
}
