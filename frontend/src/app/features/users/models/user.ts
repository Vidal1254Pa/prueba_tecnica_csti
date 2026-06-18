export interface User {
  id: string;
  email: string;
  isActive: boolean;
  createdAtUtc: string;
  updatedAtUtc: string | null;
  createdBy: string;
  updatedBy: string | null;
}
