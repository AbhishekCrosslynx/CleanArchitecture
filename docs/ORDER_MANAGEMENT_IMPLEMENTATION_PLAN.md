# Order Management Implementation Plan (DDD + Clean Architecture + Vertical Slice)

## 1) Why this design (simple analogy first)

Think of this system like an airport:

- **Domain layer** = airport rules (who can board, security checks, flight state changes).  
- **Application layer** = staff workflows (check-in, gate updates, baggage updates).  
- **Infrastructure layer** = real systems (database, file storage, encryption, external SMS/email).  
- **API/UI layers** = counters and screens where users/operators interact.

If we design from UI first, the backend becomes fragile when UI changes.  
If we design from **workflow + business rules first**, UI can evolve safely.

So the approach should be:

1. Model business truth in Domain.
2. Implement use-cases as vertical slices.
3. Build UI-specific response models from query projections.

---

## 2) Scope summary from your requirement

You need:

- Client-side order creation flow.
- Operations-side order creation/editing flow.
- Rich order details with tabs:
  - Requirements
  - Class Delivery
  - Class Login
  - Installments
  - All Orders (same customer history)
  - Edit Order
  - Logs
  - Sales Follow-up
- File upload support.
- Detailed status/payment/priority/classification management.
- Full auditability.

---

## 3) Core architecture decisions

### 3.1 Workflow-first domain, UI-first query DTOs

- **Commands** (writes) follow business workflow and invariants.
- **Queries** (reads) can shape data exactly like your UI JSON.

This means: do **not** force aggregate structure to mirror tab JSON one-to-one.

### 3.2 Aggregate boundaries

Use one main aggregate (`Order`) and separate high-churn/sensitive parts into supporting aggregates/entities where needed.

### 3.3 Keep vertical slices feature-oriented

Each use-case gets its own folder with:

- `Command/Query`
- `Handler`
- `Validator`
- contracts/response mapping where needed

---

## 4) Proposed backend folder structure for this solution

Based on current projects in your solution:

- `src/Domain`
- `src/Application`
- `src/Infrastructure`
- `src/SharedContracts`
- `src/Web.Api`

### 4.1 Domain

```text
src/Domain/
  Orders/
	Order.cs
	OrderErrors.cs
	OrderStatus.cs
	OrderPriority.cs
	OrderClassification.cs

	ValueObjects/
	  Money.cs
	  DeadlineWindow.cs
	  RequirementSnapshot.cs
	  ServiceSelection.cs

	Events/
	  OrderCreatedDomainEvent.cs
	  OrderStatusChangedDomainEvent.cs
	  OrderDeadlineChangedDomainEvent.cs
	  OrderPaymentStatusChangedDomainEvent.cs
	  InstallmentMarkedPaidDomainEvent.cs

	ClassDelivery/
	  OrderClassDelivery.cs
	  ClassDeliveryTask.cs
	  SubmissionStatus.cs
	  SubmissionType.cs
	  ExamType.cs

	ClassLogin/
	  OrderClassLogin.cs
	  ClassType.cs
	  MfaType.cs

	Billing/
	  OrderBilling.cs
	  Installment.cs
	  PaymentStatus.cs
	  Currency.cs
	  PlanType.cs
	  AddonType.cs

	Audit/
	  OrderAuditLog.cs
	  SalesFollowUp.cs
```

### 4.2 Application (vertical slices)

```text
src/Application/Orders/
  CreateByClient/
  CreateByOperations/
  GetDetails/
  UpdateRequirements/
  UpdateClassDeliveryConfig/
  AddClassDeliveryTask/
  EditClassDeliveryTask/
  UpdateTaskSubmission/
  UpdateClassLogin/
  UpdateBilling/
  CreateInstallmentPlan/
  MarkInstallmentPaid/
  EditOrderCore/
  GetCustomerOrders/
  AddSalesFollowUp/
  GetLogs/
```

Each folder should include:

- `*.cs` command/query record
- `*Handler.cs`
- `*Validator.cs`

