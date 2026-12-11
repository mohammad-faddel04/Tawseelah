# Tawseelah Portfolio Project Plan

## 1. Purpose and approval status

This document records the approved scope, architecture, phases, and target file structure for Tawseelah. Current verified status: the Domain project and its focused tests are present; the Application project contains one request-ride command, handler, and validator, but has no Application test project and is not a completed vertical slice. Infrastructure, ride API endpoints/authentication, web client, and deployment remain planned.

The goal is a polished, explainable **ride-hailing portfolio application inspired by the core rider/driver experience of Uber**. It is not a claim that one developer is recreating Uber's global product, operations, safety systems, or scale.

The target-tree annotations below may be stale; they are not an authoritative inventory. Verify files against the workspace before treating anything as implemented. Generated files such as `bin/`, `obj/`, `node_modules/`, Angular build output, and EF-generated migration files are intentionally not exhaustively listed.

## 2. Project goals

### 2.1 Portfolio goals

- Demonstrate a complete rider-to-driver trip flow from browser to API to database and back.
- Show understandable domain rules, application use cases, persistence, API design, frontend work, tests, and Azure deployment.
- Explain important decisions and trade-offs in documentation and in a live demonstration.
- Keep the implementation small enough that the author can understand and defend the code.
- Clearly label real, simulated, and planned behavior.

### 2.2 Product goals for the demonstration

The demo will support:

- Rider and driver profiles, with one signed-in identity allowed to have both profiles.
- Driver availability, a demo vehicle, and vehicle/category display.
- Ride requests with pickup/drop-off information and a requested vehicle category.
- A bounded matching demonstration and a driver accepting one ride.
- Ride lifecycle: requested, matched, driver arrived, in progress, completed, cancelled, and rated.
- Rider and driver ride views, with real-time updates in the later phases.
- Fare quote/recording using an explicitly selected demo policy.
- Cancellation and no-show rules selected and documented for the demo market.
- Ride history, ratings, and a basic support-ticket workflow.
- A **mock/sandbox payment demonstration only**; no production card processing.
- Deployment to Azure with repeatable infrastructure configuration and cost/security notes.

### 2.3 Explicit non-goals

The project is not intended to reproduce every Uber product or to operate as a real transportation business. Unless later approved as a separate scope, it will not include:

- Global or multi-city production operations, guaranteed uptime, or Uber-scale throughput.
- Real dispatch guarantees, sophisticated geospatial optimization, or continuously optimized fleet balancing.
- Real-money payment processing, custody of funds, raw card data, or production wallet balances.
- Commercial driver identity checks, criminal background checks, insurance validation, or regulatory workflows.
- Emergency response operations, safety response centers, insurance claims, or legal/compliance certification.
- Food delivery, freight, autonomous vehicles, public transit, advertising, or enterprise accounts.
- A microservice per business area.
- AI features or AI-200 exam-preparation labs.

Azure is the hosting platform for the portfolio application. Azure resources will be added only when they serve the app or teach a relevant deployment/operations concept.

## 3. Proposed architecture

### 3.1 Application shape

Begin with a **modular monolith**: one API deployment and one relational database, organized by clear responsibilities. This keeps local development, testing, debugging, and Azure deployment understandable. Do not split rides, matching, or payments into separate microservices without measured reasons.

### 3.2 Logical layers

- **Domain**: business concepts, invariants, and domain events; no web framework, database provider, Azure SDK, or payment-provider dependency.
- **Application**: use cases, authorization coordination, validation, transaction boundaries, orchestration, and ports for payment strategies/cache.
- **Infrastructure**: PostgreSQL/EF Core, repository implementations, event delivery, payment sandbox adapter, and Azure integrations.
- **API**: authenticated HTTP contracts, endpoint mapping, HTTP error translation, and SignalR hub boundary.
- **Web**: Angular rider/driver/admin demonstration interfaces; no authoritative business rules.
- **Tests**: unit, application, persistence/API integration, and architecture-boundary checks.
- **Infrastructure as Code**: Bicep for repeatable Azure provisioning.

### 3.3 Proposed Azure hosting

The deployment design should be confirmed against current service availability, regional support, student/subscription benefits, and expected budget before provisioning.

