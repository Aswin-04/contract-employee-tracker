# Contract Employee Tracker (CET)

Contract Employee Tracker (CET) is a multi-application employee management system built to demonstrate three different ASP.NET Core application styles and three different authentication approaches.

The solution contains:

- **CETApp** — ASP.NET Core MVC application using **Session**
- **CETPortal** — ASP.NET Core MVC application using **Cookie Authentication**
- **CETApi** — ASP.NET Core Web API using **JWT Bearer Authentication**
- **CETClient** — React + Vite SPA consuming CETApi
- **DataAccess** — shared class library responsible for database access, EF Core, entities, repositories, and migrations

The three applications provide the same core CET domain from different architectural/authentication perspectives.

---

## 1. Solution Architecture

```text
                         ┌──────────────────────┐
                         │      SQL Server       │
                         │       CET DB          │
                         └──────────┬───────────┘
                                    │
                                    │ EF Core
                                    ▼
                         ┌──────────────────────┐
                         │      DataAccess       │
                         │                      │
                         │  CETDbContext        │
                         │  Entities            │
                         │  Repositories        │
                         │  Exceptions          │
                         │  Migrations           │
                         └──────┬───────┬───────┘
                                │       │
                    ┌───────────┘       └────────────┐
                    ▼                                ▼
             ┌─────────────┐                  ┌─────────────┐
             │   CETApp    │                  │  CETPortal  │
             │ ASP.NET MVC │                  │ ASP.NET MVC │
             │  Session    │                  │   Cookies   │
             └─────────────┘                  └─────────────┘

                         ┌──────────────────────┐
                         │       CETApi         │
                         │   ASP.NET Web API    │
                         │       JWT            │
                         └──────────┬───────────┘
                                    │ HTTP/JSON
                                    ▼
                         ┌──────────────────────┐
                         │      CETClient       │
                         │ React + Vite +       │
                         │ React Router         │
                         └──────────────────────┘
```

### Core idea

`DataAccess` is the shared backend data layer.

Neither `CETApp`, `CETPortal`, nor `CETApi` creates its own `DbContext` or repository implementation. Each application references the `DataAccess` project and consumes its repository interfaces through dependency injection.

```text
CETApp    ───────┐
CETPortal ───────┼──► DataAccess ───► EF Core ───► SQL Server
CETApi    ───────┘
```

This keeps database-related code centralized instead of duplicating it across applications.

---

# 2. Projects

## CETApp

`CETApp` is the first ASP.NET Core MVC implementation.

It uses:

- ASP.NET Core MVC
- Razor Views
- ViewModels
- Session-based authentication state
- Shared `DataAccess`

Authentication state is stored in ASP.NET Core Session.

```text
Browser
   │
   ▼
CETApp Controller
   │
   ▼
Repository
   │
   ▼
DataAccess
   │
   ▼
SQL Server
```

### Session authentication

During login:

```csharp
HttpContext.Session.SetInt32("UserId", user.UserId);
HttpContext.Session.SetString("Email", user.Email);
```

The application later checks these session values to determine whether the user is logged in.

Logout clears the session:

```csharp
HttpContext.Session.Clear();
```

### Important characteristic

CETApp uses:

```csharp
builder.Services.AddSession();
```

and:

```csharp
app.UseSession();
```

There is no JWT involved in CETApp.

---

# 3. CETPortal

`CETPortal` is another ASP.NET Core MVC implementation, but authentication is implemented using ASP.NET Core's built-in **Cookie Authentication**.

It uses:

- ASP.NET Core MVC
- Razor Views
- ViewModels
- Cookie Authentication
- `[Authorize]`
- `[AllowAnonymous]`
- Claims
- Shared `DataAccess`

Authentication is configured with:

```csharp
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/User/Login";
    });
```

### Cookie authentication flow

After validating credentials, CETPortal creates claims:

```text
User
 │
 ├── UserId
 └── Email
       │
       ▼
ClaimsIdentity
       │
       ▼
ClaimsPrincipal
       │
       ▼
SignInAsync()
       │
       ▼
Authentication Cookie
```

The browser stores the authentication cookie.

On subsequent requests, ASP.NET Core reads the cookie and reconstructs the authenticated `User`.

The application can then use:

```csharp
User.Identity.IsAuthenticated
```

or claims such as:

```csharp
User.FindFirst(ClaimTypes.Email)
```

