import { inject } from '@angular/core';
import { CanActivateFn, Router, ActivatedRouteSnapshot } from '@angular/router';
import { AuthService } from '../services/auth.service';

/**
 * Guard to check if user has required role(s)
 */
export const roleGuard: CanActivateFn = (route: ActivatedRouteSnapshot, state) => {
  const authService = inject(AuthService);
  const router = inject(Router);
  
  const requiredRoles = route.data['roles'] as string[];
  
  if (!requiredRoles || requiredRoles.length === 0) {
    return true;
  }
  
  if (authService.hasAnyRole(requiredRoles)) {
    return true;
  }
  
  // User doesn't have required role, redirect to dashboard or forbidden page
  router.navigate(['/dashboard']);
  return false;
};
