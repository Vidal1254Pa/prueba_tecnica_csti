import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { lastValueFrom } from 'rxjs';

import { ApiEnvelope, PaginationMeta } from '@/core/models/api-envelope';
import { User } from '@/features/users/models/user';
import { CreateUserRequest, UpdateUserRequest } from '@/features/users/models/user-payload';

interface UsersFilters {
  page: number;
  limit: number;
  search?: string;
}

@Injectable({ providedIn: 'root' })
export class UsersApiService {
  private readonly http = inject(HttpClient);

  getUsers(filters: UsersFilters): Promise<ApiEnvelope<User[], PaginationMeta>> {
    let params = new HttpParams()
      .set('page', filters.page)
      .set('limit', filters.limit);

    if (filters.search) {
      params = params.set('search', filters.search);
    }

    return lastValueFrom(this.http.get<ApiEnvelope<User[], PaginationMeta>>('/api/users', { params }));
  }

  createUser(payload: CreateUserRequest): Promise<ApiEnvelope<User>> {
    return lastValueFrom(this.http.post<ApiEnvelope<User>>('/api/users', payload));
  }

  updateUser(id: string, payload: UpdateUserRequest): Promise<ApiEnvelope<User>> {
    return lastValueFrom(this.http.put<ApiEnvelope<User>>(`/api/users/${id}`, payload));
  }

  deleteUser(id: string): Promise<ApiEnvelope<{ id: string }>> {
    return lastValueFrom(this.http.delete<ApiEnvelope<{ id: string }>>(`/api/users/${id}`));
  }
}
