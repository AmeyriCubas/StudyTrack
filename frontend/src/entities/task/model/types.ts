export type TaskStatus = 'Pending' | 'Completed';

export interface TaskItem {
  id: string;
  subjectId: string;
  subjectName: string;
  title: string;
  description: string | null;
  dueDateUtc: string;
  status: TaskStatus;
  createdAtUtc: string;
  completedAtUtc: string | null;
}

export interface TaskInput {
  subjectId: string;
  title: string;
  description: string | null;
  dueDate: string;
}

export interface TaskFilterParams {
  status?: TaskStatus;
  subjectId?: string;
}
