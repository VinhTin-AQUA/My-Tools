import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';

import { SidebarComponent } from './components/sidebar/sidebar.component';

@Component({
    selector: 'app-main',
    imports: [RouterOutlet, SidebarComponent],
    templateUrl: './main.html',
    styleUrl: './main.css',
})
export class Main {}
