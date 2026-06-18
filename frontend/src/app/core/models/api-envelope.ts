export type ApiErrorPayload = {
  code?: string;
  details?: unknown;
};

export type PaginationMeta = {
  page: number;
  limit: number;
  total: number;
  totalPages: number;
  hasNextPage: boolean;
  hasPreviousPage: boolean;
};

export type ApiEnvelope<TData, TMeta = null> = {
  statusCode: number;
  success: boolean;
  message: string;
  data: TData;
  meta: TMeta;
  error: ApiErrorPayload | null;
  timestamp: string;
  path: string;
};