- Angular standalone web app: Azure Static Web Apps.
- .NET API: Azure App Service for `Tawseelah.Api`, built from its Dockerfile.
- Relational database: Azure Database for PostgreSQL Flexible Server; use local PostgreSQL and Redis through Docker Compose.
- Cache: Azure Cache for Redis for the deployed demo when the driver-location cache is implemented.
- Secrets: managed identity and Azure Key Vault where supported; no credentials committed to the repository.
- Configuration: environment/app configuration, separating secrets from non-secret settings.
- Observability: Application Insights/Azure Monitor for request traces, exceptions, and basic health visibility.
- Real-time: begin with local SignalR; add Azure SignalR Service only if the deployed demonstration needs it.
- CI/CD: GitHub Actions for restore/build/test and a gated deployment workflow after the local pipeline is dependable.
- IaC: Bicep under `infra/`; include teardown and cost notes. Do not create resources until the cost and subscription are reviewed.

No Azure resource SKU, price, free-tier entitlement, or regional availability is guaranteed by this plan.

## 4. User roles and main journey

### Rider journey

1. Sign in to the demo environment.
2. Choose pickup/drop-off and vehicle category.
3. Review a fare estimate and request a ride.
4. See the ride as searching/pending.
5. See the assigned driver's name and vehicle details after acceptance.
6. Follow arrival, start, completion, or cancellation updates.
7. Review ride history and submit one rating for the driver.
8. Optionally open a support ticket for a ride.

### Driver journey

1. Sign in and open the driver view.
2. Set availability online or offline.
3. View a demo ride offer and accept it once.
4. Mark arrival, start, and complete the ride in valid order.
5. See ride history and submit one rating for the rider.

### Admin/demo operator journey

- Review support tickets and change ticket status.
- Manage demo vehicle categories/pricing only if required for the chosen presentation.
- No production identity administration or real financial operations.

## 5. Phases and completion gates

Phases are ordered by dependency. A phase is not complete merely because files compile; its gate includes tests and an understandable demonstration. Effort is intentionally not estimated here because learning pace and approved feature scope will affect it.

### Phase 0 — Senior review and project setup

**Purpose:** approve scope before adding more architecture.

**Learning:** Git/project structure, goals vs non-goals, architectural boundaries.

**Work:** retain the locked decisions in Section 8, verify local SDK/tooling, and use synthetic seeded demo identities/data.

**Gate:** senior approves the scope and the first end-to-end vertical slice. No speculative services are added.

### Phase 1 — Domain correctness and tests

**Purpose:** make the existing model consistent and demonstrate its invariants.

**Learning:** entities, value objects, aggregate boundaries, state transitions, domain events, unit testing.

**Status:** Domain implementation is present. The focused Domain test suite currently passes 39 tests; this is evidence for the covered rules, not proof that every invariant or production concern is complete.

**Work completed:** standardized money and timestamp types; validated key entity/value-object inputs; consolidated ride lifecycle into `RideStatus`; removed duplicate rating-policy abstractions; checked driver/vehicle/category eligibility; clarified profile/payment-method/rating rules; added deterministic cancellation-policy time; and added focused domain tests.

**Gate:** focused tests pass for ride lifecycle, cancellation/no-show boundaries, matching eligibility, ratings, money/location, support-ticket transitions, and profile behavior. Persistence/concurrency guarantees and additional edge-case coverage remain future work.

### Phase 2 — Application use cases

**Purpose:** make business operations callable without HTTP or a database.

**Learning:** commands/queries, use-case handlers, DTOs, validation, dependency inversion, transaction boundaries.

**Status:** incomplete. Only `RequestRideCommand`, its handler, and validator are present; there are no Application tests, endpoint wiring, or registered routing implementation.

**Work present:** a MediatR-based request-ride command and validator, basic result/validation abstractions, repository ports for rides and vehicle categories, and unit-of-work/routing interfaces. There is no Haversine routing implementation in the workspace. The command accepts a `RiderId` directly; trusted caller identity, active-rider checks, authorization, and race-safe active-ride enforcement must be addressed before exposing it through an API.

**Gate:** not passed. Add Application tests for validation, successful/failing request flows, caller ownership, missing/inactive profiles, and persistence failures. Then implement and register routing/persistence adapters and verify active-ride concurrency before calling this a vertical slice.

### Phase 3 — Persistence and concurrency

**Purpose:** persist demo state reliably.

**Learning:** PostgreSQL, relational modeling, EF Core, migrations, constraints, transactions, indexes, optimistic/concurrency handling.

**Work:** map domain objects, implement repositories, configure schema and database constraints, create migrations, persist ratings/tickets, and handle two drivers attempting to accept the same ride.

