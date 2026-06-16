# PeopleFirst HR Dashboard - Angular + .NET 10 Web API

A deployment-ready full-stack sample HR dashboard inspired by a modern SaaS UI.

## Tech Stack
- Angular 20 standalone app
- TypeScript
- Responsive HTML/CSS
- .NET 10 Web API sample backend
- In-memory sample data
- CORS configured for local Angular development

## Features
- Company banner
- Left navigation menu
- Dashboard metrics
- Measure what matters / OKRs
- Employee feedback
- Employee badges
- Recent recognition
- Announcements
- Upcoming events

## Prerequisites
- Node.js 20+
- npm 10+
- .NET 10 SDK

## Run Backend
```bash
cd backend/PeopleFirst.Api
dotnet restore
dotnet run
```

API runs by default on:
- `https://localhost:7244`
- `http://localhost:5244`

Dashboard endpoint:
```bash
GET http://localhost:5244/api/dashboard
```

## Run Frontend
```bash
cd frontend
npm install
npm start
```

Angular runs on:
```bash
http://localhost:4200
```

## Production Build
Frontend:
```bash
cd frontend
npm run build
```

Backend:
```bash
cd backend/PeopleFirst.Api
dotnet publish -c Release -o ./publish
```

## Notes
The Angular app is configured to call:
```ts
http://localhost:5244/api
```

Change this in:
```bash
frontend/src/app/services/dashboard.service.ts
```
