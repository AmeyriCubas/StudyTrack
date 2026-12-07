import { Link } from 'react-router-dom';
import { LoginForm } from '@/features/auth';

export function LoginPage() {
  return (
    <div className="st-auth-wrapper">
      <div className="st-card st-auth-card">
        <h1 className="st-title">StudyTrack</h1>
        <p className="st-subtitle">
          Inicia sesión para gestionar tus materias y tareas académicas.
        </p>

        <LoginForm />

        <p className="st-muted" style={{ marginTop: '1.25rem', marginBottom: 0 }}>
          ¿Aún no tienes cuenta? <Link to="/register">Regístrate aquí</Link>
        </p>
      </div>
    </div>
  );
}
