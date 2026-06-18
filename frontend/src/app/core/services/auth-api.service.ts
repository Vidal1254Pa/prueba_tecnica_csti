import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { lastValueFrom } from 'rxjs';

import { ApiEnvelope } from '@/core/models/api-envelope';
import { AuthResponse } from '@/core/models/auth-response';

interface LoginRequest {
  email: string;
  password: string;
}

@Injectable({ providedIn: 'root' })
export class AuthApiService {
  private readonly http = inject(HttpClient);

  login(payload: LoginRequest): Promise<ApiEnvelope<AuthResponse>> {
    return lastValueFrom(this.http.post<ApiEnvelope<AuthResponse>>('/api/auth/login', payload));
  }
}
