import { useCallback, useEffect, useState } from 'react';
import {
  taskApi,
  type TaskInput,
  type TaskItem,
  type TaskStatus,
} from '@/entities/task';
import { getErrorMessage } from '@/shared/lib/error';

function sortByDueDate(items: TaskItem[]): TaskItem[] {
  return [...items].sort(
    (a, b) =>
      new Date(a.dueDateUtc).getTime() - new Date(b.dueDateUtc).getTime(),
  );
}

export function useTasks() {
  const [tasks, setTasks] = useState<TaskItem[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const loadTasks = useCallback(async () => {
    setIsLoading(true);
    setError(null);
    try {
      const data = await taskApi.getAll();
      setTasks(sortByDueDate(data));
    } catch (err) {
      setError(getErrorMessage(err, 'No se pudieron cargar las tareas.'));
    } finally {
      setIsLoading(false);
    }
  }, []);

  useEffect(() => {
    void loadTasks();
  }, [loadTasks]);

  const createTask = useCallback(async (input: TaskInput) => {
    const created = await taskApi.create(input);
    setTasks((prev) => sortByDueDate([...prev, created]));
    return created;
  }, []);

  const updateTask = useCallback(async (id: string, input: TaskInput) => {
    const updated = await taskApi.update(id, input);
    setTasks((prev) =>
      sortByDueDate(prev.map((item) => (item.id === id ? updated : item))),
    );
    return updated;
  }, []);

  const toggleTaskStatus = useCallback(async (task: TaskItem) => {
    const nextStatus: TaskStatus =
      task.status === 'Pending' ? 'Completed' : 'Pending';
    const updated = await taskApi.updateStatus(task.id, nextStatus);
    setTasks((prev) =>
      prev.map((item) => (item.id === task.id ? updated : item)),
    );
    return updated;
  }, []);

  const deleteTask = useCallback(async (id: string) => {
    await taskApi.remove(id);
    setTasks((prev) => prev.filter((item) => item.id !== id));
  }, []);

  return {
    tasks,
    isLoading,
    error,
    loadTasks,
    createTask,
    updateTask,
    toggleTaskStatus,
    deleteTask,
  };
}