**Gate:** integration tests use a real test database, data survives process restart, and competing accept requests cannot both win.

### Phase 4 — HTTP API and demo identity

**Purpose:** expose use cases using clear and safe HTTP contracts.

**Learning:** REST/HTTP, JSON contracts, status codes, OpenAPI, authentication vs authorization, validation and error handling.

**Work:** replace the template weather endpoint, add rider/driver/ride/support endpoints and `/api/auth/demo-token`, obtain caller identity from validated JWT Bearer claims, and protect operations by role/profile ownership.

**Gate:** API integration tests cover successful journeys, invalid transitions, unauthenticated access, and cross-user access attempts.

### Phase 5 — Angular web experience

**Purpose:** let a reviewer demonstrate the system in a browser.

**Learning:** Angular components, routing, forms, HTTP services, accessibility, loading/error states, and frontend testing.

**Work:** implement rider, driver, and limited admin/support screens; wire them to the live API; display vehicle make/model/color/license details from the assigned vehicle; use a clear demo map or map provider only after approval.

**Gate:** the complete ride demonstration can be completed in the browser without manual database edits or direct endpoint calls.

### Phase 6 — Live ride updates

**Purpose:** show status changes without refreshing the page.

**Learning:** SignalR, authorized hub connections, groups, reconnects, and real-time event delivery.

**Work:** push accepted/arrived/started/completed/cancelled updates only to authorized participants of that ride.

**Gate:** a driver action appears in the rider view live; reconnect and authorization behavior are tested.

### Phase 7 — Demo payment boundary

**Purpose:** demonstrate payment concepts without charging real money.

**Learning:** payment lifecycle, provider abstraction, retries, idempotency, webhook verification concepts, refunds and ledger boundaries.

**Work:** create a clearly labeled fake/sandbox provider flow. Do not save raw card details or claim real payment processing.

**Gate:** repeated requests cannot create duplicate demo payment outcomes; failures are visible and documented.

### Phase 8 — Azure deployment

**Purpose:** host the portfolio application in Azure reproducibly.

**Learning:** Azure resource groups, deployment configuration, managed identity, Key Vault, Bicep, logs, health checks, and cost control.

**Work:** add Bicep and a safe deployment pipeline; host Angular on Static Web Apps and the API container on App Service, configure PostgreSQL Flexible Server and Redis, and document environment setup and teardown. Use Azure Developer CLI for reproducible provisioning where it fits the selected multi-service deployment.

**Gate:** a reviewer can follow deployment instructions; no secrets are committed; health, logs, and cost controls are demonstrated; resources can be removed after the demo.

### Phase 9 — Hardening and portfolio presentation

**Purpose:** make the work easy to evaluate and discuss.

**Learning:** test strategy, failure-mode analysis, performance basics, observability, technical communication.

**Work:** improve CI, add architecture/dependency checks, document trade-offs and limitations, provide synthetic demo data, and prepare screenshots or a short walkthrough.

**Gate:** clean build/test pipeline, repeatable demo, honest feature-status documentation, and the author can explain why key decisions were made.

## 6. Proposed final repository structure

This is the **target authored source/configuration/test/documentation** tree, not a verified workspace inventory. Its `[Existing]` annotations are stale in several sections; do not use them to infer that a file or phase exists. The phase-status summary above is authoritative, and every item should be checked against the workspace before use. Do not create every planned file up front.

