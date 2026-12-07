export interface Student {
  studentId: string;
  fullName: string;
  email: string;
}

export interface AuthResponse extends Student {
  token: string;
}

export interface RegisterRequest {
  fullName: string;
  email: string;
  password: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}
