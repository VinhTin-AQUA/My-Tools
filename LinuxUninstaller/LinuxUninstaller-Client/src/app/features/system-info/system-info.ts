import { Component, signal } from '@angular/core';

import { WebUIResponse } from '../../core/webui.core';
import { WebuiService } from '../../services/webui-service';
import { LinuxInfo } from './models/system-info.model';

@Component({
    selector: 'app-system-info',
    imports: [],
    templateUrl: './system-info.html',
    styleUrl: './system-info.css',
})
export class SystemInfo {
    protected readonly info = signal<LinuxInfo | null>(null);
    protected readonly loading = signal(false);

    constructor(private webuiService: WebuiService) {}

    async ngOnInit(): Promise<void> {
        await this.loadOperatingSystem();
    }

    private async loadOperatingSystem(): Promise<void> {
        this.loading.set(true);

        try {
            const response = await this.webuiService.callJson<WebUIResponse<LinuxInfo>>(
                'GetOperatingSystem',
                {},
            );

            this.info.set(response.data ?? null);
        } catch {
            this.info.set(null);
        } finally {
            this.loading.set(false);
        }
    }
}