### Authorization

The controller uses:

```csharp
[Authorize]
```

while login and registration are explicitly available anonymously:

```csharp
[AllowAnonymous]
```

### Logout

Logout calls:

```csharp
await HttpContext.SignOutAsync(
    CookieAuthenticationDefaults.AuthenticationScheme
);
```

This removes the authentication cookie.

---

# 4. CETApi

`CETApi` is the REST API backend.

It uses:

- ASP.NET Core Web API
- Controllers
- DTOs
- JWT Bearer Authentication
- Entity Framework Core through `DataAccess`
- Swagger/OpenAPI
- CORS

The API exposes endpoints for:

- Registration
- Login
- User profile
- Employee listing
- Employee details
- Employee creation
- Employee editing
- Employee deletion
- Employee searching

---

# 5. CETClient

`CETClient` is the React frontend for `CETApi`.

Technology:

- React
- Vite
- React Router
- Bootstrap
- JavaScript
- Context API

Main structure:

```text
src/
├── components/
│   ├── Footer.jsx
│   ├── FormField.jsx
│   └── Navbar.jsx
│
├── context/
│   └── AuthProvider.jsx
│
├── middlewares/
│   └── authMiddleware.js
│
├── pages/
│   ├── auth/
│   │   ├── Login.jsx
│   │   └── Register.jsx
│   │
│   ├── employee/
│   │   ├── Index.jsx
│   │   ├── EmployeeDetails.jsx
│   │   ├── CreateEmployee.jsx
│   │   ├── EditEmployee.jsx
│   │   └── DeleteEmployee.jsx
│   │
│   └── user/
│       └── Profile.jsx
│
├── router/
│   └── router.js
│
├── services/
│   └── api.js
│
├── App.jsx
├── main.jsx
└── index.css
```

---

# 6. CETClient Layout

`App.jsx` acts as the common application layout.

```text
App
│
├── Navbar
│
├── main
│    └── Outlet
│         └── Current Route
│
└── Footer
```

Conceptually:

```jsx
<div className="d-flex flex-column min-vh-100">
    <Navbar />

    <main className="flex-grow-1">
        <Outlet />
    </main>

    <Footer />
</div>
```

This gives all pages a common Navbar and Footer while React Router renders the current page inside `Outlet`.

---

# 7. React Routing

Routes are organized into public and protected sections.

```text
/login
/register

/profile
/
/employees
/employees/:id
/employees/create
/employees/:id/edit
/employees/:id/delete
```

Protected routes use `authMiddleware`.

```text
                    Router
                       │
              ┌────────┴────────┐
              │                 │
           Public            Protected
              │                 │
       Login/Register     authMiddleware
                                │
                                ▼
                         Employee/Profile
```

The middleware checks for a token:

```js
const token = localStorage.getItem("token");

if (!token) {
    throw redirect("/login");
}
```

---

# 8. Authentication: Three Implementations

One of the main purposes of this solution is demonstrating three common authentication approaches.

## 8.1 CETApp — Session Authentication

```text
Browser
   │
   │ Login
   ▼
CETApp
   │
   ▼
Validate credentials
   │
   ▼
Session
 ┌───────────────┐
 │ UserId        │
 │ Email         │
 └───────────────┘
```

CETApp stores authentication information in ASP.NET Core Session:

```csharp
HttpContext.Session.SetInt32("UserId", user.UserId);
HttpContext.Session.SetString("Email", user.Email);
```

Protected actions manually check session values.

Logout:

```csharp
HttpContext.Session.Clear();
```

### Characteristics

- Server-side session state
- Simple for traditional MVC applications
- Browser communicates directly with the MVC application
- No JWT is sent to the client
- Authentication state is maintained by the server-side session

---

## 8.2 CETPortal — Cookie Authentication

```text
Browser
   │
   │ Login
   ▼
CETPortal
   │
   ▼
Validate credentials
   │
   ▼
ClaimsIdentity
   │
   ▼
SignInAsync()
   │
   ▼
Authentication Cookie
```

CETPortal uses ASP.NET Core's authentication middleware.

The cookie represents the authenticated session.

The server automatically authenticates requests using the cookie.

Controllers can use:

```csharp
[Authorize]
```

and:

```csharp
User.Identity.IsAuthenticated
```

Claims are used for identity information:

```csharp
User.FindFirst(ClaimTypes.Email)
User.FindFirst(ClaimTypes.NameIdentifier)
```

