import { Component, input, output } from '@angular/core';

@Component({
    selector: 'app-find-result-dialog',
    imports: [],
    templateUrl: './find-result-dialog.component.html',
    host: {
        '(document:keydown.escape)': 'closeDialog()',
    },
})
export class FindResultDialogComponent {
    readonly title = input.required<string>();
    readonly applicationName = input.required<string>();
    readonly values = input<string[]>([]);
    readonly loading = input(false);
    readonly error = input<string | null>(null);
    readonly close = output<void>();

    closeDialog(): void {
        this.close.emit();
    }
}
