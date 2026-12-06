import { Component, computed, signal } from '@angular/core';

import { ApplicationDetailDialogComponent } from './components/application-detail-dialog/application-detail-dialog.component';
import { ApplicationItemComponent } from './components/application-item/application-item.component';
import { ApplicationInfo } from './models/apps.model';

@Component({
    selector: 'app-apps',
    imports: [ApplicationItemComponent, ApplicationDetailDialogComponent],
    templateUrl: './apps.html',
    styleUrl: './apps.css',
})
export class Apps {
    protected readonly selected = signal<ApplicationInfo | null>(null);
    protected readonly query = signal('');
    protected readonly filteredApplications = signal<ApplicationInfo[]>([]);
    protected readonly applications = signal<ApplicationInfo[]>([]);

    ngOnInit() {
        this.applications.set([
            {
                Name: 'Firefox',
                PackageName: 'org.mozilla.firefox',
                Version: '129.0.2',
                Description: 'Fast, private and open-source web browser.',
                Publisher: 'Mozilla',
                PackageManager: 'flatpak',
                Architecture: 'x86_64',
                InstallDate: new Date('2025-08-14T09:12:00'),
                InstallLocation: '/var/lib/flatpak/app/org.mozilla.firefox',
                Size: 268435456,
                IsSystemPackage: false,
            },
            {
                Name: 'Visual Studio Code',
                PackageName: 'code',
                Version: '1.99.3',
                Description: 'Code editing. Redefined.',
                Publisher: 'Microsoft Corporation',
                PackageManager: 'deb',
                Architecture: 'amd64',
                InstallDate: new Date('2025-08-21T14:45:00'),
                InstallLocation: '/usr/share/code',
                Size: 372346880,
                IsSystemPackage: false,
            },
            {
                Name: 'GIMP',
                PackageName: 'gimp',
                Version: '3.0.4',
                Description: 'GNU Image Manipulation Program.',
                Publisher: 'The GIMP Team',
                PackageManager: 'apt',
                Architecture: 'amd64',
                InstallDate: new Date('2025-07-02T10:05:00'),
                InstallLocation: '/usr/lib/gimp',
                Size: 189267968,
                IsSystemPackage: false,
            },
            {
                Name: 'VLC media player',
                PackageName: 'vlc',
                Version: '3.0.21',
                Description: 'Multimedia player that plays most file formats.',
                Publisher: 'VideoLAN',
                PackageManager: 'snap',
                Architecture: 'amd64',
                InstallDate: new Date('2025-04-11T18:30:00'),
                InstallLocation: '/snap/vlc/3777',
                Size: 315621376,
                IsSystemPackage: false,
            },
            {
                Name: 'Docker Engine',
                PackageName: 'docker-ce',
                Version: '28.3.2',
                Description: 'Container runtime for building and running containers.',
                Publisher: 'Docker Inc.',
                PackageManager: 'apt',
                Architecture: 'amd64',
                InstallDate: new Date('2025-06-18T08:20:00'),
                InstallLocation: '/usr/libexec/docker',
                Size: 103809024,
                IsSystemPackage: false,
            },
            {
                Name: 'LibreOffice',
                PackageName: 'libreoffice',
                Version: '25.2.5',
                Description: 'Open-source office productivity suite.',
                Publisher: 'The Document Foundation',
                PackageManager: 'apt',
                Architecture: 'amd64',
                InstallDate: new Date('2025-07-27T11:00:00'),
                InstallLocation: '/usr/lib/libreoffice',
                Size: 644245094,
                IsSystemPackage: false,
            },
            {
                Name: 'Node.js',
                PackageName: 'nodejs',
                Version: '22.19.0',
                Description: 'JavaScript runtime built on the V8 engine.',
                Publisher: 'OpenJS Foundation',
                PackageManager: 'nvm',
                Architecture: 'x86_64',
                InstallDate: new Date('2025-05-30T16:10:00'),
                InstallLocation: '/home/user/.nvm/versions/node/v22.19.0',
                Size: 104857600,
                IsSystemPackage: false,
            },
            {
                Name: 'Spotify',
                PackageName: 'spotify-client',
                Version: '1.2.63',
                Description: 'Music and podcast streaming client.',
                Publisher: 'Spotify AB',
                PackageManager: 'flatpak',
                Architecture: 'amd64',
                InstallDate: new Date('2025-02-19T20:15:00'),
                InstallLocation: '/var/lib/flatpak/app/com.spotify.Client',
                Size: 220200960,
                IsSystemPackage: false,
            },
            {
                Name: 'systemd',
                PackageName: 'systemd',
                Version: '257.7',
                Description: 'System and service manager for Linux.',
                Publisher: 'systemd developers',
                PackageManager: 'apt',
                Architecture: 'amd64',
                InstallDate: new Date('2025-03-01T07:00:00'),
                InstallLocation: '/usr/lib/systemd',
                Size: 48234496,
                IsSystemPackage: true,
            },
            {
                Name: 'htop',
                PackageName: 'htop',
                Version: '3.4.1',
                Description: 'Interactive process viewer.',
                Publisher: 'Hisham Muhammad',
                PackageManager: 'apt',
                Architecture: 'amd64',
                InstallDate: new Date('2025-01-05T12:40:00'),
                InstallLocation: '/usr/bin/htop',
                Size: 208896,
                IsSystemPackage: false,
            },
            {
                Name: 'Local Build Tool',
                PackageName: 'local-build-tool',
                Version: null,
                Description: null,
                Publisher: null,
                PackageManager: 'binary',
                Architecture: null,
                InstallDate: null,
                InstallLocation: '/opt/local-build-tool',
                Size: null,
                IsSystemPackage: null,
            },
        ]);

        this.filteredApplications.set(this.applications())
    }

    protected updateQuery(event: Event): void {
        this.query.set((event.target as HTMLInputElement).value);
    }

    protected search(event: Event): void {
        event.preventDefault();
        this.selected.set(null);

        const query = this.query().trim().toLowerCase();

        if (!query) {
            this.filteredApplications.set(this.applications());
        }

        var r = this.applications().filter((application) =>
            [
                application.Name,
                application.PackageName,
                application.Publisher,
                application.PackageManager,
            ].some((value) => value?.toLowerCase().includes(query) ?? false),
        );
        this.filteredApplications.set(r);
    }

    protected select(application: ApplicationInfo): void {
        this.selected.set(application);
    }

    protected closeDetail(): void {
        this.selected.set(null);
    }
}
