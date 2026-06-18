export interface CreateProductRequest {
  name: string;
  price: number;
}

export interface UpdateProductRequest extends CreateProductRequest {}
