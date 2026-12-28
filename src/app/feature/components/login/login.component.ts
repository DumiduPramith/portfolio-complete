import { Component, inject } from '@angular/core';
import { LoginService } from '../../services/login.service';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AuthCheckService } from '../../../shared/services/auth-check.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './login.component.html',
  styleUrl: './login.component.scss',
})
export class LoginComponent {
  private loginService = inject(LoginService);
  private auth = inject(AuthCheckService);

  loginData = { email: '', password: '' };
  errorMessage = '';

  onClickLogin() {
    this.errorMessage = '';
    this.loginService
      .login(this.loginData.email, this.loginData.password)
      .subscribe({
        next: (response) => this.auth.login(response.token),
        error: (error) => {
          this.errorMessage =
            error.error?.message ?? 'Login failed, please try again';
        },
      });
  }
}
