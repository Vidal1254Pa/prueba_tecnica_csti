import { CommonModule, DatePipe, DecimalPipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { heroPencilSquare, heroTrash } from '@ng-icons/heroicons/outline';
import { QueryClient, injectMutation, injectQuery } from '@tanstack/angular-query-experimental';

import { ApiEnvelope, PaginationMeta } from '@/core/models/api-envelope';
import { resolveApiErrorMessage } from '@/core/utils/resolve-api-error-message';
import { ProductsApiService } from '@/features/products/data-access/products-api.service';
import { Product } from '@/features/products/models/product';
import { CreateProductRequest, UpdateProductRequest } from '@/features/products/models/product-payload';
import { UiBadgeComponent } from '@/shared/ui/ui-badge.component';
import { UiCardComponent } from '@/shared/ui/ui-card.component';

@Component({
  selector: 'app-products-page',
  standalone: true,
  imports: [CommonModule, FormsModule, DecimalPipe, DatePipe, NgIcon, UiBadgeComponent, UiCardComponent],
  templateUrl: './products-page.component.html',
  providers: [provideIcons({ heroPencilSquare, heroTrash })],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ProductsPageComponent {
  protected readonly page = signal(1);
  protected readonly pageSize = signal(5);
  protected readonly searchTerm = signal('');
  protected readonly editingProductId = signal<string | null>(null);
  protected readonly productFormMessage = signal<string | null>(null);
  protected readonly productFormMessageTone = signal<'success' | 'error'>('success');
  protected readonly productsResponse = computed(() => this.productsQuery.data() ?? null);
  protected readonly totalProducts = computed(() => this.productsResponse()?.meta.total ?? 0);
  protected readonly currentPage = computed(() => this.productsResponse()?.meta.page ?? 1);

  protected productName = '';
  protected productPrice: number | null = null;

  private readonly productsApi = inject(ProductsApiService);
  private readonly queryClient = inject(QueryClient);

  protected readonly productsQuery = injectQuery<ApiEnvelope<Product[], PaginationMeta>>(() => ({
    queryKey: ['products', this.page(), this.pageSize(), this.searchTerm()],
    queryFn: () =>
      this.productsApi.getProducts({
        page: this.page(),
        limit: this.pageSize(),
        search: this.searchTerm() || undefined
      })
  }));

  protected readonly createProductMutation = injectMutation(() => ({
    mutationFn: (payload: CreateProductRequest) => this.productsApi.createProduct(payload),
    onSuccess: () => {
      this.handleProductSuccess('Producto creado correctamente.');
    },
    onError: (error) => {
      this.handleProductError(error, 'No se pudo crear el producto.');
    }
  }));

  protected readonly updateProductMutation = injectMutation(() => ({
    mutationFn: (variables: { id: string; payload: UpdateProductRequest }) =>
      this.productsApi.updateProduct(variables.id, variables.payload),
    onSuccess: () => {
      this.handleProductSuccess('Producto actualizado correctamente.');
    },
    onError: (error) => {
      this.handleProductError(error, 'No se pudo actualizar el producto.');
    }
  }));

  protected readonly deleteProductMutation = injectMutation(() => ({
    mutationFn: (id: string) => this.productsApi.deleteProduct(id),
    onSuccess: () => {
      this.queryClient.invalidateQueries({ queryKey: ['products'] });
      this.productFormMessage.set('Producto eliminado correctamente.');
      this.productFormMessageTone.set('success');
    },
    onError: (error) => {
      this.handleProductError(error, 'No se pudo eliminar el producto.');
    }
  }));

  protected submitProduct(): void {
    this.productFormMessage.set(null);

    const name = this.productName.trim();
    const price = Number(this.productPrice);

    if (!name || Number.isNaN(price) || price <= 0) {
      this.productFormMessage.set('El nombre y un precio válido son obligatorios.');
      this.productFormMessageTone.set('error');
      return;
    }

    const payload = { name, price };
    const productId = this.editingProductId();

    if (productId) {
      this.updateProductMutation.mutate({ id: productId, payload });
      return;
    }

    this.createProductMutation.mutate(payload);
  }

  protected editProduct(product: Product): void {
    this.editingProductId.set(product.id);
    this.productName = product.name;
    this.productPrice = product.price;
    this.productFormMessage.set(null);
  }

  protected resetProductForm(): void {
    this.editingProductId.set(null);
    this.productName = '';
    this.productPrice = null;
    this.productFormMessage.set(null);
  }

  protected deleteProduct(product: Product): void {
    if (!confirm(`¿Deseas eliminar el producto "${product.name}"? Esta acción realiza una eliminación lógica.`)) {
      return;
    }

    this.deleteProductMutation.mutate(product.id);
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

  protected isSavingProduct(): boolean {
    return this.createProductMutation.isPending() || this.updateProductMutation.isPending();
  }

  protected resolveListError(error: unknown): string {
    return resolveApiErrorMessage(error, 'No se pudieron cargar los productos.');
  }

  private handleProductSuccess(message: string): void {
    this.queryClient.invalidateQueries({ queryKey: ['products'] });
    this.productFormMessage.set(message);
    this.productFormMessageTone.set('success');
    this.resetProductForm();
  }

  private handleProductError(error: unknown, fallback: string): void {
    this.productFormMessage.set(resolveApiErrorMessage(error, fallback));
    this.productFormMessageTone.set('error');
  }
}
