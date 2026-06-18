import { CommonModule, DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { heroPencilSquare, heroTrash } from '@ng-icons/heroicons/outline';
import { QueryClient, injectMutation, injectQuery } from '@tanstack/angular-query-experimental';

import { ApiEnvelope, PaginationMeta } from '@/core/models/api-envelope';
import { resolveApiErrorMessage } from '@/core/utils/resolve-api-error-message';
import { UsersApiService } from '@/features/users/data-access/users-api.service';
import { User } from '@/features/users/models/user';
import { CreateUserRequest, UpdateUserRequest } from '@/features/users/models/user-payload';
import { UiBadgeComponent } from '@/shared/ui/ui-badge.component';
import { UiCardComponent } from '@/shared/ui/ui-card.component';

@Component({
  selector: 'app-users-page',
  standalone: true,
  imports: [CommonModule, FormsModule, DatePipe, NgIcon, UiBadgeComponent, UiCardComponent],
  templateUrl: './users-page.component.html',
  providers: [provideIcons({ heroPencilSquare, heroTrash })],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class UsersPageComponent {
  protected readonly page = signal(1);
  protected readonly pageSize = signal(5);
  protected readonly searchTerm = signal('');
  protected readonly editingUserId = signal<string | null>(null);
  protected readonly userFormMessage = signal<string | null>(null);
  protected readonly userFormMessageTone = signal<'success' | 'error'>('success');
  protected readonly usersResponse = computed(() => this.usersQuery.data() ?? null);
  protected readonly totalUsers = computed(() => this.usersResponse()?.meta.total ?? 0);
  protected readonly currentPage = computed(() => this.usersResponse()?.meta.page ?? 1);

  protected userEmail = '';
  protected userPassword = '';

  private readonly usersApi = inject(UsersApiService);
  private readonly queryClient = inject(QueryClient);

  protected readonly usersQuery = injectQuery<ApiEnvelope<User[], PaginationMeta>>(() => ({
    queryKey: ['users', this.page(), this.pageSize(), this.searchTerm()],
    queryFn: () =>
      this.usersApi.getUsers({
        page: this.page(),
        limit: this.pageSize(),
        search: this.searchTerm() || undefined
      })
  }));

  protected readonly createUserMutation = injectMutation(() => ({
    mutationFn: (payload: CreateUserRequest) => this.usersApi.createUser(payload),
    onSuccess: () => {
      this.handleUserSuccess('Usuario creado correctamente.');
    },
    onError: (error) => {
      this.handleUserError(error, 'No se pudo crear el usuario.');
    }
  }));

  protected readonly updateUserMutation = injectMutation(() => ({
    mutationFn: (variables: { id: string; payload: UpdateUserRequest }) =>
      this.usersApi.updateUser(variables.id, variables.payload),
    onSuccess: () => {
      this.handleUserSuccess('Usuario actualizado correctamente.');
    },
    onError: (error) => {
      this.handleUserError(error, 'No se pudo actualizar el usuario.');
    }
  }));

  protected readonly deleteUserMutation = injectMutation(() => ({
    mutationFn: (id: string) => this.usersApi.deleteUser(id),
    onSuccess: () => {
      this.queryClient.invalidateQueries({ queryKey: ['users'] });
      this.userFormMessage.set('Usuario eliminado correctamente.');
      this.userFormMessageTone.set('success');
    },
    onError: (error) => {
      this.handleUserError(error, 'No se pudo eliminar el usuario.');
    }
  }));

  protected submitUser(): void {
    this.userFormMessage.set(null);

    const email = this.userEmail.trim().toLowerCase();
    const password = this.userPassword.trim();
    const userId = this.editingUserId();

    if (!email) {
      this.userFormMessage.set('El correo es obligatorio.');
      this.userFormMessageTone.set('error');
      return;
    }

    if (!userId && !password) {
      this.userFormMessage.set('La contraseña es obligatoria al crear un usuario.');
      this.userFormMessageTone.set('error');
      return;
    }

    if (userId) {
      this.updateUserMutation.mutate({
        id: userId,
        payload: {
          email,
          password: password || null
        }
      });
      return;
    }

    this.createUserMutation.mutate({
      email,
      password
    });
  }

  protected editUser(user: User): void {
    this.editingUserId.set(user.id);
    this.userEmail = user.email;
    this.userPassword = '';
    this.userFormMessage.set(null);
  }

  protected resetUserForm(): void {
    this.editingUserId.set(null);
    this.userEmail = '';
    this.userPassword = '';
    this.userFormMessage.set(null);
  }

  protected deleteUser(user: User): void {
    if (!confirm(`¿Deseas eliminar el usuario "${user.email}"? Esta acción realiza una eliminación lógica.`)) {
      return;
    }

    this.deleteUserMutation.mutate(user.id);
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

  protected isSavingUser(): boolean {
    return this.createUserMutation.isPending() || this.updateUserMutation.isPending();
  }

  protected resolveListError(error: unknown): string {
    return resolveApiErrorMessage(error, 'No se pudieron cargar los usuarios.');
  }

  private handleUserSuccess(message: string): void {
    this.queryClient.invalidateQueries({ queryKey: ['users'] });
    this.userFormMessage.set(message);
    this.userFormMessageTone.set('success');
    this.resetUserForm();
  }

  private handleUserError(error: unknown, fallback: string): void {
    this.userFormMessage.set(resolveApiErrorMessage(error, fallback));
    this.userFormMessageTone.set('error');
  }
}
