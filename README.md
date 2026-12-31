# CareerClinic

A modern web application built with **.NET 8** and **Blazor Server** for managing user profiles and portfolios.

## Project Overview

CareerClinic is a Blazor Server application that allows users to:
- Register and log in with email/password authentication
- Create and manage personal profiles with personal information
- Update profile details (name, email, phone, social links, biography)
- View profile information on the home page

The application uses **PostgreSQL** as the database via **Entity Framework Core** and **ASP.NET Core Identity** for authentication and authorization.

## Problems:
-  I'm stuck on designing a workflow that uses AI to generate tailored CVs and cover letters for users based on job descriptions
Solution: AI CV & Cover Letter Generation Pipeline
1. Job Description Extraction
    Extract job title, company info, responsibilities, required skills, and necessary documents.
    -> Input: raw text of JD:JdText || JDs URL -> output: JobPostingDto:Model
2. Portfolio Selection & Matching
    Select relevant portfolio based on job requirements.
    -> Input: selected portfolio items -> output: CVGenerationContext:Model - contain UserProfile:Model, UserPortfolio:Model, JobPostingDto:Model
3. Sensitive Information Anonymization
    Replace personal information with unique placeholders before sending data to the AI.
    -> Input: CVGenerationContext:Model -> output: CVGenerationRequest:Model && SensitiveInformationMap:Model
4. AI CV & Cover Letter Generation
    Generate tailored documents using the job description and selected portfolio information.
    -> Input :CVGenerationRequest:Model && suggestedFixes?(from next step) -> output: CVPreview:JSON && CoverletterPreview:JSON
5. AI Quality Assurance- recruiter/ATS reviewer
    Evaluate factual accuracy, job relevance, completeness, consistency, and writing quality.
    -> Input: CVPreview:JSON && CoverletterPreview:JSON && JdText -> output: suggestedFixes?:String && score:int(0-100)
    -> if score < 70 , call back AI CV & Cover Letter Generation and give suggestedFixes.
6. Sensitive Information Restoration
    Replace placeholders with verified personal information.
    -> Input: CVPreview:JSON && CoverletterPreview:JSON && SensitiveInformationMap:Model -> output: CVFinal:JSON && CoverletterFinal:JSON
7. User Review & Approval
    Allow users to review, edit, and approve both documents.
    -> Input: CVFinal:JSON && CoverletterFinal:JSON -> output: CVEdited:JSON && CoverletterEdited:JSON 
8. Document Generation & Export
    Generate final CV and cover letter files in PDF and/or DOCX format.
    -> Input: output: CVEdited:JSON && CoverletterEdited:JSON  && CVFrame:LaTex && CoverletterFrame:Latext -> CV:PDF && Coverletter:PDF


## Issues while implementing
- Email can be changed easily (Auth need email)
- Auth lv 1 which is not enough for App contains sensitive information
- change UserPortfolio directly may affect security problem because UserPortfolio contain ApplicationUser (contain Auth Info)
-> create DTO so that client only edit unsensitive Info

## Architecture

### Technology Stack

- **.NET 8** - Framework version
- **Blazor Server** - Interactive server-side UI framework
- **Entity Framework Core** - ORM for database operations
- **PostgreSQL** - Primary database
- **ASP.NET Core Identity** - Authentication and user management
- **Bootstrap 5** - CSS framework for styling
- **QRCoder** - QR code generation library

### Project Structure

```
CareerClinic/
├── Components/           # Blazor components (pages, layouts)
│   ├── Pages/            # Razor pages (.razor)
│   │   ├── Home.razor            # Landing page
│   │   ├── Profile.razor       # Profile edit/create page
│   │   ├── Login.razor         # Login page
│   │   └── Register.razor      # Registration page
│   ├── Layout/           # Layout components (MainLayout, NavMenu)
│   └── _Imports.razor    # Global using statements
├── Models/               # Entity models
│   ├── ApplicationUser.cs    # Identity user with profile navigation
│   └── UserProfile.cs      # User profile data model
├── Models/DTOs/          # Data Transfer Objects for input validation
│   ├── LoginInput.cs       # Login form model
│   └── RegisterInput.cs    # Registration form model
├── Data/                 # Database context
│   └── AppDbContext.cs     # EF Core context with PostgreSQL
├── Services/             # Business logic services
│   └── ProfileService.cs   # Profile CRUD operations
├── appsettings.json      # Configuration (connection strings, logging)
└── CareerClinic.csproj   # Project file
```

