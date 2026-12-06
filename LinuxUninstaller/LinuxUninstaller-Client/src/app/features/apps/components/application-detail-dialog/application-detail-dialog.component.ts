import { Component, input, output } from '@angular/core';

import { ApplicationInfo } from '../../models/apps.model';
import { ApplicationDetailComponent } from '../application-detail/application-detail.component';

@Component({
    selector: 'app-application-detail-dialog',
    imports: [ApplicationDetailComponent],
    templateUrl: './application-detail-dialog.component.html',
    host: {
        '(document:keydown.escape)': 'closeDialog()',
    },
})
export class ApplicationDetailDialogComponent {
    readonly application = input.required<ApplicationInfo>();
    readonly close = output<void>();

    closeDialog(): void {
        this.close.emit();
    }
}
