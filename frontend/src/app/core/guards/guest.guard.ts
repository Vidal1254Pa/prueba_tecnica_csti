import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';

import { AuthStorageService } from '@/core/services/auth-storage.service';

export const guestGuard: CanActivateFn = () => {
  const authStorage = inject(AuthStorageService);
  const router = inject(Router);

  return authStorage.isAuthenticated()
    ? router.createUrlTree(['/products'])
    : true;
};
