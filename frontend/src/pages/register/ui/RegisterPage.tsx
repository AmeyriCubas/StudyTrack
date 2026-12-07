import { Link } from 'react-router-dom';
import { RegisterForm } from '@/features/auth';

export function RegisterPage() {
  return (
    <div className="st-auth-wrapper">
      <div className="st-card st-auth-card">
        <h1 className="st-title">Crear cuenta</h1>
        <p className="st-subtitle">
          Regístrate como estudiante para comenzar a organizar tu semestre.
        </p>

        <RegisterForm />

        <p className="st-muted" style={{ marginTop: '1.25rem', marginBottom: 0 }}>
          ¿Ya tienes cuenta? <Link to="/login">Inicia sesión</Link>
        </p>
      </div>
    </div>
  );
}
