import { useEffect, useState, type FormEvent } from 'react';
import { Link } from 'react-router-dom';
import type { Subject } from '@/entities/subject';
import type { TaskInput, TaskItem } from '@/entities/task';
import {
  toLocalInputFromUtcIso,
  toUtcIsoFromLocalInput,
} from '@/shared/lib/date';
import { getErrorMessage } from '@/shared/lib/error';
import { ErrorAlert } from '@/shared/ui/ErrorAlert';

interface TaskFormProps {
  subjects: Subject[];
  editingTask: TaskItem | null;
  onSubmit: (input: TaskInput) => Promise<void>;
  onCancelEdit?: () => void;
}

export function TaskForm({
  subjects,
  editingTask,
  onSubmit,
  onCancelEdit,
}: TaskFormProps) {
  const [subjectId, setSubjectId] = useState('');
  const [title, setTitle] = useState('');
  const [description, setDescription] = useState('');
  const [dueDateLocal, setDueDateLocal] = useState('');
  const [error, setError] = useState<string | null>(null);
  const [submitting, setSubmitting] = useState(false);

  useEffect(() => {
    if (editingTask) {
      setSubjectId(editingTask.subjectId);
      setTitle(editingTask.title);
      setDescription(editingTask.description ?? '');
      setDueDateLocal(toLocalInputFromUtcIso(editingTask.dueDateUtc));
    } else {
      setSubjectId((prev) =>
        prev && subjects.some((s) => s.id === prev)
          ? prev
          : (subjects[0]?.id ?? ''),
      );
      setTitle('');
      setDescription('');
      setDueDateLocal('');
    }
    setError(null);
  }, [editingTask, subjects]);

  if (subjects.length === 0) {
    return (
      <p className="st-muted" style={{ marginBottom: 0 }}>
        Primero debes registrar al menos una materia para poder crear tareas.{' '}
        <Link to="/subjects">Ir a Materias</Link>
      </p>
    );
  }

  async function handleSubmit(event: FormEvent) {
    event.preventDefault();
    setError(null);

    if (!subjectId || !title.trim() || !dueDateLocal) {
      setError('Materia, título y fecha de entrega son obligatorios.');
      return;
    }

    setSubmitting(true);
    try {
      await onSubmit({
        subjectId,
        title: title.trim(),
        description: description.trim() ? description.trim() : null,
        dueDate: toUtcIsoFromLocalInput(dueDateLocal),
      });

      if (!editingTask) {
        setTitle('');
        setDescription('');
        setDueDateLocal('');
      }
    } catch (err) {
      setError(getErrorMessage(err, 'No se pudo guardar la tarea.'));
    } finally {
      setSubmitting(false);
    }
  }

  return (
    <form className="st-form" onSubmit={handleSubmit}>
      <ErrorAlert message={error} />

      <div className="st-form-row">
        <div className="st-field" style={{ flex: 1, minWidth: 200 }}>
          <label className="st-label" htmlFor="task-subject">
            Materia
          </label>
          <select
            id="task-subject"
            className="st-select"
            required
            value={subjectId}
            onChange={(e) => setSubjectId(e.target.value)}
          >
            {subjects.map((subject) => (
              <option key={subject.id} value={subject.id}>
                {subject.code ? `${subject.name} (${subject.code})` : subject.name}
              </option>
            ))}
          </select>
        </div>

        <div className="st-field" style={{ flex: 1, minWidth: 200 }}>
          <label className="st-label" htmlFor="task-due-date">
            Fecha y hora de entrega
          </label>
          <input
            id="task-due-date"
            className="st-input"
            type="datetime-local"
            required
            value={dueDateLocal}
            onChange={(e) => setDueDateLocal(e.target.value)}
          />
        </div>
      </div>

      <div className="st-field">
        <label className="st-label" htmlFor="task-title">
          Título de la tarea
        </label>
        <input
          id="task-title"
          className="st-input"
          type="text"
          required
          maxLength={200}
          placeholder="Ej. Entregar base de conocimiento en Prolog"
          value={title}
          onChange={(e) => setTitle(e.target.value)}
        />
      </div>

      <div className="st-field">
        <label className="st-label" htmlFor="task-description">
          Descripción (opcional)
        </label>
        <textarea
          id="task-description"
          className="st-textarea"
          rows={2}
          maxLength={2000}
          placeholder="Detalles o requisitos de entrega..."
          value={description}
          onChange={(e) => setDescription(e.target.value)}
        />
      </div>

      <div className="st-actions">
        <button className="st-btn st-btn-primary" type="submit" disabled={submitting}>
          {submitting
            ? 'Guardando...'
            : editingTask
              ? 'Guardar cambios'
              : 'Registrar tarea'}
        </button>

        {editingTask && onCancelEdit && (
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
