
# ASP.NET Core Student Registration System

## Project Overview
This project is an ASP.NET Core Web Application developed as a machine test. It creates a Student Registration and Login system using Entity Framework Core (Code First) with MS SQL Server.

The application is architected using the Repository-Service Pattern to ensure clean separation of concerns, scalability, and testability.
---
## Key Features
Student Registration: Captures personal details (Name, Age, DOB, Gender, Contact) and login credentials.

Auto-Generated Student ID: Automatically generates a unique custom ID (e.g., STD0001, STD0002) upon registration.

Qualifications Management: Supports adding multiple educational qualifications for a single student.

Security: Passwords are strictly hashed using IPasswordHasher before storage.

Validation: Robust server-side validation using Data Annotations (Age limits, Required fields, Email format).

Architecture: Uses dependency injection to manage Repositories (Data Access Layer) and Services (Business Logic Layer).

##  Technical Stack
Framework: .NET 8.0 (ASP.NET Core)

Database: Microsoft SQL Server

ORM: Entity Framework Core (Code First approach)

Architecture: Layered (Controller -> Service -> Repository -> Database)

##  Project Structure
The solution is organized into specific folders to separate logic:

Controllers/: Handles HTTP requests and returns responses.

Services/: Contains business logic (e.g., calculating Auto-IDs, hashing passwords).

Repositories/: Handles direct database operations (CRUD).

Models/: Database entities (Student, Qualification) and DTOs (RegistrationDto).

Database/: Contains the AppDbContext configuration.

##  Prerequisites
Before running the application, ensure you have the following installed:

.NET 8.0 SDK

Microsoft SQL Server (or SQL Server Express / LocalDB)

SQL Server Management Studio (SSMS) (Optional, for viewing data)

##  Installation & Setup
Step 1: Extract the Project
Unzip the ASPNet_MachineTest_YourName.zip file to your desired location.

Step 2: Configure the Database
Open appsettings.json and ensure the DefaultConnection string points to your local SQL Server instance.

JSON

"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=StudentDB_MachineTest;Trusted_Connection=True;TrustServerCertificate=True;"
}
(Replace YOUR_SERVER_NAME with your actual server name, e.g., . or (localdb)\mssqllocaldb)

Step 3: Run Database Migrations
Open your terminal or Package Manager Console in the project folder and execute the following commands to create the database and tables:

`

# Create the initial migration (if not already present)
`dotnet ef migrations add InitialCreate`

# Apply the migration to create the database
dotnet ef database update
Step 4: Run the Application
Start the application using the following command:

PowerShell

`dotnet run`
The application will start, typically listening on https://localhost:7xxx.

##  How to Use
Registration
Endpoint: POST /api/students (or via the Registration View if configured)

Payload: Sends a JSON object containing FirstName, LastName, Age, Dob, Email, Phone, Username, Password, and a list of Qualifications.

Validation: The server will reject requests if:

Age is not between 18 and 120.

Email is invalid.

Password is less than 6 characters.

Login
Endpoint: POST /api/auth/login

Logic: The system retrieves the user by Username and verifies the provided password against the stored hash using VerifyHashedPassword.

##  Design Decisions (Why I did this)
Why Repository Pattern?

To decouple the business logic from the database access code.

Example: IQualificationRepository defines the contract, and QualificationRepository implements the EF Core logic.

Why Service Layer?

To handle logic like generating the "STDxxxx" ID and hashing passwords, keeping the Controllers "thin".

Why RegistrationDto?

To separate the database entity (Student) from the data received from the client. This allows for specific validation rules (like [Required], [Range]) that apply only during registration.