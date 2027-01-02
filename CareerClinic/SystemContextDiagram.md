# System Context Diagram - CareerClinic

## Overview

A modern **Blazor Server** web application for managing user profiles and portfolios, built with **.NET 8** and **PostgreSQL**.

---

## C4 Model: Level 1 — System Context

```mermaid
flowchart TB
    subgraph System_Boundary [CareerClinic Web Application]
        direction TB
        
        %% External Actors
        User[👤 End User / Registered User]
        Admin[🔧 Admin User]
        
        %% External Systems
        PostgreSQL[(🐘 PostgreSQL Database)]
        QRCoder[📱 QRCoder QR Code Generator]
        
        %% Internal Components
        BlazorUI[☁️ Blazor Server UI Layer]
        Identity[🔐 ASP.NET Core Identity]
        EFCore[(🗄️ Entity Framework Core)]
        ProfileSvc[👔 ProfileService]
        PortfolioSvc[📁 PortfolioService]
        UserState[👤 UserStateService]
        AuthState[🛡️ Authentication State Provider]
        NavManager[🧭 NavigationManager]
    end

    %% User -> System interactions
    User <-> BlazorUI : HTTP/HTTPS requests
    Admin <-> BlazorUI : HTTP/HTTPS requests (authorized)
    
    %% System -> External interactions
    BlazorUI <-> PostgreSQL : EF Core queries / commands
    BlazorUI <-> QRCoder : QR code generation
    
    %% Internal interactions
    BlazorUI <-> Identity : Authentication & authorization
    BlazorUI <-> EFCore : Database context operations
    BlazorUI <-> ProfileSvc : Profile CRUD operations
    BlazorUI <-> PortfolioSvc : Portfolio CRUD operations
    BlazorUI <-> UserState : State management & notifications
    BlazorUI <-> AuthState : User authentication state
    BlazorUI <-> NavManager : Page navigation
    
    %% Identity interactions
    Identity <-> PostgreSQL : User store / token store
    Identity <-> BlazorUI : SignInManager, UserManager
    
    %% Service interactions
    ProfileSvc <-> EFCore : DB context for profiles
    PortfolioSvc <-> EFCore : DB context for portfolios
    ProfileSvc <-> Identity : User ID resolution
    PortfolioSvc <-> Identity : User ID resolution
    
    %% State service
    UserState <-> ProfileSvc : Profile data retrieval
    UserState <-> AuthState : Current user identification
```

---

## C4 Model: Level 2 — Container Diagram

```mermaid
flowchart TB
    subgraph Web_Application ["CareerClinic (Web App)"]
        direction TB
        
        BlazorServer["Blazor Server (SignalR)"]
        Controllers["ASP.NET Core Controllers"]
        RazorPages["Razor Components / Pages"]
        IdentityCfg["Identity Configuration"]
        
        Services[["Service Layer"]]
        subgraph Services_Direction
            ProfileSvc["ProfileService"]
            PortfolioSvc["PortfolioService"]
            UserStateSvc["UserStateService"]
        end
        
        DataAccess["Entity Framework Core"]
    end
    
    subgraph Database ["PostgreSQL"]
        direction TB
        UserProfiles[(user_profiles)]
        UserPortfolios[(user_portfolios)]
        UserEducations[(user_educations)]
        UserExperiences[(user_experiences)]
        UserProjects[(user_projects)]
        UserSkills[(user_skills)]
        UserCertificates[(user_certificates)]
        AspNetUsers[(asp_net_users)]
        AspNetRoles[(asp_net_roles)]
        AspNetUserClaims[(asp_net_user_claims)]
        AspNetUserRoles[(asp_net_user_roles)]
        AspNetUserLogins[(asp_net_user_logins)]
        AspNetRoleClaims[(asp_net_role_claims)]
    end
    
    %% External actor -> Container
    User -->|HTTPS/HTTP| BlazorServer
    Admin -->|HTTPS/HTTP| BlazorServer
    
    %% Container -> Database
    DataAccess <-> UserProfiles
    DataAccess <-> UserPortfolios
    DataAccess <-> UserEducations
    DataAccess <-> UserExperiences
    DataAccess <-> UserProjects
    DataAccess <-> UserSkills
    DataAccess <-> UserCertificates
    DataAccess <-> AspNetUsers
    DataAccess <-> AspNetRoles
    DataAccess <-> AspNetUserClaims
    DataAccess <-> AspNetUserRoles
    DataAccess <-> AspNetUserLogins
    DataAccess <-> AspNetRoleClaims
    
    %% Container interactions
    BlazorServer <-> Controllers : API endpoints
    BlazorServer <-> RazorPages : Component rendering
    BlazorServer <-> IdentityCfg : Auth challenges
    
    BlazorServer <-> Services : Dependency injection
    Services <-> DataAccess : EF Core operations
    
    IdentityCfg <-> DataAccess : Identity stores
```

---

## C4 Model: Level 3 — Component Diagram (Selected)