### 4.3 Infrastructure

```text
src/Infrastructure/
  Database/
	Configurations/
	  OrderConfiguration.cs
	  OrderRequirementConfiguration.cs
	  OrderFileConfiguration.cs
	  OrderClassDeliveryConfiguration.cs
	  OrderClassDeliveryTaskConfiguration.cs
	  OrderTaskSubmissionConfiguration.cs
	  OrderClassLoginConfiguration.cs
	  OrderBillingConfiguration.cs
	  OrderInstallmentConfiguration.cs
	  OrderAuditLogConfiguration.cs
	  SalesFollowUpConfiguration.cs
	Migrations/

  Files/
	IFileStorage.cs
	LocalFileStorage.cs (or AzureBlobFileStorage.cs later)

  Security/
	ISecretProtector.cs
	SecretProtector.cs

  Notifications/
	ISalesFollowUpSender.cs
	SmsFollowUpSender.cs
	EmailFollowUpSender.cs
```

### 4.4 SharedContracts

```text
src/SharedContracts/
  ApiRoutes/
	OrderRoutes.cs

  DTOs/Orders/
	Requests/
	  CreateOrderByClientRequest.cs
	  CreateOrderByOperationsRequest.cs
	  EditOrderRequest.cs
	  UpdateClassLoginRequest.cs
	  ...
	Responses/
	  OrderDetailsResponse.cs
	  OrderListItemResponse.cs
	  InstallmentResponse.cs
	  AuditLogResponse.cs
```

### 4.5 Web.Api endpoints

```text
src/Web.Api/Endpoints/Orders/
  CreateByClient.cs
  CreateByOperations.cs
  GetById.cs
  GetCustomerOrders.cs
  UpdateRequirements.cs
  UpdateClassDeliveryConfig.cs
  AddClassDeliveryTask.cs
  EditClassDeliveryTask.cs
  UpdateTaskSubmission.cs
  UpdateClassLogin.cs
  UpdateBilling.cs
  CreateInstallmentPlan.cs
  MarkInstallmentPaid.cs
  EditOrderCore.cs
  GetLogs.cs
  AddSalesFollowUp.cs
```

---

## 5) Domain model and aggregate plan

## 5.1 Aggregate root: `Order`

Core fields:

- `Id` (Guid internal PK)
- `PublicOrderId` (`O-1001` style)
- `CustomerId`
- `Status`, `Priority`, `Classification`
- `CreatedOnUtc`, `CreatedBy`, `Source`
- `CouponCode`
- `Requirements` (value object)
- `BillingSnapshot` (or linked billing aggregate)

Business methods:

- `Assign(...)`
- `Reassign(...)`
- `ChangeStatus(...)` with transition checks
- `ChangeDeadline(...)`
- `ApplyCoupon(...)`
- `UpdateRequirements(...)`

### 5.2 Supporting entities/aggregates

- **OrderRequirements** (subject/topic/description/deadlines/word count/source)
- **OrderFiles** (metadata only; storage outside DB)
- **OrderClassDelivery** and **Tasks**
- **TaskSubmission** (if you need edits/history)
- **OrderClassLogin** (encrypted secret fields)
- **OrderBilling** and **Installments**
- **OrderAuditLog** (append-only)
- **SalesFollowUp** (append-only)

---

## 6) Enums to add (Domain)

- `OrderStatus`: New, Assigned, Rework, Completed, Cancelled, Reassigned, Unassigned, Refunded, Disputed, Garbage, Duplicate
- `OrderPriority`: Low, Medium, High, UltraHigh
- `OrderClassification`: Assignment, OnlineCourse, Dissertation, TimedExam, ProctoredExam, SelfPacedCourse
- `PaymentStatus`: Unpaid, HalfPaid, FullPaid, Disputed, Chargeback, FullRefunded, PartialRefunded, Cancelled
- `Currency`: USD, CAD, GBP, AUD, NZD, SGD
- `PlanType`: Limited, Standard, Premium
- `AddonType`: ReworkResolution, SupportPriority, TurnitinReport
- `ClassType`: Canvas, Blackboard, Pearson, Cengage, Miscellaneous, D2L
- `MfaType`: None, Duo, Okta, Microsoft, GoogleAuthenticator, OneProtect, SecurityQuestion, Miscellaneous
- `SubmissionStatus`: Unsubmitted, Submitted, Graded
- `SubmissionType`: Discussion, DiscussionReply, Assignment, Miscellaneous, Quiz, Exam, ProctoredExam
- `ExamType`: None (expand later)
- `InstallmentStatus`: Pending, Paid, Overdue

