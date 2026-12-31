# NDRCreates — developer content and package portal prototype

**Status:** ASP.NET Core MVC development snapshot, July 2026. A content-management and software-package portal, not a verified production service.

## Engineering focus
- Blog post list, search, details and creation endpoints.
- Unity package listing, details and upload-oriented view models.
- Service interfaces and repositories for users, categories, posts and package files.
- ASP.NET Core Identity and EF Core database-provider dependencies.

## Structure
| Path | Responsibility |
|---|---|
| `NDRCreates/Controllers/` | MVC endpoints |
| `NDRCreates/Models/` | Entities and view models |
| `NDRCreates/Repositories/` | Persistence abstractions |
| `NDRCreates/Services/` | Content and file-upload services |
| `NDRCreates/Program.cs` | Application startup |

## Local exploration
Use .NET 9 SDK, inspect environment-specific database and upload-storage configuration, and restore/build `NDRCreates/NDRCreates.csproj`. Use a disposable local database and synthetic content. Do not copy production credentials or deploy from this documentation branch.

## Verification and limitations
The project file and selected controller/service source were inspected. No fresh build, account workflow, media upload, security audit or deployed instance was verified. The project demonstrates application-layer separation and content-service integration without a claim of verified release readiness.
