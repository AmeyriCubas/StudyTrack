export interface Subject {
  id: string;
  name: string;
  code: string | null;
  createdAtUtc: string;
}

export interface SubjectInput {
  name: string;
  code: string | null;
}