```text
Tawseelah/
├── Tawseelah.slnx                                      [Existing]
├── ARCHITECTURE_GUIDE.md                               [Existing; beginner explanations]
├── PROJECT_PLAN.md                                     [Existing; project scope document]
├── README.md                                           [Planned; build, run, demo, deployment]
├── .editorconfig                                       [Planned]
├── .gitignore                                          [Planned if absent; verify before adding]
├── global.json                                         [Planned after SDK version approval]
├── Directory.Build.props                               [Planned; shared compiler settings]
├── Directory.Packages.props                            [Planned only if central package versions help]
│
├── Tawseelah.Domain/
│   ├── Tawseelah.Domain.csproj                         [Existing]
│   ├── Entities/
│   │   ├── Driver.cs                                   [Existing]
│   │   ├── PaymentMethod.cs                            [Existing]
│   │   ├── Ride.cs                                    [Existing]
│   │   ├── RideRating.cs                              [Existing]
│   │   ├── Rider.cs                                   [Existing]
│   │   ├── Subscription.cs                            [Existing; include only if demo scope uses it]
│   │   ├── SupportTicket.cs                           [Existing]
│   │   ├── Vehicle.cs                                 [Existing]
│   │   ├── VehicleCategory.cs                         [Existing]
│   │   └── WalletTransaction.cs                       [Existing; demo-only ledger concept]
│   ├── Enums/
│   │   ├── CancellationReason.cs                      [Existing]
│   │   ├── DriverStatus.cs                            [Existing]
│   │   ├── RideStatus.cs                              [Existing; unified ride lifecycle]
│   │   ├── TicketPriority.cs                          [Existing]
│   │   ├── TicketStatus.cs                            [Existing]
│   │   └── WalletTransactionType.cs                   [Existing]
│   ├── Events/
│   │   ├── IDomainEvent.cs                            [Existing]
│   │   └── RideDomainEvents.cs                        [Existing]
│   ├── Exceptions/
│   │   └── DomainRuleViolationException.cs             [Planned only if standard exceptions become unclear]
│   ├── Repositories/
│   │   ├── IDriverRepository.cs                       [Existing]
│   │   ├── IRideRepository.cs                         [Existing]
│   │   ├── IRiderRepository.cs                        [Existing]
│   │   ├── ISubscriptionRepository.cs                 [Existing; include only if used]
│   │   ├── ISupportTicketRepository.cs                [Existing]
│   │   ├── IVehicleRepository.cs                      [Existing]
│   │   └── IVehicleCategoryRepository.cs              [Existing; category/pricing lookup]
│   ├── Services/
│   │   ├── CancellationPolicy.cs                      [Existing]
│   │   ├── FareCalculator.cs                          [Existing]
│   │   ├── IFareCalculator.cs                         [Existing]
│   │   ├── IRideMatchingService.cs                    [Existing]
│   │   └── RideMatchingService.cs                     [Existing]
│   ├── Specifications/
│   │   └── RideAcceptanceSpecification.cs              [Planned only if matching rules need reusable composition]
│   └── ValueObjects/
│       ├── Location.cs                                [Existing]
│       └── Money.cs                                   [Existing; JOD-only demo money, rounded to fils]
│
├── Tawseelah.Application/
│   ├── Tawseelah.Application.csproj                    [Existing]
│   ├── Abstractions/
│   │   ├── ICacheService.cs                           [Existing; Redis-independent cache port]
│   │   ├── IClock.cs                                  [Existing; deterministic time seam]
│   │   ├── ICurrentUser.cs                            [Existing; trusted actor identity]
│   │   ├── IDomainEventDispatcher.cs                  [Existing; dispatch port]
│   │   ├── IPaymentStrategy.cs                        [Existing; application-owned payment port]
│   │   ├── IPaymentStrategyResolver.cs                [Existing; strategy selection port]
│   │   ├── IUnitOfWork.cs                             [Existing; save boundary]
│   │   ├── PaymentMethodKind.cs                       [Existing]
│   │   ├── PaymentOutcome.cs                          [Existing]
│   │   └── PaymentRequest.cs                          [Existing]
│   ├── Common/
│   │   ├── ApplicationError.cs                        [Existing]
│   │   ├── Result.cs                                  [Existing]
│   │   └── RideDomainEventCommitter.cs                 [Existing]
│   ├── Riders/
│   │   ├── GetRiderProfile/
│   │   │   └── GetRiderProfile.cs                     [Existing]
│   │   └── PaymentMethods/
│   │       └── ManagePaymentMethods.cs                 [Existing; provider token only]
│   ├── Drivers/
│   │   ├── SetAvailability/
│   │   │   └── SetAvailability.cs                      [Existing]
│   │   └── GetRideOffers/
│   │       └── GetRideOffers.cs                        [Existing]
│   ├── Rides/
│   │   ├── AcceptRide/AcceptRide.cs                   [Existing]
│   │   ├── CancelRide/CancelRide.cs                   [Existing]
│   │   ├── CompleteRide/CompleteRide.cs               [Existing]
│   │   ├── GetRideQueries/RideQueries.cs               [Existing]
│   │   ├── MarkDriverArrived/MarkDriverArrived.cs      [Existing]
│   │   ├── RateRide/RateRide.cs                       [Existing]
│   │   ├── RequestRide/RequestRide.cs                 [Existing]
│   │   └── StartRide/StartRide.cs                     [Existing]
│   ├── Support/
│   │   └── Tickets/SupportTickets.cs                   [Existing]
│
├── Tawseelah.Infrastructure/
│   ├── Tawseelah.Infrastructure.csproj                 [Existing]
│   ├── Configuration/
│   │   └── TawseelahOptions.cs                         [Planned only for validated runtime options]
│   ├── Persistence/
│   │   ├── TawseelahDbContext.cs                       [Planned]
│   │   ├── Configurations/
│   │   │   ├── DriverConfiguration.cs                  [Planned]
│   │   │   ├── PaymentMethodConfiguration.cs           [Planned]
│   │   │   ├── RideConfiguration.cs                   [Planned]
│   │   │   ├── RideRatingConfiguration.cs              [Planned]
│   │   │   ├── RiderConfiguration.cs                  [Planned]
│   │   │   ├── SupportTicketConfiguration.cs           [Planned]
│   │   │   ├── VehicleConfiguration.cs                [Planned]
│   │   │   ├── VehicleCategoryConfiguration.cs         [Planned]
│   │   │   └── WalletTransactionConfiguration.cs       [Planned]
│   │   ├── Migrations/
│   │   │   └── [EF Core generated migration files]     [Generated when persistence phase begins]
│   │   ├── Repositories/
│   │   │   ├── DriverRepository.cs                     [Planned]
│   │   │   ├── RideRepository.cs                       [Planned]
│   │   │   ├── RiderRepository.cs                      [Planned]
│   │   │   ├── SupportTicketRepository.cs              [Planned]
│   │   │   └── VehicleRepository.cs                    [Planned]
│   │   ├── Outbox/
│   │   │   ├── OutboxMessage.cs                        [Planned only if reliable async publishing is needed]
│   │   │   └── OutboxProcessor.cs                      [Planned only if reliable async publishing is needed]
│   │   └── UnitOfWork.cs                               [Planned if a dedicated unit-of-work is justified]
│   ├── Payments/
│   │   ├── CashPaymentStrategy.cs                      [Planned; demo payment]
│   │   ├── WalletPaymentStrategy.cs                    [Planned; demo-only wallet]
│   │   ├── SandboxCardPaymentStrategy.cs               [Planned; sandbox only]
│   │   └── PaymentStrategyResolver.cs                 [Planned]
│   ├── Time/
│   │   └── SystemClock.cs                              [Planned]
│   ├── Eventing/
│   │   └── DomainEventDispatcher.cs                    [Planned]
│   └── DependencyInjection.cs                          [Planned]
│
├── Tawseelah.Api/
│   ├── Tawseelah.Api.csproj                            [Existing]
│   ├── Dockerfile                                      [Planned; API container image]
│   ├── Program.cs                                     [Existing; replace template weather endpoint]
│   ├── Endpoints/
│   │   ├── RiderEndpoints.cs                           [Planned]
│   │   ├── DriverEndpoints.cs                          [Planned]
│   │   ├── RideEndpoints.cs                            [Planned]
│   │   ├── PaymentMethodEndpoints.cs                   [Planned; demo token only]
│   │   └── SupportTicketEndpoints.cs                   [Planned]
│   ├── Contracts/
│   │   ├── Requests/
│   │   │   ├── RequestRideRequest.cs                  [Planned]
│   │   │   ├── AcceptRideRequest.cs                   [Planned]
│   │   │   ├── CancelRideRequest.cs                   [Planned]
│   │   │   ├── RateRideRequest.cs                     [Planned]
│   │   │   └── SetAvailabilityRequest.cs               [Planned]
│   │   ├── Responses/
│   │   │   ├── RideResponse.cs                         [Planned]
│   │   │   ├── RideHistoryItemResponse.cs              [Planned]
│   │   │   ├── DriverSummaryResponse.cs                [Planned]
│   │   │   ├── VehicleSummaryResponse.cs               [Planned]
│   │   │   └── ErrorResponse.cs                        [Planned]
│   │   └── Support/
│   │       ├── CreateTicketRequest.cs                  [Planned]
│   │       └── TicketResponse.cs                      [Planned]
│   ├── Hubs/
│   │   └── RideUpdatesHub.cs                           [Planned in real-time phase]
│   ├── Middleware/
│   │   └── ExceptionHandlingMiddleware.cs              [Planned]
│   ├── Health/
│   │   └── HealthCheckExtensions.cs                    [Planned]
│   ├── Properties/
│   │   └── launchSettings.json                         [Existing]
│   ├── appsettings.json                               [Existing]
│   ├── appsettings.Development.json                   [Existing]
│   └── Tawseelah.Api.http                             [Existing; replace template request with demo requests]
│
├── Tawseelah.Web/                                      [Planned standalone Angular application]
│   ├── package.json                                   [Planned]
│   ├── package-lock.json                              [Generated and committed]
│   ├── angular.json                                   [Planned/generated by Angular CLI]
│   ├── tsconfig.json                                  [Planned/generated by Angular CLI]
│   ├── tsconfig.app.json                              [Planned/generated by Angular CLI]
│   ├── tsconfig.spec.json                             [Planned/generated by Angular CLI]
│   ├── proxy.conf.json                                [Planned for local API development]
│   └── src/
│       ├── index.html                                 [Planned]
│       ├── main.ts                                    [Planned]
│       ├── styles.css                                 [Planned]
│       ├── environments/
│       │   ├── environment.ts                         [Planned; no secrets]
│       │   └── environment.development.ts             [Planned; local API URL only]
│       └── app/
│           ├── app.ts                                 [Planned]
│           ├── app.html                               [Planned]
│           ├── app.config.ts                          [Planned]
│           ├── app.routes.ts                          [Planned]
│           ├── core/
│           │   ├── api/
│           │   │   ├── api-client.service.ts          [Planned]
│           │   │   └── api-error.interceptor.ts       [Planned]
│           │   ├── auth/
│           │   │   ├── auth.service.ts                [Planned]
│           │   │   └── auth.guard.ts                  [Planned]
│           │   ├── realtime/
│           │   │   └── ride-updates.service.ts        [Planned]
│           │   └── models/
│           │       ├── ride.model.ts                  [Planned]
│           │       ├── driver.model.ts                [Planned]
│           │       └── vehicle.model.ts               [Planned]
│           ├── features/
│           │   ├── rider/
│           │   │   ├── request-ride/
│           │   │   │   ├── request-ride.component.ts [Planned]
│           │   │   │   ├── request-ride.component.html [Planned]
│           │   │   │   └── request-ride.component.spec.ts [Planned]
│           │   │   ├── active-ride/
│           │   │   │   ├── active-ride.component.ts  [Planned]
│           │   │   │   ├── active-ride.component.html [Planned]
│           │   │   │   └── active-ride.component.spec.ts [Planned]
│           │   │   └── ride-history/
│           │   │       ├── ride-history.component.ts [Planned]
│           │   │       └── ride-history.component.html [Planned]
│           │   ├── driver/
│           │   │   ├── availability/
│           │   │   │   ├── availability.component.ts [Planned]
│           │   │   │   └── availability.component.html [Planned]
│           │   │   ├── ride-offers/
│           │   │   │   ├── ride-offers.component.ts  [Planned]
│           │   │   │   └── ride-offers.component.html [Planned]
│           │   │   └── active-trip/
│           │   │       ├── active-trip.component.ts  [Planned]
│           │   │       └── active-trip.component.html [Planned]
│           │   ├── support/
│           │   │   ├── ticket-list/
│           │   │   │   ├── ticket-list.component.ts  [Planned]
│           │   │   │   └── ticket-list.component.html [Planned]
│           │   │   └── ticket-detail/
│           │   │       ├── ticket-detail.component.ts [Planned]
│           │   │       └── ticket-detail.component.html [Planned]
│           │   └── shared/
│           │       ├── loading/
│           │       │   ├── loading.component.ts       [Planned]
│           │       │   └── loading.component.html     [Planned]
│           │       └── error/
│           │           ├── error.component.ts         [Planned]
│           │           └── error.component.html       [Planned]
│           └── testing/
│               └── demo-session.service.ts             [Planned only if approved demo identity is used]
│
├── tests/
│   ├── Tawseelah.Domain.Tests/
│   │   ├── Tawseelah.Domain.Tests.csproj              [Existing]
│   │   ├── Entities/
│   │   │   ├── RideLifecycleTests.cs                  [Existing]
│   │   │   ├── RiderAndDriverTests.cs                 [Existing]
│   │   │   ├── SubscriptionTests.cs                   [Existing]
│   │   │   └── SupportTicketTests.cs                  [Existing]
│   │   ├── Services/
│   │   │   ├── CancellationPolicyTests.cs             [Existing]
│   │   │   ├── FareCalculatorTests.cs                 [Existing]
│   │   │   └── RideMatchingServiceTests.cs             [Existing]
│   │   └── ValueObjects/
│   │       ├── LocationTests.cs                       [Existing]
│   │       └── MoneyTests.cs                          [Existing]
│   ├── Tawseelah.Application.Tests/
│   │   ├── Tawseelah.Application.Tests.csproj         [Existing]
│   │   ├── RidersDriversAndQueriesTests.cs             [Existing]
│   │   ├── Rides/
│   │   │   └── RideWorkflowTests.cs                    [Existing]
│   │   ├── Support/
│   │   │   └── SupportTicketTests.cs                   [Existing]
│   │   └── TestDoubles/
│   │       └── FakeServices.cs                        [Existing; in-memory repositories and fakes]
│   ├── Tawseelah.Infrastructure.Tests/
│   │   ├── Tawseelah.Infrastructure.Tests.csproj      [Planned]
│   │   ├── Persistence/
│   │   │   ├── RideRepositoryTests.cs                 [Planned]
│   │   │   └── ConcurrentRideAcceptanceTests.cs       [Planned]
│   │   └── Payments/
│   │       └── PaymentStrategyTests.cs                  [Planned]
│   ├── Tawseelah.Api.Tests/
│   │   ├── Tawseelah.Api.Tests.csproj                 [Planned]
│   │   ├── Rides/
│   │   │   ├── RequestRideEndpointTests.cs             [Planned]
│   │   │   └── RideAuthorizationTests.cs              [Planned]
│   │   └── Support/
│   │       └── SupportTicketEndpointTests.cs           [Planned]
│   └── Tawseelah.Architecture.Tests/
│       ├── Tawseelah.Architecture.Tests.csproj         [Planned]
│       └── DependencyDirectionTests.cs                [Planned]
│
├── infra/
│   ├── README.md                                       [Planned; prerequisites, cost, deploy, teardown]
│   ├── main.bicep                                      [Planned]
│   ├── main.bicepparam                                 [Planned; non-secret demo parameters]
│   ├── modules/
│   │   ├── app-service.bicep                           [Planned]
│   │   ├── static-web-app.bicep                        [Planned if selected]
│   │   ├── postgres.bicep                              [Planned]
│   │   ├── key-vault.bicep                             [Planned if required for chosen deployment]
│   │   ├── app-insights.bicep                          [Planned]
│   │   └── signalr.bicep                               [Planned only for hosted SignalR]
│   └── scripts/
│       ├── deploy.ps1                                  [Planned only if documented deployment needs a wrapper]
│       └── destroy.ps1                                 [Planned only if safe teardown wrapper is useful]
│
├── .github/
│   └── workflows/
│       ├── ci.yml                                      [Planned; restore/build/test]
│       └── deploy-demo.yml                             [Planned; protected/manual Azure deployment]
├── docker-compose.yml                                  [Planned; local PostgreSQL + Redis]
└── .vscode/
    ├── settings.json                                   [Existing; review]
    └── launch.json                                     [Existing; review before adding project launch configs]
```

