import { Navigate, Outlet } from 'react-router-dom';
import { useAuth } from '@/features/auth';

function LoadingScreen() {
  return (
    <div className="st-auth-wrapper">
      <p className="st-muted">Cargando sesión...</p>
    </div>
  );
}

export function ProtectedRoute() {
  const { student, isLoading } = useAuth();

  if (isLoading) {
    return <LoadingScreen />;
  }

  return student ? <Outlet /> : <Navigate to="/login" replace />;
}

export function GuestRoute() {
  const { student, isLoading } = useAuth();

  if (isLoading) {
    return <LoadingScreen />;
  }

  return student ? <Navigate to="/" replace /> : <Outlet />;
}
