import { CommonModule } from '@angular/common';
import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { QueryClient, injectMutation } from '@tanstack/angular-query-experimental';

import { APP_SETTINGS } from '@/core/constants/app-settings';
import { AuthApiService } from '@/core/services/auth-api.service';
import { AuthStorageService } from '@/core/services/auth-storage.service';
import { resolveApiErrorMessage } from '@/core/utils/resolve-api-error-message';
import { UiCardComponent } from '@/shared/ui/ui-card.component';

@Component({
  selector: 'app-login-page',
  standalone: true,
  imports: [CommonModule, FormsModule, UiCardComponent],
  templateUrl: './login-page.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class LoginPageComponent {
  protected readonly demoCredentials = APP_SETTINGS.demoCredentials;
  protected readonly errorMessage = signal<string | null>(null);

  protected email = '';
  protected password = '';

  private readonly authApi = inject(AuthApiService);
  private readonly authStorage = inject(AuthStorageService);
  private readonly queryClient = inject(QueryClient);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  protected readonly loginMutation = injectMutation(() => ({
    mutationFn: () =>
      this.authApi.login({
        email: this.email.trim(),
        password: this.password
      }),
    onSuccess: async (response) => {
      this.errorMessage.set(null);
      this.authStorage.setSession(response.data);
      this.queryClient.clear();

      const redirect = this.route.snapshot.queryParamMap.get('redirect') || '/products';
      await this.router.navigateByUrl(redirect);
    },
    onError: (error) => {
      this.errorMessage.set(resolveApiErrorMessage(error, 'No se pudo iniciar sesión.'));
    }
  }));

  protected login(): void {
    this.loginMutation.mutate();
  }
}
