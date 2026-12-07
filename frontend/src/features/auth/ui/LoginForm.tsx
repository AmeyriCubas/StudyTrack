import { useState, type FormEvent } from 'react';
import { useAuth } from '@/features/auth/model/AuthContext';
import { getErrorMessage } from '@/shared/lib/error';
import { ErrorAlert } from '@/shared/ui/ErrorAlert';

export function LoginForm() {
  const { login } = useAuth();
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState<string | null>(null);
  const [submitting, setSubmitting] = useState(false);

  async function handleSubmit(event: FormEvent) {
    event.preventDefault();
    setError(null);
    setSubmitting(true);

    try {
      await login({ email, password });
    } catch (err) {
      setError(getErrorMessage(err, 'No se pudo iniciar sesión.'));
    } finally {
      setSubmitting(false);
    }
  }

  return (
    <form className="st-form" onSubmit={handleSubmit}>
      <ErrorAlert message={error} />

      <div className="st-field">
        <label className="st-label" htmlFor="login-email">
          Correo electrónico
        </label>
        <input
          id="login-email"
          className="st-input"
          type="email"
          required
          autoComplete="email"
          placeholder="estudiante@universidad.edu"
          value={email}
          onChange={(e) => setEmail(e.target.value)}
        />
      </div>

      <div className="st-field">
        <label className="st-label" htmlFor="login-password">
          Contraseña
        </label>
        <input
          id="login-password"
          className="st-input"
          type="password"
          required
          autoComplete="current-password"
          placeholder="••••••••"
          value={password}
          onChange={(e) => setPassword(e.target.value)}
        />
      </div>

      <button className="st-btn st-btn-primary" type="submit" disabled={submitting}>
        {submitting ? 'Ingresando...' : 'Iniciar sesión'}
      </button>
    </form>
  );
}
