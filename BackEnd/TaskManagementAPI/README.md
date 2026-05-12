# Task Management API

This project is an upgraded backend version of a previous ToDo / Task Management idea.  
It was rebuilt using ASP.NET Core Web API to apply professional backend concepts such as RESTful APIs, DTOs, validation, filtering, statistics endpoints, and CORS configuration for future Angular integration.

---

## Project Overview

Task Management API is a backend system that manages tasks with different statuses and priorities.  
The API allows users to create, read, update, delete, filter, and analyze tasks through dashboard statistics.

This project was developed as part of improving a simple task management idea into a more structured and job-ready backend project.

---

## Technologies Used

- ASP.NET Core Web API
- C#
- RESTful API
- DTOs
- Data Annotations Validation
- Swagger / OpenAPI
- CORS
- Git & GitHub

---

## Features

- Get all tasks
- Get task by ID
- Create a new task
- Update an existing task
- Delete a task
- Filter tasks by status
- Filter tasks by priority
- Get task statistics for dashboard
- Backend validation using Data Annotations
- CORS configuration for Angular frontend integration

---

## Task Properties

Each task contains:

- Id
- Title
- Description
- Status
- Priority
- CreatedAt

---

## Allowed Status Values

- Pending
- In Progress
- Done

---

## Allowed Priority Values

- Low
- Medium
- High

---

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/Tasks` | Get all tasks |
| GET | `/api/Tasks/{id}` | Get task by ID |
| POST | `/api/Tasks` | Create a new task |
| PUT | `/api/Tasks/{id}` | Update an existing task |
| DELETE | `/api/Tasks/{id}` | Delete a task |
| GET | `/api/Tasks?status=Pending` | Filter tasks by status |
| GET | `/api/Tasks?priority=High` | Filter tasks by priority |
| GET | `/api/Tasks/statistics` | Get task statistics |

---

## Example Create Task Request

```json
{
  "title": "Build Angular UI",
  "description": "Create frontend task page",
  "status": "Pending",
  "priority": "High"
}