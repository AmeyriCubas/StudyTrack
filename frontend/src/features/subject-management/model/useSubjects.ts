import { useCallback, useEffect, useState } from 'react';
import { subjectApi, type Subject, type SubjectInput } from '@/entities/subject';
import { getErrorMessage } from '@/shared/lib/error';

export function useSubjects() {
  const [subjects, setSubjects] = useState<Subject[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const loadSubjects = useCallback(async () => {
    setIsLoading(true);
    setError(null);
    try {
      const data = await subjectApi.getAll();
      setSubjects(data);
    } catch (err) {
      setError(getErrorMessage(err, 'No se pudieron cargar las materias.'));
    } finally {
      setIsLoading(false);
    }
  }, []);

  useEffect(() => {
    void loadSubjects();
  }, [loadSubjects]);

  const createSubject = useCallback(async (input: SubjectInput) => {
    const created = await subjectApi.create(input);
    setSubjects((prev) =>
      [...prev, created].sort((a, b) => a.name.localeCompare(b.name)),
    );
    return created;
  }, []);

  const updateSubject = useCallback(async (id: string, input: SubjectInput) => {
    const updated = await subjectApi.update(id, input);
    setSubjects((prev) =>
      prev
        .map((item) => (item.id === id ? updated : item))
        .sort((a, b) => a.name.localeCompare(b.name)),
    );
    return updated;
  }, []);

  const deleteSubject = useCallback(async (id: string) => {
    await subjectApi.remove(id);
    setSubjects((prev) => prev.filter((item) => item.id !== id));
  }, []);

  return {
    subjects,
    isLoading,
    error,
    loadSubjects,
    createSubject,
    updateSubject,
    deleteSubject,
  };
}