Logout:

```csharp
SignOutAsync(
    CookieAuthenticationDefaults.AuthenticationScheme
);
```

### Characteristics

- Authentication handled by ASP.NET Core authentication middleware
- Browser stores an authentication cookie
- Claims are contained in the authentication principal
- `[Authorize]` provides clean authorization
- Very suitable for server-rendered MVC applications

---

## 8.3 CETClient + CETApi — JWT Authentication

The React client uses JWT authentication against `CETApi`.

```text
React
  │
  │ POST /api/auth/login
  ▼
CETApi
  │
  │ Validate credentials
  ▼
JWT generated
  │
  ▼
React receives token
  │
  ▼
localStorage
```

The JWT contains claims such as:

```csharp
ClaimTypes.NameIdentifier
ClaimTypes.Email
```

and has an expiration time:

```csharp
expires: DateTime.UtcNow.AddMinutes(30)
```

CETApi validates the JWT using:

```csharp
AddJwtBearer(...)
```

with:

- Issuer validation
- Audience validation
- Lifetime validation
- Signing-key validation

Protected API controllers use:

```csharp
[Authorize]
```

### React sends the JWT

For protected requests:

```http
Authorization: Bearer <JWT>
```

For example:

```js
headers: {
    "Content-Type": "application/json",
    Authorization: `Bearer ${token}`
}
```

### Characteristics

- Stateless API authentication
- Token-based
- Suitable for SPA/API architecture
- API does not maintain a traditional server-side session for the React client
- JWT carries identity claims
- Token expiration is validated by the API

---

# 9. Authentication Comparison

| Application | Authentication | Where state is maintained | Main mechanism |
|---|---|---|---|
| CETApp | Session | Server-side session | `HttpContext.Session` |
| CETPortal | Cookie | Authentication cookie + server middleware | `SignInAsync()` |
| CETClient + CETApi | JWT | Client token + API validation | `Authorization: Bearer` |

### Conceptual difference

```text
CETApp
Request → Session ID → Server Session → User


CETPortal
Request + Cookie → ASP.NET Authentication Middleware → ClaimsPrincipal


CETClient
Request + JWT → JWT Middleware → ClaimsPrincipal
```

The three approaches solve the same authentication problem, but the state is carried differently.

---

# 10. JWT Login Flow in Detail

The React login process is:

```text
1. User enters email/password
          │
          ▼
2. Login.jsx
          │
          ▼
3. loginApi(email, password)
          │
          ▼
4. POST /api/auth/login
          │
          ▼
5. AuthController
          │
          ▼
6. IUserRepository.ValidateUser()
          │
          ▼
7. DataAccess → SQL Server
          │
          ▼
8. User validated
          │
          ▼
9. AuthController generates JWT
          │
          ▼
10. API returns:
      {
        token,
        user
      }
          │
          ▼
11. React stores token
          │
          ▼
12. AuthProvider stores user
          │
          ▼
13. Navigate to /
```

---

# 11. API Request Flow

A protected employee request follows:

```text
React Page
   │
   │ getEmployees()
   ▼
api.js
   │
   │ Authorization: Bearer JWT
   ▼
CETApi
   │
   ▼
JWT Authentication Middleware
   │
   ├── Invalid → 401
   │
   └── Valid
        │
        ▼
EmployeeController
        │
        ▼
IEmployeeRepository
        │
        ▼
EmployeeRepository
        │
        ▼
CETDbContext
        │
        ▼
SQL Server
```

The response then travels back:

```text
SQL Server
   ↓
CETDbContext
   ↓
Repository
   ↓
Controller
   ↓
JSON
   ↓
fetch()
   ↓
api.js
   ↓
React component
   ↓
UI
```

---

# 12. DataAccess Architecture

`DataAccess` is the shared persistence layer.

```text
DataAccess/
├── Data/
│   └── CETDbContext.cs
│
├── Entities/
│   ├── Employee.cs
│   └── User.cs
│
├── Exceptions/
│   ├── EmployeeNotFoundException.cs
│   └── UserNotFoundException.cs
│
├── Repositories/
│   ├── IEmployeeRepository.cs
│   ├── EmployeeRepository.cs
│   ├── IUserRepository.cs
│   └── UserRepository.cs
│
└── Migrations/
```

---

# 13. Entities

