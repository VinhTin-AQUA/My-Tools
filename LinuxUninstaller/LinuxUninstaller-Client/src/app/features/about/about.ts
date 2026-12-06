import { Component } from '@angular/core';

import { projectRepository } from './about.data';
import { RepositoryLink } from './about.model';

@Component({
    selector: 'app-about',
    imports: [],
    templateUrl: './about.html',
    styleUrl: './about.css',
})
export class About {
    protected readonly repository: RepositoryLink = projectRepository;
}
