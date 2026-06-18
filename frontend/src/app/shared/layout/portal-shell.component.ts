import { CommonModule } from '@angular/common';
import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { heroArrowLeftOnRectangle, heroCube, heroUsers } from '@ng-icons/heroicons/outline';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { QueryClient } from '@tanstack/angular-query-experimental';

import { APP_SETTINGS } from '@/core/constants/app-settings';
import { AuthStorageService } from '@/core/services/auth-storage.service';
import { UiBadgeComponent } from '@/shared/ui/ui-badge.component';

@Component({
  selector: 'app-portal-shell',
  standalone: true,
  imports: [CommonModule, RouterLink, RouterLinkActive, RouterOutlet, NgIcon, UiBadgeComponent],
  templateUrl: './portal-shell.component.html',
  providers: [provideIcons({ heroCube, heroUsers, heroArrowLeftOnRectangle })],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class PortalShellComponent {
  protected readonly apiBaseUrl = APP_SETTINGS.apiBaseUrl;
  protected readonly authStorage = inject(AuthStorageService);

  protected readonly navigationItems = [
    { path: '/products', label: 'productos', eyebrow: 'catálogo', icon: 'heroCube' },
    { path: '/users', label: 'usuarios', eyebrow: 'acceso', icon: 'heroUsers' }
  ] as const;

  private readonly queryClient = inject(QueryClient);
  private readonly router = inject(Router);

  protected async logout(): Promise<void> {
    this.authStorage.clear();
    this.queryClient.clear();
    await this.router.navigateByUrl('/login');
  }
}
