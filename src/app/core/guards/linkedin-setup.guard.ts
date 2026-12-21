import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';

export const linkedInSetupGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);

  if (auth.hasLinkedInSetup()) {
    return true;
  }

  return router.createUrlTree(['/settings'], {
    queryParams: { setup: '1' },
  });
};
