# PrintTracker — Requirements

## Overview

PrintTracker is a web portal for managing 3D print orders. Administrators publish orders; Users (people with 3D printers) claim items to print and report their progress.

**Stack:** Angular 20 (frontend) · .NET 10 Web API (backend) · PostgreSQL (database)  
**Deployment:** Docker Compose (multi-stage build — Angular + .NET served together, PostgreSQL as a separate container)

---

## Roles

| Role | Description |
|---|---|
| **Administrator** | Manages orders and users. Can also act as a regular User (create and manage own commitments). |
| **User** | Owns one or more 3D printers. Views orders and commits to printing items. |

All users authenticate with an email and password. Passwords are stored as BCrypt hashes.

---

## Data Model

### Order

An order is a request to produce a specific 3D-printed item.

| Field | Type | Notes |
|---|---|---|
| `Id` | int | Primary key |
| `Name` | string (max 300) | Required |
| `Screenshot` | binary (JPEG/PNG, max 10 MB) | Stored directly in the database |
| `ModelFileLink` | string (max 1000) | URL to a ZIP file containing the 3D model(s) |
| `Description` | text | Detailed description; may include print settings |
| `TotalItems` | int | Total number of items to be printed |
| `ItemsTaken` | int (computed) | Sum of `ItemsCommitted` across all active commitments |
| `ItemsSent` | int (computed) | Sum of `ItemsSent` across all commitments |
| `IsActive` | bool | `false` = hidden/inactive |
| `CreatedAt` | DateTime (UTC) | Set on creation |
| `EtaDate` | DateTime? | Optional deadline |

### Commitment

A commitment records how many items a User has taken responsibility for within a specific order.

| Field | Type | Notes |
|---|---|---|
| `Id` | int | Primary key |
| `OrderId` | int (FK) | The order being fulfilled |
| `UserId` | int (FK) | The user who made the commitment |
| `ItemsCommitted` | int | How many items the user agreed to print |
| `ItemsPrinted` | int | Progress update; capped at `ItemsCommitted` |
| `ItemsSent` | int | Items sent to the customer; capped at `ItemsPrinted` |
| `TrackingIds` | string (max 2000) | Comma-separated postal tracking IDs |
| `IsArchived` | bool | Archived commitments are hidden from the active view |
| `CreatedAt` | DateTime (UTC) | |
| `UpdatedAt` | DateTime (UTC) | Updated on every edit |

**Rules:**
- A user can have at most one non-archived commitment per order.
- Commitments can only be created on active (non-hidden) orders.

### User

| Field | Type | Notes |
|---|---|---|
| `Id` | int | Primary key |
| `Email` | string (max 256) | Unique, used for login |
| `Nickname` | string (max 100) | Display name |
| `PasswordHash` | string | BCrypt hash |
| `Role` | string | `"Admin"` or `"User"` |
| `IsActive` | bool | Inactive users cannot log in |
| `CreatedAt` | DateTime (UTC) | |

---

## Screens & Features

### 1. Login Screen (`/login`)
- Fields: **Email**, **Password**
- On success: stores JWT token (12-hour expiry) and redirects to the Orders list.
- Displays an error message on invalid credentials.

---

### 2. Navigation Layout

Persistent top navigation bar visible on all authenticated pages:

- Branding: "🖨️ Syndicate"
- Links: **Orders**, **My Commitments**
- Admin-only links: **Inactive Orders**, **Users**
- User badge showing nickname and role
- **Profile** link and **Logout** button

---

### 3. Orders List (`/orders`)

Accessible to all authenticated users.

- Displays a card grid of all **active** orders.
- Each card shows: screenshot thumbnail, name, total/taken/sent item counts, ETA date.
- Clicking an order navigates to the Order Detail screen.
- **Admin only:** "+ New Order" button; hide and edit buttons on each card.

### 4. Inactive Orders List (`/orders/inactive`) — Admin only

- Same layout as the Orders List but displays **inactive** orders.
- **Admin only:** Restore button to reactivate an order.

---

### 5. Order Detail (`/orders/:id`)

Accessible to all authenticated users.

**Displays:**
- Order name, screenshot (or placeholder), model file link, description
- Item counters: total / taken / sent
- Created date and ETA date
- **Admin only:** Edit button

