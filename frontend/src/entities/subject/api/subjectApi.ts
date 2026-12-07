import { httpRequest } from '@/shared/api/httpClient';
import type { Subject, SubjectInput } from '@/entities/subject/model/types';

export const subjectApi = {
  getAll(): Promise<Subject[]> {
    return httpRequest<Subject[]>('/api/subjects');
  },

  create(input: SubjectInput): Promise<Subject> {
    return httpRequest<Subject>('/api/subjects', {
      method: 'POST',
      body: input,
    });
  },

  update(id: string, input: SubjectInput): Promise<Subject> {
    return httpRequest<Subject>(`/api/subjects/${id}`, {
      method: 'PUT',
      body: input,
    });
  },

  remove(id: string): Promise<void> {
    return httpRequest<void>(`/api/subjects/${id}`, {
      method: 'DELETE',
    });
  },
};