```mermaid
flowchart TB
    subgraph Components_Layer ["Blazor Server Components"]
        direction TB
        
        Home["Home.razor — Landing page"]
        Login["Login.razor — Authentication"]
        Register["Register.razor — User registration"]
        Profile["Profile.razor — Profile management"]
        Portfolios["Portfolios.razor — Portfolio list"]
        EditProfile["EditProfileModal.razor — Profile edit"]
        EditPortfolio["EditPortfolioModal.razor — Portfolio edit"]
        
        Layout["Layout — MainLayout, NavMenu"]
    end
    
    subgraph Services_Layer ["Service Components"]
        direction TB
        
        ProfileSvc["ProfileService — CRUD operations"]
        PortfolioSvc["PortfolioService — CRUD operations"]
        UserStateSvc["UserStateService — State management"]
    end
    
    subgraph Data_Layer ["Data Access Components"]
        direction TB
        
        AppDbContext["AppDbContext — EF Core context"]
        Migrations["Database Migrations"]
    end
    
    %% Component relationships
    Home -->|Loads data| UserStateSvc
    Login -->|Validates credentials| Identity
    Register -->|Creates user| Identity
    Register -->|Creates profile| ProfileSvc
    
    Profile <-> ProfileSvc : Profile CRUD
    Profile <-> AppDbContext : Entity operations
    
    Portfolios <-> PortfolioSvc : Portfolio CRUD
    Portfolios <-> AppDbContext : Entity operations
    
    EditProfile <-> ProfileSvc : Update profile
    EditPortfolio <-> PortfolioSvc : Update portfolio
    
    UserStateSvc -->|Triggers| ProfileSvc : LoadCurrentUserProfileAsync
    UserStateSvc -->|Triggers| PortfolioSvc : OnProfileChanged
    
    %% Data context
    AppDbContext -->|Maps to| UserProfiles
    AppDbContext -->|Maps to| UserPortfolios
    AppDbContext -->|Maps to| UserEducations
    AppDbContext -->|Maps to| UserExperiences
    AppDbContext -->|Maps to| UserProjects
    AppDbContext -->|Maps to| UserSkills
    AppDbContext -->|Maps to| UserCertificates
```

---

## Key Components & Data Flow

### Authentication Flow
```
User → Login.razor → SignInManager → Identity → PostgreSQL (asp_net_users)
       → Authentication State Provider → UserStateService → Blazor UI update
       → Navigation to / (Home page)
```

### Profile Management Flow
```
User → Profile.razor → UserStateService.LoadCurrentUserProfileAsync()
       → ProfileService.GetProfileAsync(userId) → EF Core → PostgreSQL
       → Render profile edit form with existing data
       → User modifies fields → EditProfileModal → ProfileService.UpdateProfileAsync()
       → ProfileService.SaveChanges → UserStateService.UpdateProfile()
       → OnProfileChanged event → UI refresh
```

### Portfolio Management Flow
```
User → Portfolios.razor → PortfolioService.GetPortfoliosAsync(userId)
       → EF Core → PostgreSQL (user_portfolios + related collections)
       → Display portfolio list with title, target role, updated date
       → User edits portfolio → EditPortfolioModal → PortfolioService.UpdatePortfolioAsync()
       → PortfolioService.SaveChanges → UI refresh
```

### QR Code Generation
```
User views portfolio → QRCoder library generates QR code
       → Embedded as SVG/image in Blazor component
       → User scans with mobile device
```

---

## Database Schema Summary

| Table | Key Columns | Relationships |
|---|---|---|
| `user_profiles` | Id, UserId, Vorname, Nachname, Email, Phonenummer, GithubLink, LinkedinLink, ProfilBeschreibung, UpdatedAtUtc | 1:1 → ApplicationUser (FK UserId) |
| `user_portfolios` | Id, UserId, Title, TargetRole, UpdatedAtUtc | 1:N → ApplicationUser (FK UserId)<br>1:N → user_educations, user_experiences, user_projects, user_skills, user_certificates |
| `asp_net_users` | Id, Email, PasswordHash, SecurityStamp, ConcurrencyStamp | 1:1 → user_profiles<br>1:N → user_portfolios |
| `asp_net_roles` | Id, Name, NormalizedName | Many-to-many → asp_net_users |
| `user_educations`, `user_experiences`, `user_projects`, `user_skills`, `user_certificates` | Id, UserPortfolioId, + specific fields | N:1 → user_portfolios (cascade delete) |

---

## Technology Stack

| Layer | Technology |
|---|---|
| **Framework** | .NET 8 (ASP.NET Core) |
| **UI** | Blazor Server (interactive server render) |
| **Authentication** | ASP.NET Core Identity |
| **ORM** | Entity Framework Core |
| **Database** | PostgreSQL |
| **QR Codes** | QRCoder library |
| **Styling** | Bootstrap 5 |
| **Dependency Injection** | Built-in ASP.NET Core DI |
| **Version Control** | Entity Framework Core Migrations |

---

## External Interfaces

| Interface | Description |
|---|---|
| **HTTP/HTTPS** | Blazor Server over SignalR + RESTful API controllers |
| **Database** | Npgsql (PostgreSQL provider for EF Core) |
| **QR Code Generation** | QRCoder → SVG/PNG output |
| **Client Browser** | Blazor WebAssembly-compatible (SignalR connection) |
| **External Systems** | Any QR code scanning device (mobile phones, QR readers) |