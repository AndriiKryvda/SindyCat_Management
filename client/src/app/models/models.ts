export interface User {
  id: number;
  email: string;
  nickname: string;
  role: string;
  isActive: boolean;
  createdAt: string;
}

export interface AuthResponse {
  token: string;
  user: User;
}

export interface Order {
  id: number;
  name: string;
  hasScreenshot: boolean;
  modelFileLink: string | null;
  description: string | null;
  totalItems: number;
  itemsTaken: number;
  itemsSent: number;
  createdAt: string;
  etaDate: string | null;
  isActive: boolean;
  commitments?: Commitment[];
}

export interface Commitment {
  id: number;
  orderId: number;
  userId: number;
  userNickname: string;
  userEmail: string;
  itemsCommitted: number;
  itemsPrinted: number;
  itemsSent: number;
  trackingIds: string | null;
  createdAt: string;
  updatedAt: string;
  isArchived: boolean;
}
