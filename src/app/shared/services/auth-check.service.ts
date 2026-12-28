import { inject, Injectable, signal } from '@angular/core';
import { Router } from '@angular/router';
import { jwtDecode } from 'jwt-decode';

@Injectable({
  providedIn: 'root',
})
export class AuthCheckService {
  private router = inject(Router);
  isLoggedIn = signal(this.checkAuth());

  checkAuth() {
    const token = localStorage.getItem('token');
    if (!token) {
      return false;
    }
    try {
      return (jwtDecode(token).exp ?? 0) > Date.now() / 1000;
    } catch (error) {
      return false;
    }
  }

  login(token: string) {
    localStorage.setItem('token', token);
    this.isLoggedIn.set(true);
    this.router.navigate(['/']);
  }

  logout() {
    localStorage.removeItem('token');
    this.isLoggedIn.set(false);
    this.router.navigate(['/login']);
  }
}
