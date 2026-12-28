import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { SignUpService } from '../../services/sign-up.service';
import { ToastServiceService } from '../../../shared/services/toast-service.service';

@Component({
  selector: 'app-sign-up',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './sign-up.component.html',
  styleUrl: './sign-up.component.scss',
})
export class SignUpComponent {
  private signUpService = inject(SignUpService);
  private router = inject(Router);
  private toastService = inject(ToastServiceService);

  data = { username: '', email: '', password: '' };
  errorMessage = '';

  onSubmit() {
    this.errorMessage = '';
    this.signUpService
      .register(this.data.username, this.data.email, this.data.password)
      .subscribe({
        next: () => {
          this.toastService.showToast('Account created, please log in', 'Close');
          this.router.navigate(['/login']);
        },
        error: (error) => {
          this.errorMessage =
            error.error?.message ?? 'Could not create the account';
        },
      });
  }
}