## Key Models

### `ApplicationUser` (`Models/ApplicationUser.cs`)

Inherits from `IdentityUser` and includes a navigation property to `UserProfile`.

```csharp
public class ApplicationUser : IdentityUser
{
    public UserProfile? Profile { get; set; }
}
```

### `UserProfile` (`Models/UserProfile.cs`)

Stores extended user profile information mapped to the `user_profiles` table.

| Property | Type | Constraints |
|---|---|---|
| `Id` | `int` | Key |
| `UserId` | `string` | Required, FK to ApplicationUser |
| `Vorname` | `string` | Max 50 chars, Required |
| `Nachname` | `string` | Max 50 chars, Required |
| `Email` | `string` | Max 255 chars, Required, Unique |
| `Phonenummer` | `string?` | Max 50 chars, Optional |
| `GithubLink` | `string?` | Max 255 chars, Optional |
| `LinkedinLink` | `string?` | Max 255 chars, Optional |
| `ProfilBeschreibung` | `string?` | Max 1000 chars, Optional |
| `UpdatedAtUtc` | `DateTime` | Default: `DateTime.UtcNow` |

**Indexes:**
- Unique index on `Email`
- Unique index on `UserId`

## Data Transfer Objects (DTOs)

### `LoginInput` (`Models/DTOs/LoginInput.cs`)

Used for authentication form validation.

- `Email` `[Required]`, `[EmailAddress]`
- `Password` `[Required]`

### `RegisterInput` (`Models/DTOs/RegisterInput.cs`)

Used for registration form validation.

- `FirstName` `[Required]`, `[StringLength(50)]`
- `LastName` `[Required]`, `[StringLength(50)]`
- `Email` `[Required]`, `[EmailAddress]`
- `Password` `[Required]`, `[MinLength(8)]`
- `ConfirmPassword` `[Required]`, `[Compare("Password")]`

## Services

### `ProfileService` (`Services/ProfileService.cs`)

Provides CRUD operations for user profiles.

**Methods:**
- `GetProfileAsync(int id)` - Fetch profile by ID
- `AddProfileAsync(UserProfile profile)` - Create new profile
- `UpdateProfileAsync(UserProfile updatedProfile)` - Update existing profile

## Pages/Razor Components

### `Home.razor` (`Components/Pages/Home.razor`)

Landing page with welcome message prompting users to complete their profile and portfolio.

### `Profile.razor` (`Components/Pages/Profile.razor`)

Profile management page with:
- Load existing profile or create new
- Edit profile fields (name, contact info, social links, biography)
- Save changes (create or update)
- Cancel editing
- Helper methods for initials and URL formatting

### `Login.razor` (`Components/Pages/Login.razor`)

Login form with:
- Email and password fields
- "Remember me" checkbox
- Password forgot link
- Register link

### `Register.razor` (`Components/Pages/Register.razor`)

Registration form with:
- First name, last name, email, password fields
- Password confirmation validation
- Duplicate email check
- Success/error messaging

## Getting Started

1. **Prerequisites**:
   - .NET 8 SDK
   - PostgreSQL server running

2. **Setup**:
   - Update `appsettings.json` with your PostgreSQL connection details
   - Apply migrations: `dotnet ef database update`
   - Run the application: `dotnet run`

3. **Default Access**:
   - Register a new account via `/register`
   - Log in via `/login`
   - Access the home page at `/`
   - Manage profile at `/profile`