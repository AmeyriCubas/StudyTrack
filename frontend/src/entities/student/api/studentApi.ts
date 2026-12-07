import { httpRequest } from '@/shared/api/httpClient';
import type {
  AuthResponse,
  LoginRequest,
  RegisterRequest,
  Student,
} from '@/entities/student/model/types';

export const studentApi = {
  register(data: RegisterRequest): Promise<AuthResponse> {
    return httpRequest<AuthResponse>('/api/auth/register', {
      method: 'POST',
      body: data,
      skipAuth: true,
    });
  },

  login(data: LoginRequest): Promise<AuthResponse> {
    return httpRequest<AuthResponse>('/api/auth/login', {
      method: 'POST',
      body: data,
      skipAuth: true,
    });
  },

  getCurrentStudent(): Promise<Student> {
    return httpRequest<Student>('/api/auth/me');
  },
};
