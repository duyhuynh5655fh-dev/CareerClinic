# CareerClinic UML Activity Diagram

This activity diagram describes the implemented user journey through CareerClinic, including authentication, persistence, and portfolio deletion. It is an application workflow, not a chronological development-history diagram.

```plantuml
@startuml
title CareerClinic — Authentication, Profile, and Portfolio Activities

|User|
start
:Open CareerClinic;
if (Already have an account?) then (yes)
  :Enter email and password;
  |Blazor Server|
  :Call PasswordSignInAsync(email,\npassword, rememberMe,\nlockoutOnFailure: false);
  |ASP.NET Core Identity|
  :Verify credentials against Identity user store;
  |EF Core / Npgsql|
  :Read Identity user from PostgreSQL;
  |ASP.NET Core Identity|
  if (Credentials valid?) then (yes)
    :Sign in and issue authentication cookie;
  else (no)
    |Blazor Server|
    if (Account locked out?) then (yes)
      :Show temporary lockout message;
    else (no)
      :Show invalid email or password message;
    endif
    stop
  endif
else (no)
  :Submit registration details;
  |Blazor Server|
  :Validate RegisterInput;
  if (Form valid?) then (yes)
    |ASP.NET Core Identity|
    :FindByEmailAsync(email);
    |EF Core / Npgsql|
    :Check Identity tables in PostgreSQL;
    |ASP.NET Core Identity|
    if (Email already registered?) then (yes)
      |Blazor Server|
      :Show duplicate-email message;
      stop
    else (no)
      :CreateAsync(user, password);
      |EF Core / Npgsql|
      :Attempt to persist Identity user in PostgreSQL;
      |ASP.NET Core Identity|
      if (Account creation succeeds?) then (yes)
        |Blazor Server|
        :Create UserProfile with new UserId;
        |ProfileService|
        :AddProfileAsync(profile);
        |EF Core / Npgsql|
        :Save profile to PostgreSQL;
        |ASP.NET Core Identity|
        :SignInAsync(new user);
        :Issue authentication cookie;
      else (no)
        |Blazor Server|
        :Show Identity validation errors;
        stop
      endif
    endif
  else (no)
    :Show registration validation errors;
    stop
  endif
endif

|Blazor Server|
:Render home page;
:Navigate to authorized /profile page;
|ASP.NET Core Identity|
if (User authenticated?) then (yes)
  |Blazor Server|
  :Read current user ID from authentication state;
else (no)
  :Show not-authorized message;
  stop
endif
:Load profile by current user ID;
|ProfileService|
:GetProfileAsync(userId);
|EF Core / Npgsql|
:Query PostgreSQL user_profiles;
|Blazor Server|
if (Profile exists?) then (yes)
  :Display profile;
else (no)
  :Show empty profile and add action;
endif
:Enter or edit profile details;
:Submit valid profile form;
if (New profile?) then (yes)
  |ProfileService|
  :AddProfileAsync(profile);
else (no)
  |ProfileService|
  :UpdateProfileAsync(profile);
endif
|EF Core / Npgsql|
:Save profile changes to PostgreSQL;
|Blazor Server|
:Reload profile and show saved state;
:Load portfolio summaries for current user ID;
|PortfolioService|
:GetPortfoliosAsync(userId);
|EF Core / Npgsql|
:Query PostgreSQL user_portfolios;
|Blazor Server|
if (Any portfolios?) then (yes)
  :Display portfolio list;
else (no)
  :Show empty portfolio state;
endif

while (Continue managing portfolios?) is (yes)
  |User|
  if (Create new portfolio?) then (yes)
    :Enter title, target role,\neducation, experience, projects,\nskills, and certificates;
    :Click Save;
    |Blazor Server|
    :Build PortfolioData and set current UserId;
    |PortfolioService|
    :AddNewPortfolioAsync(userId, data);
    |EF Core / Npgsql|
    :Insert portfolio and related entries\nin PostgreSQL;
    |Blazor Server|
    :Close editor, reload list,\nand show success;
  else (no)
    :Select an existing portfolio;
    if (Click Delete?) then (yes)
      :Show delete confirmation;
      if (Confirm deletion?) then (yes)
        |Blazor Server|
        :Call DeletePortfolioAsync(portfolioId,\ncurrentUserId);
        |PortfolioService|
        :Find portfolio matching both IDs;
        if (Portfolio found for this user?) then (yes)
          :Remove portfolio;
          |EF Core / Npgsql|
          :Save deletion to PostgreSQL;
          :Cascade-delete education,\nexperience, projects, skills,\nand certificates;
          |Blazor Server|
          :Close editor, reload list,\nand show success;
        else (no)
          :Throw portfolio-not-found error;
          |Blazor Server|
          :Keep editor open and show error;
        endif
      else (no)
        |Blazor Server|
        :Cancel confirmation;\nKeep portfolio unchanged;
      endif
    else (no)
      :Edit existing portfolio and click Save;
      |Blazor Server|
      :Close editor and reload list;
      note right
        Existing-portfolio updates are not persisted yet.
        HandleSaveAsync has no update-service call
        in its existing-portfolio branch.
      end note
    endif
  endif
endwhile (no)

|User|
:Submit sign-out request to /logout;
|ASP.NET Core Identity|
:SignOutAsync clears authentication cookie;
|Blazor Server|
:Redirect to login;
stop
@enduml
```

## Technologies and behavior

- **UI and request handling:** Blazor Server interactive components on ASP.NET Core (.NET 10). The profile and portfolio components require authorization.
- **Authentication:** ASP.NET Core Identity (`UserManager<ApplicationUser>` and `SignInManager<ApplicationUser>`), backed by the EF Core Identity store. Identity hashes passwords before storage. Registration checks for an existing email, creates the Identity user, then creates a linked profile. Password rules require at least eight characters, a digit, and an uppercase letter; email addresses must be unique. Login uses `PasswordSignInAsync`; successful sign-in issues the authentication cookie. The configured cookie is HttpOnly, uses SameSite=Lax, and has a seven-day sliding expiration.
- **Database:** PostgreSQL, accessed with Entity Framework Core and the Npgsql provider. `AppDbContext` derives from `IdentityDbContext<ApplicationUser>`, and `Program.cs` configures the context factory with `UseNpgsql` and the `DefaultConnection` setting.
- **Portfolio deletion:** The editor asks for confirmation first. On confirmation, the service only finds a portfolio whose ID and owner ID both match. If found, EF Core removes it and saves the change to PostgreSQL; configured cascade relationships remove its education, experience, project, skill, and certificate entries too. The page reloads the list on success. If the portfolio is not found for that user or deletion fails, the modal stays open and displays an error. Cancelling confirmation leaves the data unchanged.
- **Known limitation:** The UI opens existing portfolios for editing, but its save handler does not call `UpdatePortfolioAsync`; those edits are currently not persisted.

## Implementation references

- [Registration](./Components/Pages/Register.razor) and [login](./Components/Pages/Login.razor)
- [Profile page](./Components/Pages/ProfilePages/Profile.razor) and [profile service](./Services/ProfileService.cs)
- [Portfolio page](./Components/Pages/PortfolioPages/Portfolios.razor) and [portfolio editor](./Components/Pages/PortfolioPages/EditPortfolioModal.razor)
- [Portfolio service](./Services/PortfolioService.cs) and [application setup](./Program.cs)
- [Database context and cascade relationships](./Data/AppDbContext.cs)
