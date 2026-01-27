
This project is was made for educational purposes, the skeleton was written by github copilot.
The bug fixes and adjusments, were made by human - reading and understanding the code and environment.
A native (?) mssql local server, was used for db.
The following was written by AI, and was review and approved by human.
 ------- 
# Name List Application
A full-stack .NET application with an ASP.NET Core Web API backend and Blazor WebAssembly frontend for managing a list of names with CRUD operations.

## Project Structure

```
NameListApp/
├── NameListAPI/          # ASP.NET Core Web API
│   ├── Controllers/      # API endpoints
│   ├── Data/             # Database context and repository
│   ├── Models/           # Data models
│   └── Program.cs        # Configuration
├── NameListClient/       # Blazor WebAssembly frontend
│   ├── Pages/            # Razor pages
│   ├── Services/         # API client service
│   ├── Models/           # Client-side models
│   └── wwwroot/          # Static files
└── NameListApp.sln       # Solution file
```

## Features

- **View Names**: Display all names in a table
- **Add Name**: Create new names with First Name, Last Name, and optional Email
- **Edit Name**: Update existing names
- **Delete Name**: Remove names from the list
- **Responsive UI**: Bootstrap 5 for mobile-friendly design
- **Data Validation**: Input validation on both client and server

## Technologies

- **.NET 8.0**
- **ASP.NET Core Web API**
- **Blazor WebAssembly**
- **Entity Framework Core**
- **SQL Server (LocalDB)**
- **Bootstrap 5**

## Prerequisites

- .NET 8.0 SDK installed
- SQL Server LocalDB (comes with Visual Studio)
- Visual Studio Code or Visual Studio

## Setup & Installation

### 1. Navigate to the project folder

```bash
cd c:\Users\Yoga\Desktop\nn\Software\net\NameListApp
```

### 2. Restore NuGet packages

```bash
dotnet restore
```

### 3. Build the solution

```bash
dotnet build
```

## Running the Application

### Start the API Backend

Open a terminal and run:

```bash
cd NameListAPI
dotnet run
```

The API will start at `https://localhost:7000`

**Swagger Documentation**: `https://localhost:7000/swagger`

### Start the Frontend (in a separate terminal)

```bash
cd NameListClient
dotnet run
```

The frontend will start at `https://localhost:7001`

Access the application at: `https://localhost:7001`

## API Endpoints

### GET /api/names
Get all names

### GET /api/names/{id}
Get a specific name by ID

### POST /api/names
Create a new name
```json
{
  "firstName": "John",
  "lastName": "Doe",
  "email": "john@example.com"
}
```

### PUT /api/names/{id}
Update an existing name
```json
{
  "firstName": "Jane",
  "lastName": "Doe",
  "email": "jane@example.com"
}
```

### DELETE /api/names/{id}
Delete a name

## Database

The application uses SQL Server LocalDB with automatic database creation. The connection string is configured in `NameListAPI\Program.cs`:

```
Server=(localdb)\\mssqllocaldb;Database=NameListDb;Integrated Security=true;
```

The database is automatically created and seeded on first run.

## Project Architecture

### Backend (NameListAPI)
- **Model**: `Name` class with properties (Id, FirstName, LastName, Email, CreatedAt)
- **DbContext**: `NameListContext` manages database operations
- **Repository**: `NameRepository` implements `INameRepository` for data access
- **Controller**: `NamesController` provides REST endpoints
- **Program.cs**: Configures services, CORS, and database

### Frontend (NameListClient)
- **Pages/Index.razor**: Main page listing all names
- **Pages/AddEditName.razor**: Form for adding/editing names
- **Services/NameService**: HttpClient service for API communication
- **Program.cs**: Configures Blazor WebAssembly and services

## CORS Configuration

The API is configured to accept requests from:
- `https://localhost:7001`
- `http://localhost:5001`

This allows the frontend to communicate with the backend.

## Troubleshooting

### Port Already in Use
If ports 7000 or 7001 are in use, modify the `launchSettings.json` in each project's Properties folder.

### Database Connection Issues
Ensure SQL Server LocalDB is installed and running. You can check with:
```bash
sqlcmd -S (localdb)\mssqllocaldb
```

### CORS Errors
If you see CORS errors, verify:
1. The API is running on `https://localhost:7000`
2. The frontend is making requests to the correct API URL
3. CORS policy is enabled in `Program.cs`

## Future Enhancements

- Add authentication/authorization
- Implement pagination
- Add search and filter functionality
- Email validation
- Duplicate name checking
- Database migrations with EF Core
- Unit and integration tests
- Docker containerization

## License

This project is provided as-is for educational purposes.
