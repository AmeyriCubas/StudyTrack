import { useState, type FormEvent } from 'react';
import { useAuth } from '@/features/auth/model/AuthContext';
import { getErrorMessage } from '@/shared/lib/error';
import { ErrorAlert } from '@/shared/ui/ErrorAlert';

export function RegisterForm() {
  const { register } = useAuth();
  const [fullName, setFullName] = useState('');
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState<string | null>(null);
  const [submitting, setSubmitting] = useState(false);

  async function handleSubmit(event: FormEvent) {
    event.preventDefault();
    setError(null);

    if (password.length < 6) {
      setError('La contraseña debe tener al menos 6 caracteres.');
      return;
    }

    setSubmitting(true);
    try {
      await register({ fullName, email, password });
    } catch (err) {
      setError(getErrorMessage(err, 'No se pudo completar el registro.'));
    } finally {
      setSubmitting(false);
    }
  }

  return (
    <form className="st-form" onSubmit={handleSubmit}>
      <ErrorAlert message={error} />

      <div className="st-field">
        <label className="st-label" htmlFor="register-name">
          Nombre completo
        </label>
        <input
          id="register-name"
          className="st-input"
          type="text"
          required
          maxLength={150}
          autoComplete="name"
          placeholder="María López"
          value={fullName}
          onChange={(e) => setFullName(e.target.value)}
        />
      </div>

      <div className="st-field">
        <label className="st-label" htmlFor="register-email">
          Correo electrónico
        </label>
        <input
          id="register-email"
          className="st-input"
          type="email"
          required
          maxLength={255}
          autoComplete="email"
          placeholder="estudiante@universidad.edu"
          value={email}
          onChange={(e) => setEmail(e.target.value)}
        />
      </div>

      <div className="st-field">
        <label className="st-label" htmlFor="register-password">
          Contraseña (mínimo 6 caracteres)
        </label>
        <input
          id="register-password"
          className="st-input"
          type="password"
          required
          minLength={6}
          autoComplete="new-password"
          placeholder="••••••••"
          value={password}
          onChange={(e) => setPassword(e.target.value)}
        />
      </div>

      <button className="st-btn st-btn-primary" type="submit" disabled={submitting}>
        {submitting ? 'Creando cuenta...' : 'Crear cuenta'}
      </button>
    </form>
  );
}
