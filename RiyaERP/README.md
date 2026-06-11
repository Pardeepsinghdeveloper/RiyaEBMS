RiyaERP - Starter workspace for a modular ERP using microservices.

This workspace contains:
- Razor Pages frontend (`RiyaERP` project)
- A minimal `AuthService` microservice scaffold (src/AuthService)
- `docker-compose.yml` to run services locally
- Ocelot API Gateway configuration in `ocelot/ocelot.json`

Running locally with Docker
1. Start docker-compose: `docker-compose up --build`
2. The `migrate` service will attempt to apply EF Core migrations for AuthService and EmployeeService at startup.

Databases
- SQL Server is provided by the `mssql` service in `docker-compose.yml`. Connection strings for services point to this host.

Caching and background jobs
- Redis is available via the `redis` service on port 6379. EmployeeService uses Redis for caching.
- Hangfire dashboard is exposed by EmployeeService in development mode; view it at http://localhost:5002/hangfire when running locally.

Next steps to extend:
- Add other microservices (Employee, Inventory, etc.) under `src/`
- Implement EF Core migrations and seed data
- Add JWT authentication and role-based authorization
- Add RabbitMQ for event-driven messaging
- Add Redis and Hangfire
- Add unit and integration tests