## 7. Quality and acceptance requirements

### Code and architecture

- Domain has no dependency on API, EF Core, Azure SDKs, or frontend packages.
- API endpoints delegate to application use cases; controllers/endpoints do not own ride business rules.
- Infrastructure implements persistence/provider boundaries and does not become the home for business policy.
- Avoid abstractions that have no distinct use. Add an interface when it protects a real boundary or enables a real test seam, not automatically for every class.
- Use cancellation tokens for asynchronous application, database, and network operations.
- Prefer explicit, testable time and money behavior; avoid hidden static time dependencies in rules where time affects outcomes.
- Keep comments for non-obvious intent, invariants, security, and architectural trade-offs; do not comment obvious assignments.

### Testing

- Domain unit tests cover invariants and all supported state transitions.
- Application tests cover orchestration, identity ownership, and expected persistence/event calls.
- Infrastructure integration tests cover mappings, indexes/constraints, migrations, and concurrency.
- API tests cover HTTP semantics, authentication/authorization, validation, and error responses.
- Frontend tests cover key flows, empty/loading/error states, and accessible interactions.
- CI runs format/lint checks, build, and the appropriate automated test suites.

### Security and operations

- Never commit credentials, private tokens, connection strings, or real personal/payment data.
- Use synthetic demonstration data.
- Use trusted authentication claims for actor identity; do not trust user IDs supplied in request payloads as authorization.
- Use HTTPS for deployed traffic and least-privilege access to Azure resources.
- Capture useful structured logs and traces without logging secrets or sensitive location/payment data.
- Document cost assumptions and how to stop/remove Azure resources.

