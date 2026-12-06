import { Component } from '@angular/core';

import { linuxInfo } from './system-info.data';
import { LinuxInfo } from './system-info.model';

@Component({
    selector: 'app-system-info',
    imports: [],
    templateUrl: './system-info.html',
    styleUrl: './system-info.css',
})
export class SystemInfo {
    protected readonly info: LinuxInfo = linuxInfo;
}
