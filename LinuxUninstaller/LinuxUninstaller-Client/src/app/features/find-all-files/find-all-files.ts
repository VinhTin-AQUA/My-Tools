import { Component, signal } from '@angular/core';

import { WebUIResponse } from '../../core/webui.core';
import { WebuiService } from '../../services/webui-service';
import { FindAllFilesRequestDto, FindAllFilesResponse } from './models/find-all-files.model';

@Component({
    selector: 'app-find-all-files',
    imports: [],
    templateUrl: './find-all-files.html',
    styleUrl: './find-all-files.css',
})
export class FindAllFiles {
    protected readonly query = signal('');
    protected readonly files = signal<string[]>([]);
    protected readonly loading = signal(false);
    protected readonly error = signal<string | null>(null);
    protected readonly searched = signal(false);

    constructor(private webuiService: WebuiService) {}

    protected updateQuery(event: Event): void {
        this.query.set((event.target as HTMLInputElement).value);
    }

    protected async search(event: Event): Promise<void> {
        event.preventDefault();

        const keyword = this.query().trim();
        if (!keyword) {
            return;
        }

        this.loading.set(true);
        this.error.set(null);
        this.searched.set(true);

        try {
            const request: FindAllFilesRequestDto = { keyword };
            const response = await this.webuiService.callJson<WebUIResponse<FindAllFilesResponse>>(
                'FindAllFiles',
                request,
            );

            if (response.success === false) {
                this.files.set([]);
                this.error.set(response.description || 'Unable to find files.');
                return;
            }

            this.files.set(response.data ?? []);
        } catch {
            this.files.set([]);
            this.error.set('Unable to find files.');
        } finally {
            this.loading.set(false);
        }
    }
}
