import { CommonModule, DatePipe, DecimalPipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { QueryClient, injectMutation, injectQuery } from '@tanstack/angular-query-experimental';

import { APP_SETTINGS } from '@/core/constants/app-settings';
import { ApiEnvelope, PaginationMeta } from '@/core/models/api-envelope';
import { AuthApiService } from '@/core/services/auth-api.service';
import { AuthStorageService } from '@/core/services/auth-storage.service';
import { ProductsApiService } from '@/features/products/data-access/products-api.service';
import { Product } from '@/features/products/models/product';
import { AppShellComponent } from '@/shared/layout/app-shell.component';
import { UiBadgeComponent } from '@/shared/ui/ui-badge.component';
import { UiCardComponent } from '@/shared/ui/ui-card.component';
import { UiStatCardComponent } from '@/shared/ui/ui-stat-card.component';

@Component({
  selector: 'app-dashboard-page',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    DecimalPipe,
    DatePipe,
    AppShellComponent,
    UiBadgeComponent,
    UiCardComponent,
    UiStatCardComponent
  ],
  templateUrl: './dashboard-page.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class DashboardPageComponent {
  protected readonly apiBaseUrl = APP_SETTINGS.apiBaseUrl;
  protected readonly demoCredentials = APP_SETTINGS.demoCredentials;

  protected email = APP_SETTINGS.demoCredentials.email;
  protected password = APP_SETTINGS.demoCredentials.password;

  protected readonly page = signal(1);
  protected readonly pageSize = signal(5);
  protected readonly searchTerm = signal('');
  protected readonly loginError = signal<string | null>(null);

  protected readonly authStorage = inject(AuthStorageService);
  private readonly authApi = inject(AuthApiService);
  private readonly productsApi = inject(ProductsApiService);
  private readonly queryClient = inject(QueryClient);

  protected readonly productsQuery = injectQuery<ApiEnvelope<Product[], PaginationMeta>>(() => ({
    queryKey: ['products', this.page(), this.pageSize(), this.searchTerm(), this.authStorage.token()],
    enabled: this.authStorage.isAuthenticated(),
    queryFn: () =>
      this.productsApi.getProducts({
        page: this.page(),
        limit: this.pageSize(),
        search: this.searchTerm() || undefined
      })
  }));

  protected readonly loginMutation = injectMutation(() => ({
    mutationFn: () =>
      this.authApi.login({
        email: this.email,
        password: this.password
      }),
    onSuccess: (response) => {
      this.loginError.set(null);
      this.authStorage.setSession(response.data);
      this.queryClient.invalidateQueries({ queryKey: ['products'] });
    },
    onError: (error) => {
      const message = this.resolveErrorMessage(error, 'No se pudo iniciar sesión.');
      this.loginError.set(message);
    }
  }));

  protected login(): void {
    this.loginMutation.mutate();
  }

  protected logout(): void {
    this.authStorage.clear();
    this.queryClient.removeQueries({ queryKey: ['products'] });
  }

  protected goToPage(page: number): void {
    this.page.set(page);
  }

  protected changePageSize(size: number): void {
    this.pageSize.set(Number(size));
    this.page.set(1);
  }

  protected applySearch(value: string): void {
    this.searchTerm.set(value);
    this.page.set(1);
  }

  private resolveErrorMessage(error: unknown, fallback: string): string {
    if (error instanceof HttpErrorResponse) {
      const payload = error.error as ApiEnvelope<unknown> | undefined;
      return payload?.message ?? fallback;
    }

    if (error instanceof Error) {
      return error.message;
    }

    return fallback;
  }
}
