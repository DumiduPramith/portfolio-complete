import { Component, inject } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { SideNavComponent } from './core/components/side-nav/side-nav.component';
import { ToolbarComponent } from './core/components/toolbar/toolbar.component';
import { AuthCheckService } from './shared/services/auth-check.service';
import { ErrorPageComponent } from './core/components/error-page/error-page.component';
import { ScreenSizeDirective } from './shared/directives/screen-size.directive';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [
    RouterOutlet,
    SideNavComponent,
    ToolbarComponent,
    ErrorPageComponent,
    ScreenSizeDirective,
  ],
  templateUrl: './app.component.html',
  styleUrl: './app.component.scss',
})
export class AppComponent {
  isLoggedIn = inject(AuthCheckService).isLoggedIn;
  navOpen = false;
}
