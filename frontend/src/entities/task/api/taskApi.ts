import { httpRequest } from '@/shared/api/httpClient';
import type {
  TaskFilterParams,
  TaskInput,
  TaskItem,
  TaskStatus,
} from '@/entities/task/model/types';

export const taskApi = {
  getAll(params?: TaskFilterParams): Promise<TaskItem[]> {
    const search = new URLSearchParams();
    if (params?.status) {
      search.set('status', params.status);
    }
    if (params?.subjectId) {
      search.set('subjectId', params.subjectId);
    }

    const query = search.toString();
    return httpRequest<TaskItem[]>(query ? `/api/tasks?${query}` : '/api/tasks');
  },

  create(input: TaskInput): Promise<TaskItem> {
    return httpRequest<TaskItem>('/api/tasks', {
      method: 'POST',
      body: input,
    });
  },

  update(id: string, input: TaskInput): Promise<TaskItem> {
    return httpRequest<TaskItem>(`/api/tasks/${id}`, {
      method: 'PUT',
      body: input,
    });
  },

  updateStatus(id: string, status: TaskStatus): Promise<TaskItem> {
    return httpRequest<TaskItem>(`/api/tasks/${id}/status`, {
      method: 'PATCH',
      body: { status },
    });
  },

  remove(id: string): Promise<void> {
    return httpRequest<void>(`/api/tasks/${id}`, {
      method: 'DELETE',
    });
  },
};
