import { DatePipe } from '@angular/common';
import { Component, input } from '@angular/core';

import { ApplicationInfo } from '../../models/apps.model';

@Component({
    selector: 'app-application-detail',
    imports: [DatePipe],
    templateUrl: './application-detail.component.html',
})
export class ApplicationDetailComponent {
    readonly application = input.required<ApplicationInfo>();

    protected text(value: string | null | undefined): string {
        return value ? value : '—';
    }

    protected bool(value: boolean | null | undefined): string {
        if (value === null || value === undefined) {
            return '—';
        }

        return value ? 'Yes' : 'No';
    }

    protected formatSize(size: number | null | undefined): string {
        if (size === null || size === undefined) {
            return '—';
        }

        const units = ['B', 'KB', 'MB', 'GB', 'TB'];
        let value = size;
        let unitIndex = 0;

        while (value >= 1024 && unitIndex < units.length - 1) {
            value /= 1024;
            unitIndex += 1;
        }

        return `${value.toFixed(unitIndex === 0 ? 0 : 1)} ${units[unitIndex]}`;
    }
}