**Commitment creation** (shown if order is active and the current user has no existing non-archived commitment):
- Input: quantity to commit
- "Commit" button

**Commitments table:**
- Columns: User nickname, email, committed, printed, sent, tracking IDs, last updated
- **Owner or Admin:** Edit and archive/unarchive buttons per row
- Edit form fields: Items Committed, Items Printed, Items Sent, Tracking IDs

---

### 6. Order Form (`/orders/new` · `/orders/:id/edit`) — Admin only

Used for both creating and editing an order.

| Field | Notes |
|---|---|
| Name | Required |
| Model File Link | Optional URL |
| Description | Optional multi-line text |
| Total Items | Required, minimum 1 |
| ETA Date | Optional |
| Screenshot | Optional JPEG/PNG file upload (preview shown) |

On save: creates or updates the order, uploads the screenshot if provided, then navigates to the Order Detail screen.

---

### 7. My Commitments (`/my-commitments`)

Shows the current user's own commitments.

- Toggle between **Active** and **Archived** commitments.
- Each entry shows: order name, items committed/printed/sent, tracking IDs, created/updated dates.
- **Edit form fields:** Items Printed, Items Sent, Tracking IDs
- Archive/unarchive button per entry.

---

### 8. User Management (`/users`) — Admin only

- Table of all users: email, nickname, role, active status.
- "+ New User" button.
- Edit and activate/deactivate buttons per row.

**Create/Edit user form fields:**

| Field | Notes |
|---|---|
| Email | Required (create only) |
| Nickname | Required |
| Password | Required on create; optional on edit (leave blank to keep existing) |
| Role | Dropdown: `Admin` / `User` |

---

### 9. Profile (`/profile`)

Available to all authenticated users.

- **Update nickname:** Nickname input + Save button.
- **Change password:** Current Password, New Password, Confirm New Password inputs + Change button.
- Success and error feedback messages.

---

## API Summary

All endpoints (except `POST /api/auth/login`) require a Bearer JWT token.  
The screenshot endpoint also accepts the token via `?access_token=` query parameter (for use in `<img>` `src` attributes).

| Method | Endpoint | Role | Description |
|---|---|---|---|
| POST | `/api/auth/login` | Public | Authenticate, receive JWT |
| GET | `/api/users` | Admin | List all users |
| POST | `/api/users` | Admin | Create user |
| GET | `/api/users/{id}` | Admin | Get user by ID |
| PUT | `/api/users/{id}` | Admin | Update user |
| GET | `/api/users/me` | Any | Get own profile |
| PUT | `/api/users/me` | Any | Update own nickname |
| PUT | `/api/users/me/password` | Any | Change own password |
| GET | `/api/orders` | Any | List active orders |
| GET | `/api/orders/inactive` | Admin | List inactive orders |
| GET | `/api/orders/{id}` | Any | Order detail with commitments |
| POST | `/api/orders` | Admin | Create order |
| PUT | `/api/orders/{id}` | Admin | Update order |
| POST | `/api/orders/{id}/screenshot` | Admin | Upload screenshot |
| GET | `/api/orders/{id}/screenshot` | Any | Retrieve screenshot |
| PUT | `/api/orders/{id}/hide` | Admin | Deactivate order |
| PUT | `/api/orders/{id}/restore` | Admin | Reactivate order |
| POST | `/api/commitments/order/{orderId}` | Any | Create commitment |
| GET | `/api/commitments/{id}` | Owner/Admin | Get commitment detail |
| PUT | `/api/commitments/{id}` | Owner/Admin | Update commitment |
| PATCH | `/api/commitments/{id}/archive` | Owner/Admin | Toggle archive flag |
| GET | `/api/commitments/mine` | Any | List own commitments (supports `?archived=true/false`) |

---

## Deployment

- **Dockerfile:** Multi-stage build — Angular app compiled and served by the .NET Kestrel server as static files.
- **docker-compose.yml:** Two services — `app` (port 8080) and `db` (PostgreSQL).
- **Database migrations** run automatically on application startup.
- **Default admin account:** `admin@printtracker.local` / `Admin123!` (seeded on first run).



