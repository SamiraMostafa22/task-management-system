export interface Task {
  id: number;
  title: string;
  description: string;
  status: string;
  priority: string;
}

export interface CreateTask {
  title: string;
  description: string;
  status: string;
  priority: string;
}

export interface UpdateTask {
  title: string;
  description: string;
  status: string;
  priority: string;
}