import { HttpErrorResponse } from '@angular/common/http';

import { ApiEnvelope } from '@/core/models/api-envelope';

export function resolveApiErrorMessage(error: unknown, fallback: string): string {
  if (error instanceof HttpErrorResponse) {
    const payload = error.error as ApiEnvelope<unknown> | undefined;
    return payload?.message ?? fallback;
  }

  if (error instanceof Error) {
    return error.message;
  }

  return fallback;
}
