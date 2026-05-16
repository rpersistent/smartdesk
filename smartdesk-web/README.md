# SmartDesk.Web

React frontend for the SmartDesk support dashboard.

## Main Areas

- `src/pages`: Route-level screens such as dashboard, tickets, ticket detail, and settings.
- `src/components`: Shared UI components.
- `src/features/tickets`: Ticket list, create ticket form, ticket detail workflow.
- `src/features/dashboard`: Metrics, queues, SLA summary, team workload.
- `src/features/ai`: AI suggestion panel, feedback controls, confidence UI.
- `src/features/sla`: SLA badges, timers, breach warnings.
- `src/features/users`: Agents, requesters, assignments.
- `src/services`: API clients.
- `src/types`: TypeScript DTOs and domain types.
- `src/styles`: Global styles and design tokens.

## Run

```bash
npm install
npm run dev
```

Open `http://localhost:3000`.

The frontend expects the .NET API at `http://localhost:5000`. Override with `VITE_API_URL` if needed.