The database entities are located in `DataAccess.Entities`.

## User

```text
User
├── UserId
├── FirstName
├── LastName
├── Email
└── Password
```

## Employee

```text
Employee
├── EmployeeId
├── FullName
├── Address
├── Phone
├── Company
├── JoinDate
├── Experience
├── CareerLevel
├── Skill
├── OffShoreStartDate
└── OffShoreEndDate
```

These entities are shared by all backend applications.

---

# 14. DbContext

`CETDbContext` represents the database session used by Entity Framework Core.

```csharp
public DbSet<User> Users { get; set; }
public DbSet<Employee> Employees { get; set; }
```

It also contains database configuration such as:

- Required fields
- Maximum lengths
- Unique email index
- Decimal precision
- Entity properties

For example:

```csharp
user.HasIndex(u => u.Email)
    .IsUnique();
```

and:

```csharp
employee.Property(e => e.Experience)
    .HasPrecision(4, 2);
```

---

# 15. Repository Pattern

The applications do not directly perform database operations.

Instead:

```text
Controller
    ↓
IRepository
    ↓
Repository
    ↓
CETDbContext
    ↓
Database
```

## Employee repository

`IEmployeeRepository` exposes:

```csharp
void AddEmployee(Employee employee);
List<Employee> GetAllEmployees();
void UpdateEmployee(Employee employee);
void DeleteEmployee(int id);
Employee? GetEmployeeById(int id);
List<Employee> SearchEmployees(string searchTerm);
```

`EmployeeRepository` implements these operations.

## User repository

`IUserRepository` exposes:

```csharp
User? ValidateUser(string email, string password);
void RegisterUser(User user);
User? GetUser(string email);
void UpdateUser(User user);
```

`UserRepository` implements the database operations.

---

# 16. Dependency Injection

Each backend application registers the same repositories.

For example, CETApi:

```csharp
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
```

The controllers then request interfaces through constructors:

```csharp
public EmployeeController(
    IEmployeeRepository employeeRepository)
{
    _employeeRepository = employeeRepository;
}
```

This means the controller depends on the abstraction:

```text
EmployeeController
       │
       ▼
IEmployeeRepository
       │
       ▼
EmployeeRepository
```

rather than directly creating:

```csharp
new EmployeeRepository(...)
```

---

# 17. DTO Layer in CETApi

The API uses DTOs to define request and response contracts.

Examples:

```text
DTOs/
├── EmployeeListResponseDto.cs
├── EmployeeRequestDto.cs
├── EmployeeResponseDto.cs
├── LoginDto.cs
├── LoginResponseDto.cs
├── RegisterDto.cs
├── UpdateUserRequestDto.cs
└── UserProfileResponseDto.cs
```

The DTO layer prevents API contracts from being tightly coupled to database entities.

Conceptually:

```text
HTTP JSON
   ↓
DTO
   ↓
Controller
   ↓
Entity
   ↓
Repository
   ↓
Database
```

---

# 18. Validation

Validation occurs at the API boundary using Data Annotations.

For example:

```csharp
[Required]
[StringLength(50)]
public string FullName { get; set; }
```

Phone validation:

```csharp
[RegularExpression(
    @"^[6-9][0-9]{9}$",
    ErrorMessage = "Enter a valid 10-digit Indian mobile number."
)]
```

Experience validation:

```csharp
[Range(1, 99.99)]
public decimal Experience { get; set; }
```

ASP.NET Core automatically produces validation responses for invalid DTOs.

The React client maps those validation errors to individual `FormField` components.

---

# 19. React API Service Layer

All HTTP communication with CETApi is centralized in:

```text
CETClient/src/services/api.js
```

It contains functions such as:

```text
loginApi()
registerApi()

getEmployees()
getEmployeeDetails()

createEmployee()
editEmployee()
deleteEmployee()

editProfile()
```

Instead of placing `fetch()` directly inside every component, pages call these service functions.

Example:

```text
Index.jsx
    ↓
getEmployees()
    ↓
api.js
    ↓
fetch()
    ↓
CETApi
```

---

# 20. ApiError

The client defines a common error type:

```js
class ApiError extends Error {
    constructor(message, status, validationErrors = {}) {
        super(message);
        this.status = status;
        this.validationErrors = validationErrors;
    }
}
```

This allows components to distinguish:

```text
message
status
validationErrors
```

For example:

