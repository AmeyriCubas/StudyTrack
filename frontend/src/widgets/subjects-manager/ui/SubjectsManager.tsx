import { useState } from 'react';
import type { Subject, SubjectInput } from '@/entities/subject';
import { SubjectForm, useSubjects } from '@/features/subject-management';
import { getErrorMessage } from '@/shared/lib/error';
import { ErrorAlert } from '@/shared/ui/ErrorAlert';

export function SubjectsManager() {
  const {
    subjects,
    isLoading,
    error,
    createSubject,
    updateSubject,
    deleteSubject,
  } = useSubjects();

  const [editingSubject, setEditingSubject] = useState<Subject | null>(null);
  const [actionError, setActionError] = useState<string | null>(null);
  const [deletingId, setDeletingId] = useState<string | null>(null);

  async function handleFormSubmit(input: SubjectInput) {
    setActionError(null);
    if (editingSubject) {
      await updateSubject(editingSubject.id, input);
      setEditingSubject(null);
    } else {
      await createSubject(input);
    }
  }

  async function handleDelete(subject: Subject) {
    const confirmed = window.confirm(
      `¿Eliminar la materia "${subject.name}"? También se eliminarán sus tareas asociadas.`,
    );
    if (!confirmed) {
      return;
    }

    setActionError(null);
    setDeletingId(subject.id);
    try {
      await deleteSubject(subject.id);
      if (editingSubject?.id === subject.id) {
        setEditingSubject(null);
      }
    } catch (err) {
      setActionError(getErrorMessage(err, 'No se pudo eliminar la materia.'));
    } finally {
      setDeletingId(null);
    }
  }

  return (
    <div className="st-stack">
      <section className="st-card">
        <h2 className="st-section-title">
          {editingSubject ? 'Editar materia' : 'Nueva materia'}
        </h2>
        <SubjectForm
          editingSubject={editingSubject}
          onSubmit={handleFormSubmit}
          onCancelEdit={() => setEditingSubject(null)}
        />
      </section>

      <section className="st-card">
        <div className="st-section-header">
          <h2 className="st-section-title" style={{ margin: 0 }}>
            Mis materias ({subjects.length})
          </h2>
        </div>

        <ErrorAlert message={error ?? actionError} />

        {isLoading ? (
          <p className="st-muted">Cargando materias...</p>
        ) : subjects.length === 0 ? (
          <p className="st-muted" style={{ marginBottom: 0 }}>
            Aún no has registrado materias. Agrega tu primera materia arriba para poder crear tareas.
          </p>
        ) : (
          <ul className="st-list">
            {subjects.map((subject) => (
              <li key={subject.id} className="st-list-item">
                <div>
                  <div className="st-item-title">{subject.name}</div>
                  {subject.code && (
                    <span className="st-badge st-badge-neutral">{subject.code}</span>
                  )}
                </div>

                <div className="st-actions">
                  <button
                    type="button"
                    className="st-btn st-btn-secondary"
                    onClick={() => setEditingSubject(subject)}
                  >
                    Editar
                  </button>
                  <button
                    type="button"
                    className="st-btn st-btn-danger"
                    disabled={deletingId === subject.id}
                    onClick={() => void handleDelete(subject)}
                  >
                    {deletingId === subject.id ? 'Eliminando...' : 'Eliminar'}
                  </button>
                </div>
              </li>
            ))}
          </ul>
        )}
      </section>
    </div>
  );
}
