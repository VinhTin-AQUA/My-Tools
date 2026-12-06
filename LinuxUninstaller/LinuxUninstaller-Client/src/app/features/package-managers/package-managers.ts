import { Component } from '@angular/core';

@Component({
    selector: 'app-package-managers',
    imports: [],
    templateUrl: './package-managers.html',
    styleUrl: './package-managers.css',
})
export class PackageManagers {
    protected readonly packageManagers: readonly string[] = ['apt', 'flatpak', 'snap'];
}