```js
catch (error) {
    setError(error.message);
    setValidationErrors(error.validationErrors);
}
```

---

# 21. Employee CRUD Flow

## Create

```text
CreateEmployee
    ↓
createEmployee(employee)
    ↓
POST /api/employee
    ↓
EmployeeController
    ↓
IEmployeeRepository.AddEmployee()
    ↓
SQL Server
```

## Read/List

```text
Index
    ↓
getEmployees()
    ↓
GET /api/employee
    ↓
Repository.GetAllEmployees()
```

## Details

```text
EmployeeDetails
    ↓
useParams() → id
    ↓
getEmployeeDetails(id)
    ↓
GET /api/employee/{id}
```

## Update

```text
EditEmployee
    ↓
getEmployeeDetails(id)
    ↓
Populate form
    ↓
editEmployee(id, employee)
    ↓
PUT /api/employee/{id}
```

## Delete

```text
DeleteEmployee
    ↓
getEmployeeDetails(id)
    ↓
Show confirmation
    ↓
deleteEmployee(id)
    ↓
DELETE /api/employee/{id}
```

---

# 22. Profile Flow

The React profile page calls:

```text
PUT /api/user/profile
```

with:

```json
{
  "firstName": "...",
  "lastName": "...",
  "password": "..."
}
```

The API extracts the authenticated user's ID from the JWT:

```csharp
User.FindFirstValue(ClaimTypes.NameIdentifier)
```

Then constructs a `User` entity and passes it to:

```text
IUserRepository.UpdateUser()
```

The important point is that the client does **not** choose which user's profile to update by sending a user ID. The authenticated identity comes from the JWT claims.

---

# 23. Error Handling

The applications follow different error handling mechanisms.

### CETApp

Uses:

- `ModelState`
- `TempData`
- redirects
- MVC views

### CETPortal

Uses:

- `ModelState`
- `TempData`
- HTTP authorization behavior
- MVC views

### CETApi

Uses HTTP status codes and JSON responses.

Examples:

```text
200 OK
400 Bad Request
401 Unauthorized
404 Not Found
409 Conflict
500 Internal Server Error
```

Example:

```json
{
  "message": "Invalid email or password."
}
```

Validation responses can contain:

```json
{
  "errors": {
    "Email": [
      "The Email field is required."
    ],
    "Password": [
      "The Password field is required."
    ]
  }
}
```

---

# 24. Search

Employee search is implemented in the shared `DataAccess` repository.

`EmployeeRepository.SearchEmployees()` calls the SQL Server stored procedure:

```text
DataAccess/Scripts/SearchEmployees.sql
```

using:

```csharp
FromSqlInterpolated(...)
```

This keeps the search implementation inside the shared data-access layer rather than duplicating it in each application.

---

# 25. Database Migrations

Entity Framework Core migrations are stored in:

```text
DataAccess/Migrations/
```

The database model is therefore maintained centrally with `DataAccess`.

Typical commands:

```bash
dotnet ef migrations add MigrationName
dotnet ef database update
```

The exact EF tooling command should be run against the `DataAccess` project/context when creating or applying migrations.

---

# 26. Configuration

Each ASP.NET Core application has its own configuration files:

```text
CETApp/appsettings.json
CETPortal/appsettings.json
CETApi/appsettings.json
```

The database connection is configured through:

```text
DefaultConnectionString
```

CETApi additionally contains JWT configuration:

```text
Jwt:
  Key
  Issuer
  Audience
```

The React client gets the API base URL from Vite environment configuration:

```js
import.meta.env.VITE_API_BASE_URL
```

Do not commit real secrets or production credentials to source control.

---

# 27. CORS

CETApi allows the React development server:

```text
http://localhost:5173
```

through an ASP.NET Core CORS policy.

This is required because CETClient and CETApi run as separate origins during development.

```text
CETClient
http://localhost:5173
        │
        │ Cross-origin HTTP
        ▼
CETApi
https://localhost:xxxx
```

---

# 28. Swagger

CETApi enables Swagger/OpenAPI during development.

The API also defines a Bearer security scheme so JWT-protected endpoints can be tested through Swagger.

Conceptually:

```text
Swagger
   │
   ├── Login
   │     ↓
   │   Copy JWT
   │
   └── Authorize
         ↓
      Bearer JWT
         ↓
   Protected endpoints
```

---

# 29. Why DataAccess Is Shared

