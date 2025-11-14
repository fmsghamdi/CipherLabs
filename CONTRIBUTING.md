# Contributing Guidelines

## Branch Strategy
- `main`: production-ready
- `develop`: integration branch for features
- `feature/*`: feature branches off `develop`
- `hotfix/*`: critical fixes off `main`

## Commit Messages and Jira Smart Commits
- Include the Jira issue key in commits, e.g., `SCRUM-8: Add authentication service`
- Smart commit actions:
  - `SCRUM-8 #comment Implemented middleware and policies`
  - `SCRUM-8 #time 2h`
  - `SCRUM-8 #done`

## Pull Requests
- Target `develop` for features, `main` for release/hotfix as needed
- Reference Jira issues in the PR description (e.g., `Relates to SCRUM-8`)
- CI must be green before merge

## Coding Standards
- Prefer `ILogger<T>` for structured logging
- Use `IOptions<T>` for configuration
- Enforce HTTPS/HSTS in non-dev, and `[Authorize]` on sensitive endpoints

## Database and HTTP
- Use `await using` for DB connections/readers
- Propagate `CancellationToken`
- Use `IHttpClientFactory` + Polly for retries/timeouts
