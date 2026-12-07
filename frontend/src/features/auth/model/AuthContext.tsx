import {
  createContext,
  useCallback,
  useContext,
  useEffect,
  useMemo,
  useState,
  type ReactNode,
} from 'react';
import {
  studentApi,
  type AuthResponse,
  type LoginRequest,
  type RegisterRequest,
  type Student,
} from '@/entities/student';
import { setUnauthorizedHandler } from '@/shared/api/httpClient';
import { tokenStorage } from '@/shared/lib/tokenStorage';

interface AuthContextValue {
  student: Student | null;
  isLoading: boolean;
  login: (data: LoginRequest) => Promise<void>;
  register: (data: RegisterRequest) => Promise<void>;
  logout: () => void;
}

const AuthContext = createContext<AuthContextValue | null>(null);

export function AuthProvider({ children }: { children: ReactNode }) {
  const [student, setStudent] = useState<Student | null>(null);
  const [isLoading, setIsLoading] = useState<boolean>(() => Boolean(tokenStorage.get()));

  const logout = useCallback(() => {
    tokenStorage.clear();
    setStudent(null);
  }, []);

  useEffect(() => {
    setUnauthorizedHandler(logout);
    return () => setUnauthorizedHandler(null);
  }, [logout]);

  useEffect(() => {
    const token = tokenStorage.get();
    if (!token) {
      return;
    }

    let isActive = true;
    studentApi
      .getCurrentStudent()
      .then((current) => {
        if (isActive) {
          setStudent(current);
        }
      })
      .catch(() => {
        if (isActive) {
          logout();
        }
      })
      .finally(() => {
        if (isActive) {
          setIsLoading(false);
        }
      });

    return () => {
      isActive = false;
    };
  }, [logout]);

  const applySession = useCallback((auth: AuthResponse) => {
    tokenStorage.set(auth.token);
    setStudent({
      studentId: auth.studentId,
      fullName: auth.fullName,
      email: auth.email,
    });
  }, []);

  const login = useCallback(
    async (data: LoginRequest) => {
      const response = await studentApi.login(data);
      applySession(response);
    },
    [applySession],
  );

  const register = useCallback(
    async (data: RegisterRequest) => {
      const response = await studentApi.register(data);
      applySession(response);
    },
    [applySession],
  );

  const value = useMemo(
    () => ({ student, isLoading, login, register, logout }),
    [student, isLoading, login, register, logout],
  );

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth(): AuthContextValue {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error('useAuth must be used inside an AuthProvider.');
  }
  return context;
}
