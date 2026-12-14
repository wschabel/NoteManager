# NoteManager

NoteManager is an ASP.NET Core web application developed as a capstone
project to demonstrate the integration of multiple web development
concepts into a single functional application.

The application allows users to browse notes while authenticated
administrators can create, edit, and delete notes with optional image
attachments. Notes are stored locally using SQLite and Entity Framework
Core.

## Features

### Authentication and Authorization
- Cookie-based authentication
- Administrator login and logout
- Password hashing
- Role-based authorization
- Protected administration area
- Restricted note management operations

### Note Management
- Create new notes
- View existing notes
- Edit note titles and content
- Delete notes with confirmation
- Persistent SQLite storage
- Creation and modification timestamps
- Truncated content previews

### Image Management
- Optional image attachments
- Image previews within note cards
- View existing image attachments
- Replace existing images
- Remove images without deleting notes
- JPG and PNG file validation
- File size restriction of less than 2 MB
- Unique generated filenames
- Local image storage in `wwwroot/uploads`

### Dashboard
- Implemented using Razor Pages
- Total note count
- Number of notes with images
- Number of notes without images
- Recently created notes
- Quick access to note management

### API
- REST-style API endpoint
- JSON-formatted responses
- Retrieval of stored notes

### Configuration
- Configurable application name
- Configurable application version
- Image attachment feature flag
- Configuration through `appsettings.json`
- Strongly typed configuration using the Options pattern

### Operational Readiness
- Application health endpoint
- Database connectivity status
- Custom request logging middleware
- Daily request log files
- HTTP method, request path, status code, and duration logging
- Automatic database initialization

### Usability and Accessibility
- Descriptive page headings
- Labeled form controls
- Required field validation
- User-friendly validation messages
- Keyboard navigation
- Visible input focus indicators
- Responsive Bootstrap layout
- Delete confirmation prompts

## Technologies Used

| Technology | Purpose |
|---|---|
| C# | Application programming language |
| ASP.NET Core MVC | Controllers and views |
| Razor Pages | Application dashboard |
| ASP.NET Core Web API | JSON API endpoint |
| Entity Framework Core | Database management |
| SQLite | Persistent data storage |
| HTML | Page structure |
| CSS | Application styling |
| Bootstrap | Responsive user interface |
| JavaScript | Client-side functionality |
| JSON | Configuration and API responses |
| Visual Studio | Development environment |
| Git and GitHub | Version control |

## Project Structure

```text
NoteManager/
├── Controllers/
│   └── Api/
├── Data/
├── Middleware/
├── Migrations/
├── Models/
├── Options/
├── Pages/
├── Services/
├── ViewModels/
├── Views/
│   ├── Account/
│   ├── Admin/
│   ├── Home/
│   ├── Notes/
│   └── Shared/
├── wwwroot/
│   ├── css/
│   ├── js/
│   ├── lib/
│   └── uploads/
├── appsettings.json
└── Program.cs
```

The application separates its controllers, services, data access,
middleware, models, view models, and presentation components to improve
maintainability and organization.

## Getting Started

### Prerequisites

- .NET SDK compatible with the project
- Visual Studio or another compatible development environment
- Git (optional)

### Installation

1. Clone or download the repository.
2. Open a terminal in the directory containing `NoteManager.csproj`.
3. Restore the required dependencies.

```bash
dotnet restore
```

4. Build the application.

```bash
dotnet build
```

5. Run the application.

```bash
dotnet run
```

6. Open the application using the HTTPS address displayed in the terminal.

If the HTTPS development certificate is not trusted, run:

```bash
dotnet dev-certs https --trust
```

The SQLite database and default administrator account are initialized
automatically when the application starts.

No external database server or cloud storage service is required.

## Default Administrator Credentials

| Field | Value |
|---|---|
| Username | admin |
| Password | NoteAdmin123! |
| Role | Admin |

These credentials are provided for local demonstration and academic
evaluation purposes only. They should not be used in a production
deployment.

## Application Routes

| Route | Description |
|---|---|
| `/` | Application homepage |
| `/Account/Login` | Administrator login |
| `/Admin` | Protected administration area |
| `/Dashboard` | Razor Pages dashboard |
| `/Notes` | Browse existing notes |
| `/Notes/Create` | Create a note |
| `/Notes/Details/{id}` | View a note |
| `/Notes/Edit/{id}` | Edit a note |
| `/Notes/Delete/{id}` | Delete confirmation |
| `/api/notes` | Retrieve notes as JSON |
| `/health` | Application health information |

## API Endpoints

### Notes API

```http
GET /api/notes
```

Returns stored notes in JSON format.

Example response:

```json
[
  {
    "id": 1,
    "title": "Example Note",
    "content": "This is an example note.",
    "imageFileName": null,
    "createdAt": "2026-12-14T12:00:00Z",
    "updatedAt": null
  }
]
```

