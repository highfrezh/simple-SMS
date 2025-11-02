# University.API

An ASP.NET Core Web API for managing university data including students, courses, and enrollments. The project follows a clean separation of controllers, services, and repositories on top of Entity Framework Core for persistence and provides rich querying endpoints alongside CRUD operations. Swagger/OpenAPI is enabled out of the box for interactive exploration.

## Features

- **Student management** – create, read, update, delete, and search students by email.
- **Course management** – manage courses with metadata such as credits, department, and descriptions.
- **Enrollment workflows** – enroll students in courses, update grades, and enforce uniqueness (a student cannot be double-enrolled in the same course).
- **Query endpoints** – advanced read-only queries (eager loading, filtering, statistics, pagination) exposed via the `QueryController`.
- **Repository & service layers** – asynchronous abstractions for data access and business logic.
- **Swagger UI** – auto-generated documentation available at `/swagger` when the application runs.

## Tech Stack

- .NET 8 / ASP.NET Core Web API
- Entity Framework Core 9 with SQL Server provider
- SQL Server or LocalDB for persistence
- Swashbuckle (Swagger) for API documentation

## Getting Started

### Prerequisites

- [.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server instance (LocalDB works by default)
- Optional: Entity Framework Core CLI tools (`dotnet tool install --global dotnet-ef`)

### Clone the Project

```bash
git clone https://github.com/highfrezh/simple-SMS.git
cd University.API
```

### Configure the Database

`appsettings.json` ships with two connection strings:

- `DevelopmentConnection` (default): targets `LocalDB` and is used by the application.
- `DefaultConnection`: example connection string targeting a full SQL Server instance.

Update either connection string to match your SQL Server environment if needed.

### Apply Entity Framework Migrations

```bash
# Ensure the tools are available
 dotnet tool restore  # if you use local tools
 # otherwise install globally: dotnet tool install --global dotnet-ef

# Create the database using the existing InitialCreate migration
 dotnet ef database update
```

If you add new entities or relationships later, create additional migrations with:

```bash
dotnet ef migrations add <MigrationName>
dotnet ef database update
```

### Run the API

```bash
dotnet run
```

The API listens on `http://localhost:5291` by default (see console output). Swagger UI is available at `http://localhost:5291/swagger` for interactive testing.

> When iterating locally, stop any previous `dotnet run` instance (Ctrl+C) before rebuilding or running again to avoid file-lock errors on `bin/Debug/net8.0/University.API.exe`.

## Project Structure

```
University.API/
├── Controllers/
│   ├── CoursesController.cs
│   ├── EnrollmentsController.cs
│   ├── QueryController.cs
│   └── StudentsController.cs
├── Data/
│   ├── Repositories/
│   │   ├── CourseRepository.cs
│   │   ├── EnrollmentRepository.cs
│   │   └── StudentRepository.cs
│   └── UniversityDbContext.cs
├── Models/
│   ├── DTOs/ (Create/Update DTOs for Students, Courses, Enrollments)
│   ├── Course.cs
│   ├── Enrollment.cs
│   └── Student.cs
├── Services/
│   ├── CourseService.cs
│   ├── EnrollmentService.cs
│   ├── QueryService.cs
│   └── StudentService.cs
├── Migrations/
├── Program.cs
└── University.API.csproj
```

## Key Endpoints (summary)

| Area        | HTTP Verb & Route                               | Description |
|-------------|--------------------------------------------------|-------------|
| Students    | `GET /api/students`                             | List students |
|             | `GET /api/students/{id}`                        | Student details |
|             | `POST /api/students`                            | Create student |
|             | `PUT /api/students/{id}`                        | Update student |
|             | `DELETE /api/students/{id}`                     | Delete student |
|             | `GET /api/students/search?email={value}`        | Search by email |
| Courses     | Similar CRUD endpoints under `/api/courses`     | Manage courses |
| Enrollments | `/api/enrollments` (CRUD, plus filters)         | Manage enrollments |
| Query       | `/api/query/...` routes                         | Aggregated and advanced queries |

Refer to Swagger UI for complete request/response schemas.

## Development Notes

- The project enables `ReferenceHandler.IgnoreCycles` to serialize navigation graphs without circular reference issues.
- Nullable reference types are enabled; consider adding `required` or default initializers to eliminate CS8618 warnings as you extend the models.
- Repository and service layers encapsulate EF Core, keeping controllers lean.

## Future Enhancements (ideas)

- Authentication/authorization (e.g., JWT) to protect endpoints.
- Unit/integration test suite (xUnit + WebApplicationFactory) for validating services and controllers.
- Seed scripts or data factories for demo environments.
- Caching for heavy query endpoints (e.g., statistics).

## License

This project does not currently include an explicit license. Add one before distributing the code.
