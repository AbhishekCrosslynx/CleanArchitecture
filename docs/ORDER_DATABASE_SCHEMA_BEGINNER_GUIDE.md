# Order Database Schema Beginner Guide (for your Clean Architecture solution)

## 1) What is a **database schema**?

Simple meaning:

A **schema** is like a folder/namespace inside one database.

- Database = whole office building
- Schema = one floor (or department)
- Tables = rooms on that floor

So yes, your idea is correct: you can create an `orders` schema and keep order-related tables there.

---

## 2) What your project currently uses

From your current code:

- `Infrastructure.Database.Schemas.Default = "public"`
- EF Core uses PostgreSQL (`UseNpgsql`)
- Current tables are being created under schema `public`

That means everything currently goes to `public.users`, `public.todo_items`, etc.

---

## 3) Should you create an `orders` schema?

Yes, you can. It is a good modular design.

### When it helps

- You want clear separation by business area.
- Many order tables will be added.
- Different teams own different modules.

### Recommendation for your case

Use this structure:

- `public` (shared/common tables)
- `orders` (order management tables)

This is clean and beginner-friendly.

---

## 4) How to use schema in this solution (EF Core + Npgsql)

## 4.1 Add schema constants

In `src/Infrastructure/Database/Schemas.cs`:

- Keep `Default = "public"`
- Add `Orders = "orders"`

## 4.2 Map order tables to orders schema

In each order entity configuration (`IEntityTypeConfiguration<T>`), map using:

- `builder.ToTable("orders", Schemas.Orders)`
- same for all other order tables

## 4.3 Ensure schema in migration

Migration should contain:

- `migrationBuilder.EnsureSchema("orders")`

Then EF creates `orders.orders`, `orders.order_requirements`, etc.

---

## 5) Full table design (columns, types, sample values)

Below is a practical design for your requirement.

> Notes:
> - Types are PostgreSQL-friendly.
> - `uuid` for internal IDs.
> - UTC timestamps in DB.
> - snake_case naming (matches your current setup).

---

## 5.1 `orders.orders` (Aggregate root)

| Column | Type | Null | Sample | Purpose |
|---|---|---:|---|---|
| id | uuid | No | `0d78...` | Internal PK |
| public_order_id | varchar(20) | No | `O-1001` | Human-friendly ID shown in UI |
| customer_id | uuid | No | `d1f3...` | FK to customer/user |
| source | varchar(30) | No | `Website`, `OperationsCall` | Order source |
| status | varchar(30) | No | `New` | Order lifecycle status |
| priority | varchar(20) | No | `Medium` | Priority |
| classification | varchar(40) | No | `Assignment` | Order type |
| coupon_code | varchar(50) | Yes | `NEW10` | Applied coupon |
| created_on_utc | timestamptz | No | `2026-05-25T10:15:00Z` | Created time |
| created_by | varchar(100) | No | `ops.admin@...` | Actor |
| row_version | bigint | No | `1` | Concurrency token |

Indexes:

- unique: `public_order_id`
- index: `customer_id`
- index: `(status, priority)`

---

## 5.2 `orders.order_requirements`

| Column | Type | Null | Sample | Purpose |
|---|---|---:|---|---|
| id | uuid | No | `f110...` | PK |
| order_id | uuid | No | `0d78...` | FK -> orders.id |
| received_on_utc | timestamptz | Yes | `2026-05-25T09:00:00Z` | Received timestamp |
| client_deadline_utc | timestamptz | Yes | `2026-05-28T18:29:00Z` | Canonical client deadline |
| tutor_deadline_utc | timestamptz | Yes | `2026-05-28T12:30:00Z` | Canonical tutor deadline |
| client_timezone | varchar(50) | Yes | `Asia/Kolkata` | Client timezone id |
| word_count | int | Yes | `2000` | Word count |
| subject | varchar(120) | Yes | `Management` | Subject |
| topic | varchar(200) | Yes | `Leadership` | Topic/title |
| client_source | varchar(50) | Yes | `Website` | Lead source |
| project_description | text | Yes | `Write a leadership report...` | Long requirements |
| updated_on_utc | timestamptz | Yes | `2026-05-25T11:00:00Z` | Last update |

Relation: one-to-one with order.