### Portfolio demonstration

- Demonstrate request -> match/accept -> arrival -> start -> completion -> rating.
- Demonstrate a rejected invalid transition and explain the domain reason.
- Demonstrate that vehicle details shown belong to the accepted ride.
- Demonstrate a failed or repeated request safely (for example, duplicate accept/payment simulation).
- Show tests and Azure deployment artifacts, then explain one deliberate trade-off and one known limitation.

## 8. Locked architecture and product decisions

The following decisions are approved and locked for this portfolio scope:

1. **Authentication:** seeded demo identities will use JWT Bearer authentication through `/api/auth/demo-token`; endpoints use `[Authorize]` and application handlers consume trusted identity through `ICurrentUser`. The demo-token endpoint is not a production authentication design.
2. **Currency and database precision:** single currency JOD, represented as `NUMERIC(18,3)` in PostgreSQL. `Money` validates non-negative amounts and rounds to 3 decimal places (fils).
3. **Cancellation policy:** a 2.000 JOD demo fee applies to rider cancellation at or after 5 minutes following driver acceptance; a rider no-show can incur the same fee after the driver has waited 5 minutes from recorded arrival. This is a project rule, not a claim about Uber policy.
4. **Maps and distance:** standalone Angular is planned to use Leaflet + OpenStreetMap; the backend must calculate trusted distance and must not trust client-supplied travel time. No routing implementation or working request quote currently exists; select and test route-estimation behavior before claiming this decision is implemented.
5. **Azure hosting:** Angular on Azure Static Web Apps; `Tawseelah.Api` on Azure App Service; Azure Database for PostgreSQL Flexible Server; Redis; provisioned with Bicep.
6. **Local development:** `docker-compose.yml` runs PostgreSQL and Redis; `Tawseelah.Api/Dockerfile` builds the API container.
7. **Payment strategy pattern:** `IPaymentStrategy` and `IPaymentStrategyResolver` live in `Tawseelah.Application/Abstractions/`. Phase 7 implements `CashPaymentStrategy`, `WalletPaymentStrategy`, and `SandboxCardPaymentStrategy` in `Tawseelah.Infrastructure/Payments/`. Payments remain simulated/sandbox-only.
8. **Cache boundary:** `ICacheService` (or a narrower driver-location cache interface) lives in `Tawseelah.Application/Abstractions/`; Redis is an infrastructure implementation.
9. **Frameworks:** keep .NET 10 (`net10.0`) and use standalone Angular.
10. **Azure region and budget:** verify service availability and cost for the selected subscription before provisioning; this operational check does not change the selected hosting architecture.
11. **Demo feature scope:** subscriptions, wallet views, admin support workflows and payment types remain portfolio demonstrations, not commercial financial or identity operations.

