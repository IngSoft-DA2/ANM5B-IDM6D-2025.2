import { inject } from '@angular/core';
import { HttpInterceptorFn } from '@angular/common/http';
import { TokenStorageService } from '../../auth/services/token-storage.service';

export const authTokenInterceptor: HttpInterceptorFn = (req, next) => {
  const tokenHeader = inject(TokenStorageService).getAuthorizationHeader();
  if (!tokenHeader) {
    return next(req);
  }
  const authorized = req.clone({ setHeaders: { Authorization: tokenHeader } });
  return next(authorized);
};


