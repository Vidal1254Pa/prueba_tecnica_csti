import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';

import { AuthStorageService } from '@/core/services/auth-storage.service';

export const authGuard: CanActivateFn = (_, state) => {
  const authStorage = inject(AuthStorageService);
  const router = inject(Router);

  return authStorage.isAuthenticated()
    ? true
    : router.createUrlTree(['/login'], {
        queryParams: {
          redirect: state.url
        }
      });
};