## 9. Important limitations to communicate

- “Uber-inspired” describes the demo’s ride-hailing workflow; it does not mean Uber feature parity.
- Driver matching is a portfolio demonstration, not production dispatch optimization.
- Location and fare data may be simulated unless a map/routing service is explicitly integrated.
- Payment is mock/sandbox only; wallet and transaction types are not a regulated financial ledger.
- Azure deployment demonstrates cloud hosting and operational basics; it does not establish production-grade availability, security certification, or scale.
- Domain events are not durable or delivered to other systems until a tested dispatch/persistence design is implemented.
- Current files and the existing architecture guide are not proof that future phases are complete.

## 10. Review checklist

- [ ] Senior approves goals, non-goals, and demo audience.
- [ ] Senior approves modular-monolith direction and dependency boundaries.
- [ ] User and senior approve the phase gates and acceptance criteria.
- [x] Currency, cancellation policy, demo identity, map choice, payment strategy boundary, and hosting topology are locked in Section 8.
- [ ] Azure hosting option, region, and cost controls are reviewed before deployment.
- [x] Phase 1 domain correctness and focused tests are complete for the current portfolio scope.
- [ ] Phase 2 Application use cases and focused tests are complete for the current vertical slice.
- [ ] README and architecture guide will distinguish implemented, tested, simulated, and planned items.
