import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { TaskService } from './services/task.service';
import { Task, CreateTask, UpdateTask } from './models/task.model';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent implements OnInit {
  tasks: Task[] = [];

  isLoading = false;
  errorMessage = '';
  successMessage = '';

  editingTaskId: number | null = null;

  newTask: CreateTask = {
    title: '',
    description: '',
    status: 'Pending',
    priority: 'Medium'
  };

  editTask: UpdateTask = {
    title: '',
    description: '',
    status: 'Pending',
    priority: 'Medium'
  };

  constructor(private taskService: TaskService) {}

  ngOnInit(): void {
    this.loadTasks();
  }

  loadTasks(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.taskService.getTasks().subscribe({
      next: (data: Task[]) => {
        this.tasks = data;
        this.isLoading = false;
      },
      error: (err) => {
        console.error('Load Tasks Error:', err);
        this.errorMessage = 'Error loading tasks. Please check the backend server.';
        this.isLoading = false;
      }
    });
  }

  addTask(): void {
    this.clearMessages();

    if (!this.newTask.title.trim()) {
      this.errorMessage = 'Please enter task title.';
      return;
    }

    this.taskService.createTask(this.newTask).subscribe({
      next: () => {
        this.successMessage = 'Task added successfully.';
        this.resetNewTask();
        this.loadTasks();
      },
      error: (err) => {
        console.error('Create Task Error:', err);
        this.errorMessage = 'Error adding task.';
      }
    });
  }

  deleteTask(id: number): void {
    this.clearMessages();

    const confirmed = confirm('Are you sure you want to delete this task?');

    if (!confirmed) {
      return;
    }

    this.taskService.deleteTask(id).subscribe({
      next: () => {
        this.successMessage = 'Task deleted successfully.';
        this.loadTasks();
      },
      error: (err) => {
        console.error('Delete Task Error:', err);
        this.errorMessage = 'Error deleting task.';
      }
    });
  }

  startEdit(task: Task): void {
    this.clearMessages();

    this.editingTaskId = task.id;

    this.editTask = {
      title: task.title,
      description: task.description,
      status: task.status,
      priority: task.priority
    };
  }

  cancelEdit(): void {
    this.editingTaskId = null;

    this.editTask = {
      title: '',
      description: '',
      status: 'Pending',
      priority: 'Medium'
    };
  }

  saveEdit(id: number): void {
    this.clearMessages();

    if (!this.editTask.title.trim()) {
      this.errorMessage = 'Please enter task title.';
      return;
    }

    this.taskService.updateTask(id, this.editTask).subscribe({
      next: () => {
        this.successMessage = 'Task updated successfully.';
        this.cancelEdit();
        this.loadTasks();
      },
      error: (err) => {
        console.error('Update Task Error:', err);
        this.errorMessage = 'Error updating task.';
      }
    });
  }

  markCompleted(task: Task): void {
    this.clearMessages();

    const updatedTask: UpdateTask = {
      title: task.title,
      description: task.description,
      status: 'Done',
      priority: task.priority
    };

    this.taskService.updateTask(task.id, updatedTask).subscribe({
      next: () => {
        this.successMessage = 'Task marked as completed.';
        this.loadTasks();
      },
      error: (err) => {
        console.error('Mark Completed Error:', err);
        this.errorMessage = 'Error updating status.';
      }
    });
  }

  resetNewTask(): void {
    this.newTask = {
      title: '',
      description: '',
      status: 'Pending',
      priority: 'Medium'
    };
  }

  clearMessages(): void {
    this.errorMessage = '';
    this.successMessage = '';
  }

  displayStatus(status: string): string {
    return status === 'Done' ? 'Completed' : status;
  }

  getStatusClass(status: string): string {
    return status.toLowerCase().replaceAll(' ', '-');
  }

  getPriorityClass(priority: string): string {
    return priority.toLowerCase();
  }

  getTotalTasks(): number {
    return this.tasks.length;
  }

  getCompletedTasks(): number {
    return this.tasks.filter(task => task.status === 'Done').length;
  }

  getInProgressTasks(): number {
    return this.tasks.filter(task => task.status === 'In Progress').length;
  }

  trackByTaskId(index: number, task: Task): number {
    return task.id;
  }
}