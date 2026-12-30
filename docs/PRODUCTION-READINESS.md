# Production readiness runbook

Status: **not production-ready.** The management controllers require an
authenticated identity, but no identity provider or sign-in flow is
configured yet (issue #38), and the .NET Framework 4.8 dependency upgrades
have not been rehearsed on the target IIS host (issue #49). This runbook
stages the owner decisions and the acceptance checklist; it does not select
a vendor, create accounts, or enable production access.

Do not remove the `[Authorize]` attributes to bypass the login gap, and do
not expose tenant/contact/financial fields through the anonymous
`/PublicProperties` portfolio feed (address/status allowlist only).

## Decision 1 — identity provider (owner choice required)

Pick one, then implement sign-in, sign-out, account recovery, secure
session/cookie settings, and least-privilege role mapping for property and
tenant operations. Verify current pricing/terms at selection time; nothing
here is a purchase or signup.

| Option | Shape | Trade-offs to weigh |
| --- | --- | --- |
| ASP.NET Identity (self-hosted, in-app) | User store in the app's own database; no external account | Full control and no vendor dependency, but the owner operates credential storage, recovery email, lockout, and MFA |
| Microsoft Entra External ID / Azure AD B2C | Hosted OIDC provider, integrates with IIS/OWIN middleware | Managed recovery/MFA and Microsoft ecosystem fit; tenant setup, branding, and data-residency terms are the owner's to approve |
| Auth0 or another hosted OIDC provider | Hosted login pages and user management | Fastest managed path; external dependency, tenant limits, and terms must be verified before committing tenant data flows |

Whichever option is chosen, acceptance requires: authorization tests for
every management controller and state-changing action, audit logging for
access to tenant/contact/financial records, and CSRF/cookie/HTTPS/host/
reverse-proxy validation in the target hosting environment.

## Decision 2 — target host rehearsal (issue #49)

Rehearse on the intended IIS / .NET Framework 4.8 environment before any
production use. A passing CI build is not proof of target-host behavior.

- [ ] Deploy the Release build to the target host (or an identical staging
      slot) with production `Web.config` transforms applied.
- [ ] Verify application startup with no binding-redirect or
      assembly-load errors in the event log.
- [ ] Load key pages: `/PublicProperties`, `/PublicProperties/Feed`
      (address/status fields only), and an authenticated management page
      after Decision 1 is implemented.
- [ ] Confirm the `JBS_PROPERTY_DATA_PATH` source (if used) lives outside
      the web root and outside Git, and that feed updates reflect file
      changes.
- [ ] Confirm Application Insights telemetry is received and dashboards/
      alerts behave as expected after the 3.2.0 update.
- [ ] Verify HTTPS termination, secure cookies, and host-header handling
      behind the actual reverse proxy/load balancer, if any.
- [ ] Record the rehearsal date, host, build commit, and outcome in
      issue #49.

## Standing gates (unchanged)

- [ ] Revoke/rotate the historical Google Maps API key, restrict any
      replacement by API/referrer/quota, and keep it in the hosting secret
      manager. The current tree reads `GOOGLE_MAPS_BROWSER_API_KEY` from
      the environment; history remains exposed until rotation is confirmed
      in Google Cloud Console.
- [ ] Keep the public portfolio DTO separate from private
      property-management models and records.
- [ ] No production property-management access until authentication,
      authorization, account recovery, and audit tests pass.
