# PsiogNexus – Project Management Platform

PsiogNexus is a project, sprint, and task management platform inspired by Azure DevOps that uses a React single‑page application and reusable .NET 8+ microservices. It supports planning, tracking, approvals, analytics, and notifications across projects and teams.

## Features

- **Microservices architecture** for Projects, Tasks, Sprints, Users/Roles, Notifications, and Analytics, with an optional AI/ML service for predictions and risk alerts.  
- **REST APIs with Swagger** and MySQL as the primary database.  
- **React SPA frontend** showing project boards, sprint views, task lists, approvals, and analytics dashboards.  
- **Advanced workflows** for CRUD operations with multi‑level approvals, conditional routing, and escalation paths.  
- **Notification engine** for task updates, approvals, escalations, and service events.  
- **Real‑time analytics** for velocity, completion rates, and SLA compliance.  
- **Execution logging & audit trail** for all user actions and state transitions.  
- **Containerized deployment** using Docker with a CI/CD pipeline.  
- **Automated tests** covering unit and integration scenarios.

## Solution Structure

The repository is a monorepo containing all backend microservices and the React frontend.
```
PsiogNexus/
├─ PsiogNexus.sln
├─ PsiogNexus.ProjectService/
├─ PsiogNexus.TaskService/
├─ PsiogNexus.SprintService/
├─ PsiogNexus.UserService/
├─ PsiogNexus.NotificationService/
├─ PsiogNexus.AnalyticsService/
├─ PsiogNexus.AimlService/ # optional AI/ML
└─ frontend/ # React SPA
```
Each service is a standalone .NET 8+ Web API with its own `Program.cs`, `appsettings.json`, `Dockerfile`, and test project.

## Technology Stack

- **Backend:** .NET 8+ Web API, Entity Framework Core, MySQL  
- **Frontend:** React (SPA), JavaScript/TypeScript  
- **Integration:** REST/HTTP (can be extended with messaging later)  
- **Auth & Roles:** PsiogNexus.UserService for RBAC  
- **Documentation:** Swagger / OpenAPI for all services  
- **DevOps:** Git, Docker, CI/CD (GitHub Actions or Azure DevOps)

## Getting Started

### Prerequisites

- .NET 8 SDK  
- Node.js and npm  
- MySQL Server and MySQL Workbench  
- Docker Desktop  
- Git

### Backend – Local Setup

1. **Clone the repository**
```
git clone https://github.com/<your-user>/PsiogNexus.git
cd PsiogNexus
```

2. **Configure databases**

- Create MySQL databases for each service (for example `project_service_db`, `task_service_db`, `sprint_service_db`, etc.).  
- Update connection strings in each service’s `appsettings.Development.json`.

3. **Run database migrations** (if you use EF migrations)
```
cd PsiogNexus.ProjectService
dotnet ef database update
```

4. **Run services**

From the solution root:

```
dotnet build

dotnet run --project PsiogNexus.ProjectService
dotnet run --project PsiogNexus.TaskService
dotnet run --project PsiogNexus.SprintService
dotnet run --project PsiogNexus.UserService
dotnet run --project PsiogNexus.NotificationService
dotnet run --project PsiogNexus.AnalyticsService
dotnet run --project PsiogNexus.AimlService   
```


5. **Explore APIs**

Open Swagger for each service:

- `https://localhost:<port>/swagger`

### Frontend – Local Setup
```
cd frontend
npm install
npm start
```

The React SPA runs at `http://localhost:3000` and should be configured (via `.env` or config files) to call the backend service URLs.

## Core Modules

### Project & Sprint Management

- Create, update, and archive projects and associate sprints.  
- Define sprint goals, durations, and capacity.  
- View boards by project, sprint, or assignee with status columns.

### Task & Workflow Engine

- CRUD operations for work items (tasks, bugs, features).  
- Multi‑level approval workflows with configurable rules and conditional routing.  
- Automatic assignment and escalation based on SLA or rules.

### User & Role Service

- Manage users, roles, and permissions.  
- Role‑based access control for APIs and UI.

### Notification Service

- Send notifications for task updates, approvals, comments, and escalations.  
- Support email and/or in‑app channels.

### Analytics & AI/ML (Optional)

- Dashboards for velocity, burn‑down / burn‑up, completion rates, and SLA compliance.  
- Optional AI/ML module for predicting completion time, identifying at‑risk tasks, or sprint risk scores.

## Logging and Audit

- Centralized logging for service requests, errors, and domain events.  
- Audit trail for create / update / delete actions and key state changes.

## Docker and Deployment

Each service and the frontend has a `Dockerfile`, and a `docker-compose.yml` can orchestrate the stack.

### Run with Docker Compose
```
docker-compose build
docker-compose up
```

### CI/CD

Typical pipeline steps:

- Build and test .NET services.  
- Run unit and integration tests.  
- Build the React frontend.  
- Build and push Docker images.  
- Deploy to the target environment (local, Azure, or other free-tier cloud).

## Testing

- **Unit tests:** Domain logic and controllers per service.  
- **Integration tests:** End‑to‑end flows (project creation, sprint planning, approvals, notifications).

Run all tests:
```
dotnet test
```

## Development Workflow

- **Main branches**
  - `master` – stable, production‑ready code  
  - `develop` – active development and integration

- **Feature branches**

  - `feature/<short-description>` – individual features or fixes, merged into `develop` after review.

## Roadmap / Future Enhancements

- Richer AI/ML models for predictive analytics and proactive risk alerts.  
- WebSocket or SignalR for live board and dashboard updates.  
- Integrations with external tools (issue trackers, chat, CI platforms).