### Health Endpoint

```http
GET /health
```

Returns application information and database connectivity status.

Example response:

```json
{
  "application": "NoteManager",
  "version": "1.0.0",
  "status": "Healthy",
  "database": "Connected",
  "timestamp": "2026-12-14T12:00:00Z"
}
```

## Application Configuration

Application settings can be modified in `appsettings.json`.

```json
"Site": {
  "SiteName": "NoteManager",
  "Version": "1.0.0",
  "EnableImageAttachments": true
},
"ConnectionStrings": {
  "DefaultConnection": "Data Source=notemanager.db"
}
```

| Setting | Description |
|---|---|
| SiteName | Application name displayed in the interface |
| Version | Application version |
| EnableImageAttachments | Enables or disables image upload functionality |
| DefaultConnection | SQLite database connection string |

Setting `EnableImageAttachments` to `false` disables image upload
functionality and removes the upload controls from the applicable forms.

## Request Logging

Custom middleware records incoming HTTP requests to daily log files.

Each log entry contains:

- UTC timestamp
- HTTP request method
- Request path
- HTTP response status code
- Request processing duration

Example:

```text
[2026-12-14 16:51:19 UTC] GET /Notes | Status: 200 | Duration: 59ms
```

Request logging provides basic operational monitoring and assists with
application troubleshooting.

## Data Storage

NoteManager uses Entity Framework Core with SQLite to persist application
data.

The database stores:

- User accounts
- Hashed passwords
- User roles
- Note titles and content
- Image filenames
- Creation timestamps
- Modification timestamps

Uploaded images are stored separately in the `wwwroot/uploads` directory.

Database files, uploaded images, generated logs, and build artifacts
are excluded from version control through `.gitignore`.

## Screenshots

<details>
<summary>Homepage</summary>

![Homepage](Home.png)

</details>

<details>
<summary>Authentication</summary>

### Login

![Login](Login.png)

### Administration

![Administration](Admin.png)

</details>

<details>
<summary>Dashboard</summary>

![Dashboard](Dashboard.png)

</details>

<details>
<summary>Note Management</summary>

### Notes Index

![Notes Index](Notes.png)

### Create Note

![Create Note](Create-Note.png)

### View Note

![Note Details](Note-Details.png)

### Edit Note and Image Management

![Edit Note](Edit-Note.png)

### Delete Confirmation

![Delete Note](Delete-Note.png)

</details>

<details>
<summary>API</summary>

![Notes API](Api.png)

</details>

<details>
<summary>Configuration and Feature Flags</summary>

### Application Configuration

![Configuration](Configuration.png)

### Image Attachments Enabled

![Images Enabled](Create-Note.png)

### Image Attachments Disabled

![Images Disabled](Feature-Disabled.png)

</details>

<details>
<summary>Operational Readiness</summary>

### Health Endpoint

![Health Endpoint](Health.png)

### Request Logging

![Request Logging](Request-Logs.png)

</details>

<details>
<summary>Form Validation and Accessibility</summary>

![Form Validation](Validation.png)

</details>

## Testing

The application was manually tested throughout development.

| Test | Result |
|---|---|
| Administrator login | Passed |
| Administrator logout | Passed |
| Protected administration area | Passed |
| Note creation | Passed |
| Note retrieval | Passed |
| Note modification | Passed |
| Note deletion | Passed |
| Image attachment | Passed |
| Image replacement | Passed |
| Image removal | Passed |
| Database persistence | Passed |
| Dashboard functionality | Passed |
| Notes API | Passed |
| Configurable application name | Passed |
| Image attachment feature flag | Passed |
| Health endpoint | Passed |
| Request logging | Passed |
| Required field validation | Passed |
| Keyboard navigation | Passed |

Testing was performed through incremental builds and manual interaction
with the application during development.

## Capstone Requirements

| Requirement | Implementation |
|---|---|
| Authentication and Authorization | Cookie authentication and protected administrator area |
| CRUD Operations | Complete note management using SQLite |
| Razor Pages | Application dashboard |
| MVC | Controllers and views for application functionality |
| API | JSON notes endpoint |
| File Uploads | Validated JPG and PNG image attachments |
| Configuration | Application settings and image attachment feature flag |
| Operational Readiness | Health endpoint and request logging middleware |
| Usability and Accessibility | Form validation, keyboard navigation, and descriptive headings |
| Documentation | README, installation instructions, credentials, and screenshots |

## Future Improvements

- User registration and account management
- Private notes associated with individual users
- Note categories and tags
- Search and filtering
- Multiple image attachments per note
- Note export and import
- Automated unit and integration testing

## Project Status

**Version:** 1.0.0

**Status:** Complete

Developed as an ASP.NET Core capstone project demonstrating full-stack
web development, database persistence, authentication, configuration,
API development, and operational readiness.

## Author

William Schabel