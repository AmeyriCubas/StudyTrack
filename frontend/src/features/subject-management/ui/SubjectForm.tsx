import { useEffect, useState, type FormEvent } from 'react';
import type { Subject, SubjectInput } from '@/entities/subject';
import { getErrorMessage } from '@/shared/lib/error';
import { ErrorAlert } from '@/shared/ui/ErrorAlert';

interface SubjectFormProps {
  editingSubject: Subject | null;
  onSubmit: (input: SubjectInput) => Promise<void>;
  onCancelEdit?: () => void;
}

export function SubjectForm({
  editingSubject,
  onSubmit,
  onCancelEdit,
}: SubjectFormProps) {
  const [name, setName] = useState('');
  const [code, setCode] = useState('');
  const [error, setError] = useState<string | null>(null);
  const [submitting, setSubmitting] = useState(false);

  useEffect(() => {
    setName(editingSubject?.name ?? '');
    setCode(editingSubject?.code ?? '');
    setError(null);
  }, [editingSubject]);

  async function handleSubmit(event: FormEvent) {
    event.preventDefault();
    setError(null);

    if (!name.trim()) {
      setError('El nombre de la materia es obligatorio.');
      return;
    }

    setSubmitting(true);
    try {
      await onSubmit({
        name: name.trim(),
        code: code.trim() ? code.trim() : null,
      });

      if (!editingSubject) {
        setName('');
        setCode('');
      }
    } catch (err) {
      setError(getErrorMessage(err, 'No se pudo guardar la materia.'));
    } finally {
      setSubmitting(false);
    }
  }

  return (
    <form className="st-form" onSubmit={handleSubmit}>
      <ErrorAlert message={error} />

      <div className="st-form-row">
        <div className="st-field" style={{ flex: 2 }}>
          <label className="st-label" htmlFor="subject-name">
            Nombre de la materia
          </label>
          <input
            id="subject-name"
            className="st-input"
            type="text"
            required
            maxLength={150}
            placeholder="Ej. Sistemas Expertos"
            value={name}
            onChange={(e) => setName(e.target.value)}
          />
        </div>

        <div className="st-field" style={{ flex: 1 }}>
          <label className="st-label" htmlFor="subject-code">
            Código (opcional)
          </label>
          <input
            id="subject-code"
            className="st-input"
            type="text"
            maxLength={30}
            placeholder="Ej. SE-401"
            value={code}
            onChange={(e) => setCode(e.target.value)}
          />
        </div>
      </div>

      <div className="st-actions">
        <button className="st-btn st-btn-primary" type="submit" disabled={submitting}>
          {submitting
            ? 'Guardando...'
            : editingSubject
              ? 'Guardar cambios'
              : 'Agregar materia'}
        </button>

        {editingSubject && onCancelEdit && (
          <button
            className="st-btn st-btn-secondary"
            type="button"
            onClick={onCancelEdit}
            disabled={submitting}
          >
            Cancelar
          </button>
        )}
      </div>
    </form>
  );
}
