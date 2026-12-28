import { Component, EventEmitter, inject, Output } from '@angular/core';
import { AuthCheckService } from '../../../shared/services/auth-check.service';

@Component({
  selector: 'app-toolbar',
  standalone: true,
  imports: [],
  templateUrl: './toolbar.component.html',
  styleUrl: './toolbar.component.scss',
})
export class ToolbarComponent {
  auth = inject(AuthCheckService);
  @Output() toggleNav = new EventEmitter<void>();
}
