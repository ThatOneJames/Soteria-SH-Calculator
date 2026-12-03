# Soteria Secondhand Calculator

A motor insurance rate calculator for Soteria Insurance Services. A static HTML/CSS/JS
frontend collects Sum Insured, Vehicle Class, Body Type, and Top-up/Commission, then
calls an ASP.NET Core Web API that computes the full premium breakdown (Own Damage/Theft,
Third-Party Liability, Personal Accident, taxes, and Gross Premium).

## Project structure

```
frontend/   Static site: index.html, css/styles.css, js/script.js
backend/    ASP.NET Core Web API (SoteriaSecondHandCalculator.Api)
```

The two are independent — the frontend calls the backend over HTTP and can be hosted
anywhere that serves static files.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Any modern browser

## Running locally

1. Start the API:
   ```
   cd backend
   dotnet run
   ```
   It listens on `http://localhost:5030` (see `backend/Properties/launchSettings.json`).

2. Open `frontend/index.html` directly in a browser (or serve the `frontend/` folder
   with any static file server, e.g. VS Code's Live Server).

The frontend is hardcoded to call the API at `http://localhost:5030` — see
`API_BASE_URL` at the top of `frontend/js/script.js`.

## Rating logic

Implemented in `backend/Services/PremiumCalculationService.cs`:

- **Own Damage/Theft** = fixed issuance rate × Sum Insured + Top-up/Commission, where
  the rate depends on Vehicle Class (Private Car, Hybrid/EV, or Commercial Vehicle).
- **Third-Party Bodily Injury / Property Damage** — fixed amounts (₱420 / ₱1,245).
- **Personal Accident** and **Deductible** — looked up by Body Type.
- **Documentary Stamps (12.5%)**, **VAT (12%)**, **Local Government Tax (0.48%)**, and
  a flat **Road Side Assistance (₱150)** are applied on top of the Basic Premium to
  produce the Gross Premium.

Secondhand issuance rates: Private Car (PC) = 1.3%, Hybrid/EV = 1.3%, Commercial
Vehicle (CV) = 1.5%. All rates are internal business constants, not user-editable
from the form.

## Deployment

### Backend → MonsterASP

1. Publish a release build: `dotnet publish backend -c Release -o publish`.
2. Upload the contents of `publish/` per MonsterASP's deployment instructions for
   ASP.NET Core apps.
3. Live URL: `https://soteriasecondhandcalculator.runasp.net`.
4. CORS is already wide open (`AllowAnyOrigin` in `Program.cs`), so no backend changes
   are needed to accept requests from the Firebase-hosted frontend.

### Frontend → Firebase Hosting

Firebase project: `soteria-sh-calcul` (see `.firebaserc`).

1. Update `API_BASE_URL` in `frontend/js/script.js` to the MonsterASP URL from the
   step above, if it changes.
2. From the repo root:
   ```
   firebase deploy
   ```

### HTTPS proxy → Cloudflare Worker

MonsterASP doesn't serve valid HTTPS yet, so the HTTPS-hosted frontend can't call it
directly (mixed-content block). A Cloudflare Worker (`cloudflare-worker/proxy.js`)
proxies requests to the plain-HTTP backend server-side and returns the response over
HTTPS. It's already deployed at:

```
https://sweet-base-7679.deocampojamesfrancis31.workers.dev/
```

`frontend/js/script.js` points production traffic at this Worker URL. Once
MonsterASP's SSL is working, point `API_BASE_URL` straight at
`https://soteriasecondhandcalculator.runasp.net` and retire the Worker.

Remember to point `API_BASE_URL` back to `http://localhost:5030` (or keep a separate
branch/commit) when developing locally again.