---

## 5.3 `orders.order_files`

| Column | Type | Null | Sample | Purpose |
|---|---|---:|---|---|
| id | uuid | No | `a11b...` | PK |
| order_id | uuid | No | `0d78...` | FK -> orders.id |
| category | varchar(30) | No | `ProjectFile`, `UploadedFile` | File grouping |
| file_name | varchar(255) | No | `brief.pdf` | Original name |
| storage_path | varchar(500) | No | `orders/O-1001/brief.pdf` | Blob/local path |
| file_url | varchar(500) | Yes | `/files/brief.pdf` | Public/secured url |
| mime_type | varchar(120) | Yes | `application/pdf` | Content type |
| size_bytes | bigint | No | `392812` | Size |
| uploaded_by | varchar(100) | No | `ops.user@...` | Actor |
| uploaded_on_utc | timestamptz | No | `2026-05-25T10:20:00Z` | Timestamp |

Relation: one order to many files.

---

## 5.4 `orders.order_class_delivery`

| Column | Type | Null | Sample | Purpose |
|---|---|---:|---|---|
| id | uuid | No | `cd11...` | PK |
| order_id | uuid | No | `0d78...` | FK -> orders.id |
| is_canvas_class | boolean | No | `true` | Canvas flag |
| canvas_auth_token_encrypted | text | Yes | `ENC(...)` | Encrypted token |
| canvas_url | varchar(300) | Yes | `https://canvas.edu/login` | Canvas URL |
| canvas_course_id | varchar(100) | Yes | `CSE101` | Course ID |
| updated_on_utc | timestamptz | Yes | `2026-05-25T12:00:00Z` | Last update |

Relation: one-to-one with order.

---

## 5.5 `orders.order_class_delivery_tasks`

| Column | Type | Null | Sample | Purpose |
|---|---|---:|---|---|
| id | uuid | No | `t401...` | PK |
| class_delivery_id | uuid | No | `cd11...` | FK -> order_class_delivery.id |
| serial_number | int | No | `1` | Row serial |
| task_title | varchar(200) | No | `Research Draft` | Task name |
| client_deadline_utc | timestamptz | Yes | `2026-05-25T18:30:00Z` | Client deadline |
| tutor_deadline_utc | timestamptz | Yes | `2026-05-25T12:30:00Z` | Tutor deadline |
| grade | numeric(5,2) | Yes | `85.00` | Grade |
| created_on_utc | timestamptz | No | `2026-05-25T12:10:00Z` | Timestamp |

Relation: one class delivery to many tasks.

---

## 5.6 `orders.order_task_submissions`

| Column | Type | Null | Sample | Purpose |
|---|---|---:|---|---|
| id | uuid | No | `s901...` | PK |
| task_id | uuid | No | `t401...` | FK -> tasks.id |
| submission_title | varchar(200) | No | `Draft v1` | Title |
| submission_deadline_utc | timestamptz | Yes | `2026-05-26T18:29:00Z` | Client submission deadline |
| tutor_submission_deadline_utc | timestamptz | Yes | `2026-05-26T12:30:00Z` | Tutor submission deadline |
| total_points | int | Yes | `100` | Max points |
| points_scored | int | Yes | `85` | Score |
| approx_word_count | int | Yes | `1800` | Approx words |
| submission_status | varchar(20) | No | `Graded` | Status enum |
| submission_type | varchar(30) | No | `Assignment` | Type enum |
| exam_weightage | numeric(5,2) | Yes | `0.00` | Weightage |
| exam_type | varchar(30) | No | `None` | Exam enum |
| updated_on_utc | timestamptz | Yes | `2026-05-26T13:00:00Z` | Last update |

Relation: one task can have multiple submission updates/history.

---

## 5.7 `orders.order_class_logins`