Recommendation: persist enum values as strings in DB for readability and safer migrations.

---

## 7) Database design (tables + mapping)

## 7.1 Tables

1. `orders`
2. `order_requirements`
3. `order_files`
4. `order_class_delivery`
5. `order_class_delivery_tasks`
6. `order_task_submissions`
7. `order_class_logins`
8. `order_billing`
9. `order_installments`
10. `order_audit_logs`
11. `sales_follow_ups`
12. `coupon_codes` (optional if coupon master is internal)
13. `order_coupon_usages` (optional if history required)

## 7.2 Relationships

- `orders 1:1 order_requirements`
- `orders 1:N order_files`
- `orders 1:1 order_class_delivery`
- `order_class_delivery 1:N order_class_delivery_tasks`
- `order_class_delivery_tasks 1:N order_task_submissions`
- `orders 1:1 order_class_logins`
- `orders 1:1 order_billing`
- `order_billing 1:N order_installments`
- `orders 1:N order_audit_logs`
- `orders 1:N sales_follow_ups`

## 7.3 Persistence concerns

- Add optimistic concurrency token (`RowVersion`) on mutable tables.
- Store all date-times in UTC; convert to IST/EST in read model.
- Encrypt class login passwords/token columns at rest.
- Use soft delete only where business requires recoverability.

---

## 8) API contract strategy

### 8.1 Command endpoints (write)

- `POST /api/orders/client`
- `POST /api/orders/operations`
- `PATCH /api/orders/{id}/requirements`
- `PATCH /api/orders/{id}/class-delivery`
- `POST /api/orders/{id}/class-delivery/tasks`
- `PATCH /api/orders/{id}/class-delivery/tasks/{taskId}`
- `PATCH /api/orders/{id}/tasks/{taskId}/submission`
- `PATCH /api/orders/{id}/class-login`
- `PATCH /api/orders/{id}/billing`
- `POST /api/orders/{id}/installments`
- `PATCH /api/orders/{id}/installments/{installmentId}/mark-paid`
- `PATCH /api/orders/{id}` (edit order core)
- `POST /api/orders/{id}/sales-follow-up`

### 8.2 Query endpoints (read)

- `GET /api/orders/{id}` (returns full tab-ready payload)
- `GET /api/customers/{customerId}/orders?status=Assigned`
- `GET /api/orders/{id}/logs`

Your provided JSON can be your `OrderDetailsResponse` shape.

---

## 9) Frontend plan (Blazor WebAssembly + Operations UI)

Current UI projects include `src/UI/Operations` and shared UI services in `src/UI/Shared`.

### 9.1 Feature foldering in Operations UI

```text
src/UI/Operations/
  Pages/
	Orders/
	  OrdersPage.razor
	  OrderDetailsPage.razor
	  Components/
		Tabs/
		  RequirementsTab.razor
		  ClassDeliveryTab.razor
		  ClassLoginTab.razor
		  InstallmentsTab.razor
		  AllOrdersTab.razor
		  EditOrderTab.razor
		  LogsTab.razor
		  SalesFollowUpTab.razor
		Dialogs/
		  CreateOrderDialog.razor
		  EditClassDeliveryTaskDialog.razor
		  AddInstallmentDialog.razor

  Services/
	Api/
	  IOrderService.cs
	  OrderService.cs

  State/
	OrderDetailsState.cs
	CustomerOrdersState.cs
```

### 9.2 UI state pattern

