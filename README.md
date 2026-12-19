# Credit Applications Manager

Full-stack mini project for a savings and credit cooperative: an **ASP.NET Core Web API (.NET 10)** and a **Vue 3 + TypeScript** frontend to list and register credit applications. Input is validated on the server, and the frontend checks in real time whether the monthly installment exceeds 40% of the member's income.

![Applications list and form](docs/screenshots/lista-y-formulario.png)

## Features

- List credit applications in a table.
- Register a new application with a form.
- Live estimate of the monthly installment, with a warning (and a disabled submit button) when it exceeds 40% of income.
- Server-side validation with clear messages, returned in a single standard format.
- Interactive API documentation with Swagger UI.

![Live validation](docs/screenshots/validacion-en-vivo.png)

> **Domain terms are in Spanish on purpose:** *solicitud de crédito* = credit application, *socio* = cooperative member, *monto* = amount, *plazo* = term (months), *ingresos* = income, *cuota* = installment.

## Tech stack

| Layer | Technology |
|---|---|
| Backend | C#, ASP.NET Core Web API (.NET 10), Swagger UI |
| Frontend | Vue 3 (Composition API, `<script setup>`), TypeScript, Vite |
| Version control | Git, GitLab |

## Getting started

**Requirements:** .NET 10 SDK, Node.js (LTS) and Git.

```powershell
git clone https://gitlab.com/renny_gasal/mini-gestor-creditos.git
cd mini-gestor-creditos
```

**1. Backend** (terminal 1):

```powershell
cd backend/SolicitudesApi
dotnet run
```

The API runs at `http://localhost:5241` and Swagger UI at `http://localhost:5241/swagger`.

**2. Frontend** (terminal 2):

```powershell
cd frontend
npm install
npm run dev
```

Open `http://localhost:5173`. The frontend must use this port, because it is the only origin allowed by the API's CORS policy.

## API

| Method | Route | Responses |
|---|---|---|
| `GET` | `/api/solicitudes` | `200` with the list |
| `POST` | `/api/solicitudes` | `201` created, `400` with validation errors |

![Swagger UI](docs/screenshots/swagger.png)

## Validation rules

| Field | Rule |
|---|---|
| `nombreSocio` | Required, 3 to 100 characters |
| `ingresosMensuales` | Between 0.01 and 1,000,000 |
| `monto` | Between 100 and 100,000 |
| `plazoMeses` | Between 1 and 120 |

**40% rule:** the monthly installment (`monto / plazoMeses`) must not exceed 40% of monthly income. The frontend computes it while the user types; the backend checks it again and responds `400` if it is not met. The `id` is always assigned by the server.

## Design decisions

- **`decimal` for money.** `double` stores numbers in binary and cannot represent values like 0.1 exactly. `decimal` is base 10, so it avoids rounding errors. JavaScript numbers are doubles, so figures shown in the browser are estimates and the backend decides.
- **Validation on both sides.** The frontend gives immediate feedback; the backend is the one that decides, because requests can bypass the UI (for example, sending a `POST` from the browser console).
- **Business rule inside the model.** `EsApta()` and `CalcularCuotaMaxima()` live in `SolicitudCredito`, so the 40% limit has a single source of truth in the backend.
- **One error format.** Both attribute validation and the 40% rule use `ValidationProblem`, so the frontend handles a single JSON shape.
- **In-memory list with `static` + `lock`.** A new controller is created per request, so shared data must be `static`; `lock` protects concurrent writes and Id generation.
- **Frontend separation of concerns.** `api/` (HTTP calls), `utils/` (pure calculations), `types/` (data contracts) and `App.vue` (UI).
- **CORS** restricted to `http://localhost:5173`.

## Limitations and future improvements

| Limitation | How I would address it |
|---|---|
| Data lives in memory and is lost on restart | Entity Framework Core with SQL Server (or SQLite): `DbContext`, connection string, migrations |
| The installment is simple (`amount / term`) and has no interest | Use an amortization formula with an interest rate |
| The 40% limit is duplicated in C# and TypeScript | Expose it from the API (or configuration) and read it from the frontend |
| No automated tests |
| No authentication |

## Git workflow

Feature branches (`feature/backend-dotnet`, `feature/frontend-vue`) merged into `main` with `--no-ff`, [Conventional Commits](https://www.conventionalcommits.org/) messages, and a merge conflict that was provoked and resolved on purpose to practice.

## Repository structure

```text
backend/SolicitudesApi/   API: Controllers, Models, Program.cs
frontend/src/             Vue app: api/, types/, utils/, App.vue
docs/screenshots/         Images used in this README
```