| Column | Type | Null | Sample | Purpose |
|---|---|---:|---|---|
| id | uuid | No | `cl11...` | PK |
| order_id | uuid | No | `0d78...` | FK -> orders.id |
| class_type | varchar(30) | No | `Canvas` | Class system |
| login_url | varchar(300) | Yes | `https://canvas.edu/login` | Login URL |
| username | varchar(200) | Yes | `user@email.com` | Username |
| password_encrypted | text | Yes | `ENC(...)` | Encrypted password |
| mfa_type | varchar(40) | Yes | `Duo` | MFA enum |
| mfa_owner | varchar(100) | Yes | `OpsTeamA` | Who has MFA setup |
| third_party_login_url | varchar(300) | Yes | `https://canvas-sso.edu` | 3rd party URL |
| third_party_username | varchar(200) | Yes | `user@email.com` | 3rd party username |
| third_party_password_encrypted | text | Yes | `ENC(...)` | Encrypted 3rd party pass |
| update_details_to_all | boolean | No | `true` | Broadcast change flag |
| updated_on_utc | timestamptz | Yes | `2026-05-25T12:45:00Z` | Last update |

---

## 5.8 `orders.order_billing`

| Column | Type | Null | Sample | Purpose |
|---|---|---:|---|---|
| id | uuid | No | `b771...` | PK |
| order_id | uuid | No | `0d78...` | FK -> orders.id |
| amount | numeric(12,2) | No | `120.00` | Total amount |
| currency | varchar(10) | No | `USD` | Currency enum |
| payment_status | varchar(30) | No | `HalfPaid` | Payment enum |
| payment_pending | boolean | No | `true` | Pending flag |
| plan_type | varchar(30) | Yes | `Standard` | Plan enum |
| team_viewer_payment_mode | varchar(30) | Yes | `Show` | Team viewer display mode |
| team_viewer_payment_value | int | Yes | `25` | Numeric value |
| price_calculator_mode | varchar(10) | Yes | `Show` | Show/hide |
| updated_on_utc | timestamptz | Yes | `2026-05-25T13:00:00Z` | Last update |

---

## 5.9 `orders.order_installments`

| Column | Type | Null | Sample | Purpose |
|---|---|---:|---|---|
| id | uuid | No | `i701...` | PK |
| billing_id | uuid | No | `b771...` | FK -> order_billing.id |
| amount | numeric(12,2) | No | `60.00` | Installment amount |
| installment_date | date | No | `2026-05-28` | Due date |
| status | varchar(20) | No | `Pending` / `Paid` | Installment status |
| marked_done_on_utc | timestamptz | Yes | `2026-05-25T14:00:00Z` | When paid |
| marked_done_by | varchar(100) | Yes | `ops.admin` | Actor |

---

## 5.10 `orders.order_audit_logs`

| Column | Type | Null | Sample | Purpose |
|---|---|---:|---|---|
| id | uuid | No | `lg11...` | PK |
| order_id | uuid | No | `0d78...` | FK -> orders.id |
| event_type | varchar(50) | No | `OrderStatusChanged` | Event |
| old_value_json | jsonb | Yes | `{"status":"New"}` | Old snapshot |
| new_value_json | jsonb | Yes | `{"status":"Assigned"}` | New snapshot |
| comment | text | Yes | `Assigned to tutor X` | Notes |
| changed_by | varchar(100) | No | `Admin1` | Actor |
| changed_on_utc | timestamptz | No | `2026-05-25T11:00:00Z` | Timestamp |

Append-only table.

---

## 5.11 `orders.sales_follow_ups`

| Column | Type | Null | Sample | Purpose |
|---|---|---:|---|---|
| id | uuid | No | `sf99...` | PK |
| order_id | uuid | No | `0d78...` | FK -> orders.id |
| channel | varchar(20) | No | `SMS` / `Email` | Send medium |
| message | text | No | `Please complete payment...` | Content |
| payment_link | varchar(500) | Yes | `https://...` | Optional link |
| sent_by | varchar(100) | No | `ops.user` | Actor |
| sent_on_utc | timestamptz | No | `2026-05-25T15:00:00Z` | Timestamp |
| delivery_status | varchar(30) | Yes | `Queued` / `Sent` | Delivery state |

---

## 6) How this maps to your UI tabs

## Requirements tab

Data source:

- `orders.orders`
- `orders.order_requirements`
- `orders.order_files`

Shows:

- time left (calculated from deadlines)
- received on
- tutor/client deadlines in IST/EST (converted in query layer)
- word count, coupon, subject, topic, project description, files

## Class Delivery tab

Data source:

- `orders.order_class_delivery`
- `orders.order_class_delivery_tasks`
- `orders.order_task_submissions`

