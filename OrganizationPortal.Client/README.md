# Organization Portal — клієнт

React + TypeScript + Vite.

## Запуск

1. Запустіть API (`OrganizationPortal.Api`, `dotnet run`).
2. У цьому каталозі: `npm install`, потім `npm run dev`.
3. Відкрийте URL з консолі Vite (зазвичай `http://localhost:5173`).

Запити до `/api` проксуються на `https://localhost:7291` (див. `vite.config.ts`).

## Збірка

```bash
npm run build
```

Результат у каталозі `dist/`.
