# Security Policy

## Reporting a Vulnerability

If you discover a security vulnerability in **NorionAdvisorApp**, please report it responsibly instead of opening a public issue:

- Use GitHub's **Private Vulnerability Reporting** (Security tab -> Report a vulnerability), or contact the repository owner directly via GitHub.
- Include reproduction steps, affected files/endpoints, and any suggested remediation.

## Security Controls Implemented

- **Credential hygiene:** No production database or SMTP credentials are stored in source control. Use `appsettings.Development.json` (gitignored), `dotnet user-secrets`, or environment variables.
- **Password storage:** Passwords are hashed using **PBKDF2-HMAC-SHA256** (100,000 iterations, 16-byte cryptographic salt, constant-time comparison) with automatic transparent upgrade on login for legacy records.
- **Password recovery:** Uses cryptographically secure 6-digit codes (`RandomNumberGenerator`), 10-minute expiration, 5-attempt lockout, constant-time verification, anti-enumeration responses, and strict server-side verification gating before password reset.
- **Access control:** Server-side session validation is enforced on all protected GET and POST handlers, and company selection queries are scoped to the authenticated user's organization (`idEmpresas`).
- **Output encoding & headers:** Razor views and downloadable HTML specifications encode dynamic output, session cookies use `HttpOnly` and `SameSite=Lax`, and defensive HTTP headers (`X-Content-Type-Options`, `X-Frame-Options`, `Referrer-Policy`, `Permissions-Policy`) are enabled.
