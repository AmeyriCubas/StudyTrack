import { useMemo, useState } from 'react';
import type { TaskInput, TaskItem, TaskStatus } from '@/entities/task';
import { useSubjects } from '@/features/subject-management';
import { TaskForm, useTasks } from '@/features/task-management';
import { formatDueDate } from '@/shared/lib/date';
import { getErrorMessage } from '@/shared/lib/error';
import { ErrorAlert } from '@/shared/ui/ErrorAlert';

type StatusFilter = 'All' | TaskStatus;

const STATUS_TABS: { value: StatusFilter; label: string }[] = [
  { value: 'Pending', label: 'Pendientes' },
  { value: 'Completed', label: 'Completadas' },
  { value: 'All', label: 'Todas' },
];

export function TasksManager() {
  const { subjects, isLoading: subjectsLoading } = useSubjects();
  const {
    tasks,
    isLoading: tasksLoading,
    error,
    createTask,
    updateTask,
    toggleTaskStatus,
    deleteTask,
  } = useTasks();

  const [statusFilter, setStatusFilter] = useState<StatusFilter>('Pending');
  const [subjectFilter, setSubjectFilter] = useState<string>('ALL');
  const [editingTask, setEditingTask] = useState<TaskItem | null>(null);
  const [actionError, setActionError] = useState<string | null>(null);
  const [busyTaskId, setBusyTaskId] = useState<string | null>(null);

  const stats = useMemo(() => {
    const pending = tasks.filter((t) => t.status === 'Pending').length;
    const completed = tasks.filter((t) => t.status === 'Completed').length;
    return { total: tasks.length, pending, completed };
  }, [tasks]);

  const filteredTasks = useMemo(() => {
    return tasks.filter((task) => {
      const matchesStatus =
        statusFilter === 'All' || task.status === statusFilter;
      const matchesSubject =
        subjectFilter === 'ALL' || task.subjectId === subjectFilter;
      return matchesStatus && matchesSubject;
    });
  }, [tasks, statusFilter, subjectFilter]);

  async function handleFormSubmit(input: TaskInput) {
    setActionError(null);
    if (editingTask) {
      await updateTask(editingTask.id, input);
      setEditingTask(null);
    } else {
      await createTask(input);
    }
  }

  async function handleToggleStatus(task: TaskItem) {
    setActionError(null);
    setBusyTaskId(task.id);
    try {
      await toggleTaskStatus(task);
    } catch (err) {
      setActionError(getErrorMessage(err, 'No se pudo actualizar el estado.'));
    } finally {
      setBusyTaskId(null);
    }
  }

  async function handleDelete(task: TaskItem) {
    if (!window.confirm(`¿Eliminar la tarea "${task.title}"?`)) {
      return;
    }

    setActionError(null);
    setBusyTaskId(task.id);
    try {
      await deleteTask(task.id);
      if (editingTask?.id === task.id) {
        setEditingTask(null);
      }
    } catch (err) {
      setActionError(getErrorMessage(err, 'No se pudo eliminar la tarea.'));
    } finally {
      setBusyTaskId(null);
    }
  }

  const nowMs = Date.now();

  return (
    <div className="st-stack">
      <section className="st-stats-grid" aria-label="Resumen de progreso">
        <div className="st-stat-card">
          <div className="st-stat-label">Pendientes</div>
          <div className="st-stat-value">{stats.pending}</div>
        </div>
        <div className="st-stat-card">
          <div className="st-stat-label">Completadas</div>
          <div className="st-stat-value">{stats.completed}</div>
        </div>
        <div className="st-stat-card">
          <div className="st-stat-label">Total registradas</div>
          <div className="st-stat-value">{stats.total}</div>
        </div>
      </section>

      <section className="st-card">
        <h2 className="st-section-title">
          {editingTask ? 'Editar tarea' : 'Registrar nueva tarea'}
        </h2>
        {subjectsLoading ? (
          <p className="st-muted">Cargando materias...</p>
        ) : (
          <TaskForm
            subjects={subjects}
            editingTask={editingTask}
            onSubmit={handleFormSubmit}
            onCancelEdit={() => setEditingTask(null)}
          />
        )}
      </section>

      <section className="st-card">
        <div className="st-section-header">
          <div className="st-tabs" role="tablist" aria-label="Filtrar por estado">
            {STATUS_TABS.map((tab) => (
              <button
                key={tab.value}
                type="button"
                role="tab"
                aria-selected={statusFilter === tab.value}
                className={
                  statusFilter === tab.value ? 'st-tab active' : 'st-tab'
                }
                onClick={() => setStatusFilter(tab.value)}
              >
                {tab.label}
              </button>
            ))}
          </div>

          <div className="st-actions">
            <label className="st-label" htmlFor="filter-subject">
              Materia:
            </label>
            <select
              id="filter-subject"
              className="st-select"
              style={{ width: 'auto', minWidth: 180 }}
              value={subjectFilter}
              onChange={(e) => setSubjectFilter(e.target.value)}
            >
              <option value="ALL">Todas las materias</option>
              {subjects.map((subject) => (
                <option key={subject.id} value={subject.id}>
                  {subject.name}
                </option>
              ))}
            </select>
          </div>
        </div>

        <ErrorAlert message={error ?? actionError} />

        {tasksLoading ? (
          <p className="st-muted">Cargando tareas...</p>
        ) : filteredTasks.length === 0 ? (
          <p className="st-muted" style={{ marginBottom: 0 }}>
            No hay tareas que coincidan con este filtro.
          </p>
        ) : (
          <ul className="st-list">
            {filteredTasks.map((task) => {
              const isCompleted = task.status === 'Completed';
              const isOverdue =
                !isCompleted && new Date(task.dueDateUtc).getTime() < nowMs;
              const isBusy = busyTaskId === task.id;

              return (
                <li key={task.id} className="st-list-item">
                  <div style={{ flex: 1, minWidth: 220 }}>
                    <div
                      className={
                        isCompleted
                          ? 'st-item-title st-item-title-done'
                          : 'st-item-title'
                      }
                    >
                      {task.title}
                    </div>

                    {task.description && (
                      <p
                        className="st-muted"
                        style={{ margin: '0.2rem 0 0.45rem' }}
                      >
                        {task.description}
                      </p>
                    )}

                    <div className="st-actions" style={{ marginTop: '0.35rem' }}>
                      <span className="st-badge st-badge-subject">
                        {task.subjectName}
                      </span>
                      <span
                        className={
                          isCompleted
                            ? 'st-badge st-badge-completed'
                            : 'st-badge st-badge-pending'
                        }
                      >
                        {isCompleted ? 'Completada' : 'Pendiente'}
                      </span>
                      {isOverdue && (
                        <span className="st-badge st-badge-overdue">Vencida</span>
                      )}
                      <span className="st-muted">
                        Entrega: {formatDueDate(task.dueDateUtc)}
                      </span>
                    </div>
                  </div>

                  <div className="st-actions">
                    <button
                      type="button"
                      disabled={isBusy}
                      className={
                        isCompleted
                          ? 'st-btn st-btn-secondary'
                          : 'st-btn st-btn-success'
                      }
                      onClick={() => void handleToggleStatus(task)}
                    >
                      {isCompleted ? 'Marcar pendiente' : 'Completar'}
                    </button>
                    <button
                      type="button"
                      disabled={isBusy}
                      className="st-btn st-btn-secondary"
                      onClick={() => setEditingTask(task)}
                    >
                      Editar
                    </button>
                    <button
                      type="button"
                      disabled={isBusy}
                      className="st-btn st-btn-danger"
                      onClick={() => void handleDelete(task)}
                    >
                      Eliminar
                    </button>
                  </div>
                </li>
              );
            })}
          </ul>
        )}
      </section>
    </div>
  );
}
