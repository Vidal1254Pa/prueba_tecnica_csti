export interface Product {
  id: string;
  name: string;
  price: number;
  isActive: boolean;
  createdAtUtc: string;
  updatedAtUtc: string | null;
  createdBy: string;
  updatedBy: string | null;
}
