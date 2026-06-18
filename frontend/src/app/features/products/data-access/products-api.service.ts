import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { lastValueFrom } from 'rxjs';

import { ApiEnvelope, PaginationMeta } from '@/core/models/api-envelope';
import { Product } from '@/features/products/models/product';
import { CreateProductRequest, UpdateProductRequest } from '@/features/products/models/product-payload';

interface ProductsFilters {
  page: number;
  limit: number;
  search?: string;
}

@Injectable({ providedIn: 'root' })
export class ProductsApiService {
  private readonly http = inject(HttpClient);

  getProducts(filters: ProductsFilters): Promise<ApiEnvelope<Product[], PaginationMeta>> {
    let params = new HttpParams()
      .set('page', filters.page)
      .set('limit', filters.limit);

    if (filters.search) {
      params = params.set('search', filters.search);
    }

    return lastValueFrom(this.http.get<ApiEnvelope<Product[], PaginationMeta>>('/api/products', { params }));
  }

  createProduct(payload: CreateProductRequest): Promise<ApiEnvelope<Product>> {
    return lastValueFrom(this.http.post<ApiEnvelope<Product>>('/api/products', payload));
  }

  updateProduct(id: string, payload: UpdateProductRequest): Promise<ApiEnvelope<Product>> {
    return lastValueFrom(this.http.put<ApiEnvelope<Product>>(`/api/products/${id}`, payload));
  }

  deleteProduct(id: string): Promise<ApiEnvelope<{ id: string }>> {
    return lastValueFrom(this.http.delete<ApiEnvelope<{ id: string }>>(`/api/products/${id}`));
  }
}
