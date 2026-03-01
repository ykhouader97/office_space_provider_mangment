# Office Space Provider Management

A full-stack app for managing office spaces, tenants, contracts, invoices, bookings, and support requests.

## Stack

- **API**: .NET 8, ASP.NET Core Web API, MongoDB
- **Web**: Blazor Server, calls API via HTTP

## Run locally

1. **MongoDB**: Ensure MongoDB is running (default `mongodb://localhost:27017`). Update `OfficeSpaceApp.API/appsettings.json` if needed.

2. **API** (default: http://localhost:5035):
   ```bash
   cd OfficeSpaceApp.API
   dotnet run
   ```
   Swagger: http://localhost:5035/swagger

3. **Web** (default: http://localhost:5012):
   ```bash
   cd OfficeSpaceApp.Web
   dotnet run
   ```
   Open http://localhost:5012 in the browser.

The Web app reads the API base URL from `appsettings.json` (`ApiBaseUrl`). Default is `http://localhost:5035/`. CORS on the API allows the Web origins (5012, 7053).

## Features

- **Dashboard**: Counts for spaces, customers, contracts, unpaid invoices, today’s bookings, open support requests; lists unpaid invoices and open support.
- **Spaces**: CRUD, filter by type/status, search.
- **Customers**: CRUD, search.
- **Contracts**: Create (customer + available space), terminate, delete. Creating a contract marks the space as occupied; terminate/delete frees it.
- **Invoices**: List, filter, create manual invoice, generate monthly from active contracts, mark paid.
- **Bookings**: Create (meeting rooms only), cancel, delete; API prevents double-booking.
- **Support**: Create, filter by status/category, resolve (with notes), update status, delete.

## Completions made

- **API base URL & CORS**: Web uses configurable `ApiBaseUrl` (default 5035). API CORS includes Web origins 5012 and 7053.
- **404 handling**: Router `NotFound` template shows a “Page not found” message with a link back to the dashboard. Standalone `/NotFound` page added.
- **Contract delete**: Deleting a contract now sets the related space back to Available (same as terminate).
- **Support resolve**: API accepts a JSON body `{ "resolution": "..." }` for the resolve endpoint; Web client updated to send it.
- **NavMenu**: Updated to match the app (Dashboard, Spaces, Customers, Contracts, Invoices, Bookings, Support); main app uses the sidebar in `MainLayout`.
- **Layout imports**: Added `@using OfficeSpaceApp.Web.Components.Layout` so `MainLayout` and `NotFound` resolve correctly.
