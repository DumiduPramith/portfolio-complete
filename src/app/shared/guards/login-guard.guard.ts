import { inject } from '@angular/core';
import { CanActivateFn } from '@angular/router';
import { AuthCheckService } from '../services/auth-check.service';

export const loginGuardGuard: CanActivateFn = () => {
  const auth = inject(AuthCheckService);
  if (auth.checkAuth()) {
    return true;
  }
  auth.logout();
  return false;
};