Without the shared `DataAccess` project, each backend application could end up duplicating:

```text
CETApp
 ├── DbContext
 ├── UserRepository
 └── EmployeeRepository

CETPortal
 ├── DbContext
 ├── UserRepository
 └── EmployeeRepository

CETApi
 ├── DbContext
 ├── UserRepository
 └── EmployeeRepository
```

Instead, the solution centralizes these responsibilities:

```text
                  DataAccess
                      │
       ┌──────────────┼──────────────┐
       ▼              ▼              ▼
    CETApp        CETPortal        CETApi
```

Benefits:

- No duplicated repository implementations
- One database model
- One EF Core configuration
- One migration history
- Consistent database behavior
- Shared domain entities
- Easier maintenance

---

# 30. Separation of Responsibilities

The solution can be viewed as these layers:

```text
┌─────────────────────────────────────────────┐
│ Presentation                                │
│                                             │
│ CETApp / CETPortal / CETClient               │
└──────────────────────┬──────────────────────┘
                       │
                       ▼
┌─────────────────────────────────────────────┐
│ Application / API                           │
│                                             │
│ Controllers / DTOs / React API Services      │
└──────────────────────┬──────────────────────┘
                       │
                       ▼
┌─────────────────────────────────────────────┐
│ Data Access                                 │
│                                             │
│ Repository Interfaces + Implementations      │
└──────────────────────┬──────────────────────┘
                       │
                       ▼
┌─────────────────────────────────────────────┐
│ Persistence                                 │
│                                             │
│ EF Core + CETDbContext + SQL Server          │
└─────────────────────────────────────────────┘
```

---

# 31. End-to-End Architecture

The complete React/JWT flow is:

```text
┌──────────────┐
│  CETClient   │
│ React + Vite │
└──────┬───────┘
       │
       │ HTTP / JSON
       │ Authorization: Bearer JWT
       ▼
┌──────────────┐
│    CETApi    │
│ Controllers  │
│ DTOs         │
│ JWT Auth     │
└──────┬───────┘
       │
       │ Repository interfaces
       ▼
┌──────────────┐
│  DataAccess  │
│ Repositories │
│ DbContext    │
│ Entities     │
└──────┬───────┘
       │
       │ EF Core
       ▼
┌──────────────┐
│ SQL Server   │
└──────────────┘
```

The MVC applications use the same bottom half:

```text
CETApp / CETPortal
       │
       ▼
Controllers
       │
       ▼
DataAccess
       │
       ▼
SQL Server
```

The major difference is the presentation and authentication mechanism.

---

# 32. Running the Solution

## Backend applications

Restore and build the .NET solution:

```bash
dotnet restore
dotnet build
```

Run the desired backend:

```bash
dotnet run --project CETApi
```

or:

```bash
dotnet run --project CETApp
```

or:

```bash
dotnet run --project CETPortal
```

## React client

From `CETClient`:

```bash
npm install
npm run dev
```

The Vite development server runs on the configured local port, normally:

```text
http://localhost:5173
```

Set the API URL in the Vite environment configuration:

```text
VITE_API_BASE_URL=<CETApi URL>
```

---

# 33. Development Notes

Generated files should not normally be committed to source control:

```text
node_modules/
bin/
obj/
dist/
.vs/
```

Dependencies can be restored with:

```bash
npm install
```

and:

```bash
dotnet restore
```

---

# 34. Summary

CET demonstrates three different ways to build the same application domain:

```text
CETApp
    ASP.NET Core MVC
    +
    Session Authentication

CETPortal
    ASP.NET Core MVC
    +
    Cookie Authentication

CETClient + CETApi
    React SPA
    +
    ASP.NET Core Web API
    +
    JWT Authentication
```

All three backend applications share:

```text
                 ┌─────────────┐
                 │ DataAccess  │
                 └──────┬──────┘
                        │
                  ┌─────┴─────┐
                  │           │
              Repositories  EF Core
                  │           │
                  └─────┬─────┘
                        │
                   SQL Server
```

This makes CET a useful comparison of:

- Server-side MVC applications
- Session authentication
- Cookie authentication
- JWT authentication
- REST API architecture
- React SPA architecture
- Repository pattern
- Dependency injection
- Entity Framework Core
- DTO-based API contracts
- Shared data-access architecture
- Client-side form validation
- API validation and error handling
- CRUD application design
