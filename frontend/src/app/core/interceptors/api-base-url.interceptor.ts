import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';

import { APP_SETTINGS } from '@/core/constants/app-settings';
import { AuthStorageService } from '@/core/services/auth-storage.service';

export const apiBaseUrlInterceptor: HttpInterceptorFn = (request, next) => {
  const authStorage = inject(AuthStorageService);
  const isAbsoluteUrl = /^https?:\/\//i.test(request.url);
  const token = authStorage.token();

  const apiRequest = request.clone({
    url: isAbsoluteUrl ? request.url : `${APP_SETTINGS.apiBaseUrl}${request.url}`,
    setHeaders: token ? { Authorization: `Bearer ${token}` } : {}
  });

  return next(apiRequest);
};