Shows:

- canvas settings
- task table
- task edit dialog fields

## Class Login tab

Data source:

- `orders.order_class_logins`

Shows:

- class type, login url, username, MFA info, third-party login
- passwords/tokens are masked in API response

## Installments tab

Data source:

- `orders.order_billing`
- `orders.order_installments`

Shows:

- amount, currency, payment status, plan, installment rows, status actions

## All Orders tab

Data source:

- `orders.orders` filtered by same `customer_id`
- plus billing summary from `orders.order_billing`

Shows:

- order id, deadline, payment status, amount, order status

## Edit Order tab

Data source:

- mostly `orders.orders` + `orders.order_billing` + `orders.order_requirements`

Updates:

- classification, payment fields, coupon, status, payment status, deadline, priority, plan, add-ons, referencing, word count

## Logs tab

Data source:

- `orders.order_audit_logs`

Shows:

- old/new state, who changed, when changed

## Sales Follow-up tab

Data source:

- `orders.sales_follow_ups`

Shows:

- sent messages history and statuses

---

## 7) Enum handling in database (important)

You have 3 common options:

## Option A (recommended to start): store enum as text

Example:

- `status` column stores `New`, `Assigned`, `Completed`

Pros:

- easy to read in DB
- easy reporting
- easy debugging

Add DB check constraints for allowed values.

## Option B: lookup/master tables

Example tables:

- `orders.lk_order_status`
- `orders.lk_payment_status`

Pros:

- manageable by admin if values change often

Cons:

- more joins
- more complexity initially

## Option C: PostgreSQL enum types

Pros:

- strong DB-level type safety

Cons:

- migration changes can be trickier for beginners

### Practical recommendation for you

Start with **Option A (text + check constraints)**.  
Use lookup tables only for values that must be admin-configurable in future.

---

## 8) Relationship diagram (ERD)

```mermaid
erDiagram
	ORDERS ||--|| ORDER_REQUIREMENTS : has
	ORDERS ||--o{ ORDER_FILES : contains
	ORDERS ||--|| ORDER_CLASS_DELIVERY : has
	ORDER_CLASS_DELIVERY ||--o{ ORDER_CLASS_DELIVERY_TASKS : contains
	ORDER_CLASS_DELIVERY_TASKS ||--o{ ORDER_TASK_SUBMISSIONS : contains
	ORDERS ||--|| ORDER_CLASS_LOGINS : has
	ORDERS ||--|| ORDER_BILLING : has
	ORDER_BILLING ||--o{ ORDER_INSTALLMENTS : contains
	ORDERS ||--o{ ORDER_AUDIT_LOGS : records
	ORDERS ||--o{ SALES_FOLLOW_UPS : records
```

---

## 9) “How JSON response matches DB” example

Your API `GET /api/orders/{id}` can build `OrderDetailsResponse` by joining/projection:

- Root fields (`orderId`, `customerId`, `status`, `priority`, `classification`) <- `orders.orders`
- `requirements.*` <- `order_requirements` + `order_files`
- `classDelivery.*` <- `order_class_delivery` + tasks table
- `currentTaskSubmission.*` <- `order_task_submissions`
- `classLogin.*` <- `order_class_logins` (with masking)
- `billing.*` <- `order_billing` + `order_installments`
- `audit.statusHistory` <- `order_audit_logs`

So DB is normalized for correctness, but response is denormalized for UI convenience.

---

## 10) Beginner checklist for implementation

1. Add `Schemas.Orders = "orders"`.
2. Create order entities and entity configurations.
3. Map each order table with `ToTable("...", Schemas.Orders)`.
4. Generate migration and verify `EnsureSchema("orders")` exists.
5. Add indexes and FK constraints.
6. Implement command/query slices.
7. Build tab-wise UI calls from single details query + focused update commands.
8. Add audit log on every write.
9. Mask secrets in API response.
10. Store UTC, convert to IST/EST in query mapping.

---

## 11) Final answer to your main confusion

Yes, creating `orders` schema is valid and recommended for your new module.

- It improves organization.
- It fits DDD modularity.
- It does not conflict with Clean Architecture.
- Your UI still gets one combined response DTO, even if data comes from many normalized tables.
