#!/usr/bin/env bash
set -e

echo "Running migrations for services"

dotnet ef database update --project src/AuthService --startup-project src/AuthService || true
dotnet ef database update --project src/EmployeeService --startup-project src/EmployeeService || true

echo "Migrations completed"