Follow your existing Todo pattern:

- Components bind to `OrderDetailsState`.
- State calls `IOrderService`.
- State emits `OnChange` to refresh tabs.

Why: tabbed pages need shared, synchronized data without duplicate API calls.

### 9.3 UX specifics

- Show masked values for secrets (`******`/`****hidden****`).
- Use per-tab save operations (smaller payloads, less conflict).
- Use optimistic UI carefully for quick fields (status/payment), pessimistic for sensitive edits.
- Add loading and unsaved-changes indicators per tab.

---

## 10) Vertical slice rollout plan (phased)

## Phase 1: Foundations + Order intake

- Add domain entities/enums/value objects.
- Add DB tables + EF configurations + migration.
- Implement:
  - `CreateByClient`
  - `CreateByOperations`
  - `GetDetails` (minimum sections: core + requirements + billing)
- Add `IOrderService` and minimal Operations UI form.

## Phase 2: Requirements + Files + Edit core

- File storage abstraction and upload endpoint.
- Requirements tab end-to-end.
- Edit order core tab end-to-end.
- Add audit log entries for every update.

## Phase 3: Class delivery + submissions

- ClassDelivery config endpoints.
- Task list + task edit dialog endpoints.
- Submission status/type workflow.

## Phase 4: Class login + security hardening

- ClassLogin endpoints.
- Encryption for secret fields.
- Role/permission restrictions.

## Phase 5: Installments + customer orders + sales follow-up

- Installment plan management.
- Customer all-orders query.
- Follow-up send/store pipeline (email/SMS integration later).

## Phase 6: Observability + hardening

- Metrics, logs, tracing.
- Concurrency conflict handling.
- Performance tuning of `GetDetails` projection.

---

## 11) Rules/invariants to explicitly implement

1. Status transition matrix (allowed old -> new statuses).
2. Tutor deadline cannot be after client deadline (if policy requires).
3. Installment sum validation vs total amount.
4. `Completed` status requires valid completion criteria (policy-based).
5. Sensitive fields only editable by authorized roles.
6. Every write operation generates audit trail with old/new values.

---

## 12) Security and compliance checklist

- Encrypt: class password, third-party password, auth token.
- Mask secrets in API responses and logs.
- Apply role-based authorization at endpoint and handler levels.
- Use anti-forgery/token-safe calls if needed for your auth model.
- Restrict file upload MIME types and file size.
- Virus-scan uploads if available in infra.

---

## 13) Testing strategy

### 13.1 Domain tests (Application.Tests.L0)

- Status transition rules.
- Deadline and payment invariants.
- Installment validations.

### 13.2 API integration tests (WebApi.Tests.L1)

- Endpoint authorization behavior.
- Request validation failures.
- Happy-path write and read projections.

### 13.3 UI tests (manual + component tests as available)

- Tab save flows.
- Dialog edit/save validation.
- Concurrency conflict UX behavior.

---

## 14) Definition of done (DoD)

A feature slice is done only when:

1. Domain rule implemented and tested.
2. Application handler + validation completed.
3. Endpoint wired and secured.
4. Migration created and applied.
5. Operations UI tab/dialog integrated.
6. Audit log entry confirmed.
7. Tests pass.

---

## 15) Common mistakes to avoid

1. Modeling entities to match screen tabs directly.
2. Massive single aggregate with all mutable fields.
3. Storing local times instead of UTC.
4. Returning plaintext credentials in DTOs.
5. Mixing query projection concerns into domain entities.

---

## 16) Practical next step in this repo

Start with these first slices:

1. `CreateByOperations`
2. `GetOrderDetails`
3. `EditOrderCore`
4. `UpdateRequirements`

This gives you immediate usable UI and a stable base for remaining tabs.

---

## 17) Final guidance for “frontend shape vs workflow” question

Use both, but in the right place:

- **Domain/Application (writes):** workflow and invariants first.
- **SharedContracts/UI (reads):** frontend shape first.

That combination gives long-term maintainability with fast UI delivery.
