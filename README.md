# Student Management System - Full Stack Application

A complete full-stack application for managing student records with a C# .NET 6 API backend and Angular frontend.

## Project Structure

```
StudentAPI/
├── Models/
│   └── Student.cs
├── Data/
│   └── StudentDbContext.cs
├── appsettings.json
├── Program.cs
└── StudentAPI.csproj

StudentAngularApp/
├── src/
│   ├── app/
│   │   ├── components/
│   │   │   ├── student-form/
│   │   │   └── student-list/
│   │   ├── services/
│   │   │   └── student.service.ts
│   │   ├── validators/
│   │   │   └── custom.validators.ts
│   │   ├── app.component.*
│   │   └── app.module.ts
│   ├── main.ts
│   ├── index.html
│   └── styles.css
├── angular.json
├── tsconfig.json
└── package.json
```

## Database Setup

### Prerequisites
- Microsoft SQL Server v18.12.1 installed

### Create Database and Table

Run this SQL script in SQL Server Management Studio:

```sql
-- Create Database
CREATE DATABASE StudentDb;
USE StudentDb;

-- Create Student Table
CREATE TABLE Students (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name VARCHAR(50) NOT NULL,
    DOB DATETIME NOT NULL,
    TotalMarks INT NOT NULL,
    CGPA FLOAT NOT NULL,
    Mobile VARCHAR(10) NOT NULL,
    [Address] VARCHAR(250) NULL,
    Email VARCHAR(50) NOT NULL,
    Course VARCHAR(10) NOT NULL,
    GraduationYear VARCHAR(4) NOT NULL
);
```

## API Setup & Run

### Prerequisites
- .NET 6 SDK installed

### Steps

1. Navigate to the StudentAPI directory:
```bash
cd StudentAPI
```

2. Restore dependencies:
```bash
dotnet restore
```

3. Update the connection string in `appsettings.json` if needed (default uses localhost with Windows authentication)

4. Run the API:
```bash
dotnet run
```

The API will start on `https://localhost:5001` or `http://localhost:5000`

### API Endpoints

- **GET** `/api/students` - Get all students
- **GET** `/api/students/{id}` - Get student by ID
- **POST** `/api/students` - Create new student
- **PUT** `/api/students/{id}` - Update student
- **DELETE** `/api/students/{id}` - Delete student

## Angular Frontend Setup & Run

### Prerequisites
- Node.js (v14 or higher)
- Angular CLI installed globally: `npm install -g @angular/cli`

### Steps

1. Navigate to the StudentAngularApp directory:
```bash
cd StudentAngularApp
```

2. Install dependencies:
```bash
npm install
```

3. Update the API URL in `src/app/services/student.service.ts` if needed (default: `http://localhost:5000`)

4. Start the development server:
```bash
npm start
```

The application will be available at `http://localhost:4200`

## Form Validations

### Frontend Validations Implemented:

| Field | Validation |
|-------|-----------|
| ID | Read-only, auto-generated |
| Name | Alphabets only |
| DOB | Past dates only, no future dates |
| Total Marks | Numeric values only |
| CGPA | Numeric/Decimal values |
| Mobile | Exactly 10 digits |
| Email | Valid email format |
| Course | Alphabets only |
| Graduation Year | Past years only (4 digits) |
| Address | Optional field |

## Features

1. **Create Student** - Add new student records with full validation
2. **View Students** - List all students in a table format
3. **Edit Student** - Update existing student information
4. **Delete Student** - Remove student records with confirmation
5. **Form Validation** - Real-time validation with error messages
6. **Responsive Design** - Works on desktop and mobile devices
7. **CORS Support** - API configured to accept requests from Angular frontend

## Running Both Services

For development workflow:

**Terminal 1 - Start API:**
```bash
cd StudentAPI
dotnet run
```

**Terminal 2 - Start Angular Frontend:**
```bash
cd StudentAngularApp
npm start
```

## Technology Stack

### Backend
- C# .NET 6
- Entity Framework Core
- Microsoft SQL Server
- ASP.NET Core Minimal APIs

### Frontend
- Angular 14
- TypeScript
- Reactive Forms
- RxJS
- CSS3

## Notes

- The API uses CORS policy allowing requests from `http://localhost:4200`
- Database is automatically created on first API run if it doesn't exist
- All timestamps use DateTime format
- Mobile numbers are stored as VARCHAR and validated to be exactly 10 digits
- CGPA uses float type with 2 decimal places precision
