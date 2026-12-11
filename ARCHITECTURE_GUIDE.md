# Tawseelah Architecture Guide

This document explains the architecture we are following for the Tawseelah project in plain, beginner-friendly language.

The main idea is simple:

- The domain layer contains business rules.
- The application layer contains use cases.
- The infrastructure layer handles databases, external services, and integrations.
- The API layer exposes endpoints.
- The frontend is separate and communicates with the API.

This is a reasonable starting structure for a small Uber-inspired portfolio demo. It is not, by itself, sufficient architecture for a production ride-hailing service.

**Version note:** The approved and current backend target is .NET 10 (`net10.0`); the frontend is planned as standalone Angular.

---

## 1. Current Status: What Phase Are We In?

The Domain model and its focused tests are present. The Application layer is incomplete: it contains one request-ride command, handler, and validator, but no Application test project, registered routing implementation, or API wiring. The next gate is to complete and test this use case before starting Infrastructure persistence.

This means:

- The available Domain test project currently passes 39 focused tests.
- One Application request-ride flow is present in source, but it has not been tested end-to-end.
- We have not yet implemented database persistence, API endpoints/authentication, or Angular screens.

These are partial foundations, not a complete ride-hailing system. Persistence, API endpoints/authentication, frontend, payment implementations, and Azure deployment remain future phases.

---

## 2. What Architecture Are We Following?

We are using a combination of:

### 2.1 Clean Architecture

Clean Architecture means:

- The core business logic lives in the center.
- Outer layers depend inward.
- The domain does not depend on the database, API, or framework.

Why this matters:

- Easier to test
- Easier to change
- Less coupling
- Better business logic control

### 2.2 DDD (Domain-Driven Design)

DDD is about modeling the problem as the business sees it.

For example:

- Rider is a domain concept
- Driver is a domain concept
- Ride is a domain concept
- PaymentMethod is a domain concept
- SupportTicket is a domain concept

We model these as real business objects, not as simple database tables only.

### 2.3 CQRS

CQRS means:

- Commands = write operations
- Queries = read operations

Examples:

- Command: RequestRideCommand
- Command: AcceptRideCommand
- Query: GetActiveRideQuery
- Query: GetRideHistoryQuery

Why this is useful:

- Write logic and read logic are separated cleanly
- Easier to scale
- Easier to maintain

### 2.4 SOLID Principles

We want to follow SOLID as we grow:

- Single Responsibility Principle (SRP)
- Open/Closed Principle (OCP)
- Liskov Substitution Principle (LSP)
- Interface Segregation Principle (ISP)
- Dependency Inversion Principle (DIP)

In simple terms:

- A class should do one main job.
- A class should be open for extension but closed for modification.
- Interfaces should be small and focused.
- High-level code should depend on abstractions, not concrete implementations.

---

## 3. Why This Project Needs Layers

A ride-hailing system has many concerns:

- Business rules
- Database access
- Payment processing
- GPS and routing
- Web APIs
- Messaging
- Front-end screens
- Real-time updates

If all of these are mixed together, the code becomes messy and hard to change.

So we split the system into layers.

---

## 4. The Main Layers of the Project

### Phase 1: Domain Layer

Purpose:

- Contains core business rules
- Contains entities and aggregates
- Contains value objects
- Contains domain services
- Does not own persistence repository interfaces; application ports belong in the Application layer

This layer should have no knowledge of:

- EF Core
- Controllers
- Angular
- Redis
- Kafka
- HTTP
- SQL queries

It only knows business rules.

Examples from our domain:

- Rider
- Driver
- Ride
- Vehicle
- VehicleCategory
- SupportTicket
- PaymentMethod
- Subscription

Good example:

- A ride should not be completed unless it was accepted.
- A driver should not be marked online if they are suspended.
- A rider cannot have duplicate default payment methods.

These are domain rules.

### Phase 2: Application Layer (In progress; not yet a completed vertical slice)

Purpose:

- Contains use cases and orchestration logic
- Coordinates domain objects
- Uses MediatR request/handler contracts in the current implementation; keep the dependency contained to Application

This layer depends on the domain layer.

It is where we write logic like:

- RequestRideCommand
- AcceptRideCommand
- AddFundsCommand
- SubmitSupportTicketCommand
- RateTripCommand

This layer is responsible for application behavior, not database details.

### Phase 3: Infrastructure Layer

Purpose:

- Implements database access
- Implements repository interfaces
- Integrates with EF Core, PostgreSQL, and Redis; adapts payment and event ports when those features are implemented

This layer depends on the application and domain layers.

Examples of things here:

- TawseelahDbContext
- RideRepository
- RiderRepository
- DriverRepository
- Redis driver-location/cache implementation
- Demo payment strategies
- Bicep provisioning for the selected Azure hosting design
- A backend routing/distance implementation (not present yet)

### Phase 4: API Layer

Purpose:

- Exposes endpoints to the frontend
- Handles HTTP requests
- Uses authentication and authorization
- Calls application commands/queries

Planned API features include:

- RiderController
- DriverController
- RideController
- AdminController
- SignalR Hub

### Phase 5: Frontend Layer (Angular)

Purpose:

- User-facing screens
- Rider portal
- Driver portal
- Admin portal

This layer does not contain business rules.

It must ask the API for data or send commands.

### Phase 6: Real-Time Updates

Purpose:

- Send authorized ride status updates to rider and driver clients through SignalR.
- Keep reliable asynchronous delivery out of scope until persistence and an outbox are implemented.

Matching is a bounded synchronous portfolio flow at this stage; a message broker is not part of the selected architecture.

---

## 5. Why Domain Layer Is First

The domain must come first because it explains the real business.

If you start with controllers and database tables first, you usually end up with code that is:

- hard to understand
- hard to test
- hard to change
- not true to the business

The domain model tells us:

- what the system is
- what rules must always be true
- what objects exist
- how business actions work

The Domain foundation is present. Complete and test the Application request flow before moving to persistence.

---

## 6. Core Domain Concepts in Tawseelah

### 6.1 Rider

A rider is someone who requests rides and pays for them.

Responsibilities:

- manage wallet balance
- add payment methods
- choose default payment method
- request rides
- view ride history

Possible fields:

- Id
- Name
- Phone
- WalletBalance
- PaymentMethods

Important business rules:

- Balance cannot go below zero unless allowed by policy
- A rider may have multiple payment methods but only one default
- Duplicate payment methods should be prevented

### 6.2 Driver

A driver is someone who accepts rides and drives the customer.

Responsibilities:

- go online/offline
- accept ride requests
- get ratings
- track earnings

Possible fields:

- Id
- Name
- Phone
- IsOnline
- Status
- Ratings
- Earnings

Rules:

- A suspended driver cannot accept rides
- Only active drivers should be matched
- Accepting a ride means the driver is now assigned to that trip

### 6.3 Vehicle

A vehicle belongs to a driver.

Responsibilities:

- represent the car used for rides
- store model, make, license plate

### 6.4 VehicleCategory

This describes the ride type.

Examples:

- Economy
- Taxi
- Package

It contains:

- BaseFare
- PricePerKm
- PricePerMin

This domain object is important because fare calculation depends on it.

### 6.5 Ride

The ride is the center of the system.

This is the key aggregate.

It contains:

- RiderId
- DriverId
- Pickup point
- Dropoff point
- Fare
- One lifecycle status
- Created time
- Acceptance time
- Driver-arrival and ride-start time
- Completion time

Important business rules:

- A ride must have pickup and dropoff data
- Fare cannot be negative
- A ride cannot be started before driver arrival or completed before it starts
- A ride cannot be cancelled after completion
- A ride can have cancellation reasons

### 6.6 SupportTicket

This is the support workflow for complaints, issues, and disputes.

Possible info:

- RideId
- RaisedBy
- IssueText
- AdminResponse
- Status
- Priority

Important rules:

- Ticket must have issue text
- Ticket can be resolved only when there is a response
- A closed ticket should not be reopened in the same way

### 6.7 Subscription

This allows a rider to have a discount or membership perks.

Examples:

- subscription discount
- special delivery perks
- loyalty benefit

---

## 7. Domain Rules We Are Modeling

These are the rules we must protect in the domain layer.

### 7.1 Payment Rules

- Payment methods must be valid
- Default payment method must be unique
- A rider can have many payment methods but one default
- A ride must have a valid fare before completion

### 7.2 Driver Rules

- Driver should be online before being matched
- Driver should not accept a ride if they are suspended
- Driver should not be assigned to an already completed ride

### 7.3 Ride Rules

- Ride status should be valid
- Ride must not be completed without acceptance
- Ride cannot be cancelled after completion
- Cancellation reason should be tracked

### 7.4 Ticket Rules

- Ticket must have issue description
- Ticket priority can be tracked
- Resolved or closed tickets cannot be treated as open again

---

## 8. Repository Interfaces in the Domain

Repository interfaces are contracts for persistence.

We do not implement them in the domain layer; we just define the contract.

Examples:

- IRiderRepository
- IDriverRepository
- IRideRepository
- IVehicleRepository
- ISupportTicketRepository
- ISubscriptionRepository

Why important:

- The domain says "what needs to be stored"
- The infrastructure says "how it is stored"

This keeps the core business independent from EF Core or PostgreSQL.

---

## 9. Value Objects

Value objects are special domain concepts that are defined by their value, not just by ID.

Examples in our project:

- Location
- Money

### Location

A location should not just be a random string.

Why:

- Coordinates are meaningful
- Latitude/longitude must be valid
- GPS values should be validated

### Money

Money should not just be a decimal floating around everywhere.

Why:

- It helps avoid invalid amounts
- It makes money rules clearer
- It prevents misuse across the system

Value objects are excellent for business correctness.

---

## 10. Enums in the Domain

Enums make domain states explicit and readable.

Examples:

- RideStatus
- DriverStatus
- CancellationReason
- TicketPriority
- TicketStatus

These help communicate the meaning of the business clearly.

Example:

- RideStatus.Requested
- RideStatus.Accepted
- RideStatus.DriverArrived
- RideStatus.InProgress
- RideStatus.Completed
- RideStatus.CancelledByRider
- RideStatus.CancelledByDriver
- RideStatus.CancelledBySystem
- RideStatus.NoShow

Example:

- DriverStatus.Online
- DriverStatus.Offline
- DriverStatus.Busy
- DriverStatus.OnTrip
- DriverStatus.Suspended

This is better than using plain numbers or strings everywhere.

---

## 11. Domain Services

Domain services are used when a business rule does not naturally belong to one entity.

Examples in our project:

- FareCalculator
- RideMatchingService

### FareCalculator

Calculates price based on:

- category
- distance
- price per km
- price per minute
- base fare

This is not simply a property of Ride because it depends on rules and pricing logic.

### RideMatchingService

This service decides whether a driver is eligible to accept a ride.

Checks may include:

- driver is online
- driver is not suspended
- ride is still pending
- driver is in the correct area

Rating rules live with the `Ride` aggregate because eligibility depends on the ride's completion and participants. The profile records the rating summary; the application and persistence phases must make that update atomic and protect it from retries.

---

## 12. Why We Used Record and Why We Did Not Use It Everywhere

One very important concept in C# is the difference between a class and a record.

### Class

A class is the usual object type when we want:

- mutable state
- business behavior
- encapsulation
- domain logic

This is best for entities like:

- Rider
- Driver
- Ride
- SupportTicket

These are real business objects and should have methods, validation, and lifecycle behavior.

### Record

A record is best for:

- immutable data transfer objects
- request/response models
- DTOs
- value-like objects in API contracts

Example conceptually:

```csharp
public record CreateRideRequest(
    Guid RiderId,
    Guid CategoryId,
    double PickupLat,
    double PickupLng,
    double DropoffLat,
    double DropoffLng
);
```

Why record is useful:

- clean equality comparison
- easier DTO modeling
- amazing for API payloads
- easy to read and compare

When not to use record:

- Do not use record for your main domain entities if they must have serious business methods
- Avoid using record for aggregates that need controlled mutation

So the rule is:

- Use classes for domain aggregates and entities
- Use records for DTOs, request models, and data contracts

This is a very important architectural decision.

---

## 13. Example of Good Practice in Our Project

This is a good domain example:

```csharp
public class Ride
{
    public Guid Id { get; private set; }
    public Guid RiderId { get; private set; }
    public Guid RequestedCategoryId { get; private set; }
    public Money Fare { get; private set; }
    public RideStatus Status { get; private set; }

    public void AcceptDriver(Guid driverId, Guid vehicleId)
    {
        if (Status != RideStatus.Requested)
            throw new InvalidOperationException("This ride is no longer pending.");

        // assign driver
    }
}
```

This is good because:

- business rules are inside the entity
- the domain object protects itself
- rules are not scattered all across code

This is exactly the kind of logic we want in the domain layer.

---

## 14. Example of Bad Practice to Avoid

This is a bad design:

```csharp
public class RideController
{
    public void CompleteRide()
    {
        // checks database
        // updates database directly
        // writes business logic in the controller
    }
}
```

Why this is bad:

- Controller should not contain business logic
- Database access should not live in the controller
- Business rules should be in the domain layer

---

## 15. What We Should Do Next

The first application vertical slice is not complete. The workspace currently contains only a request-ride command, handler, and validator, without Application tests, caller-identity wiring, a routing implementation, or API registration. Complete and test those boundaries before starting Infrastructure persistence. Revisit Domain rules only when a concrete requirement or test exposes a gap.

### Phase 3 priorities

- Map the current aggregates and JOD `Money` value object with PostgreSQL precision `NUMERIC(18,3)`.
- Implement repository contracts, including category-by-ID and requested/active/history ride lookups.
- Make ride acceptance atomic so concurrent drivers cannot both win.
- Persist rating/profile updates consistently and add database-level constraints.
- Use an outbox or another durable event approach before depending on domain events for external side effects.

---

## 16. Phase-by-Phase Roadmap

### Phase 0: Project Setup

Tasks:

- create solution structure
- add projects
- configure .NET version
- configure packages
- set coding standards

Goal:

- ready foundation

### Phase 1: Domain Layer (Completed)

Tasks:

- entities
- value objects
- enums
- application-owned persistence interfaces where a use case needs them
- business rules and invariants
- domain services

Goal:

- build a correct business model

### Phase 2: Application Layer

Tasks:

- commands and queries
- explicit use-case handlers
- ownership checks and typed result/error contracts
- dependency-injected application ports for identity, time, persistence boundary, events, payments, and cache

Goal:

- define how the system uses the domain

### Phase 3: Infrastructure Layer

Tasks:

- EF Core DbContext
- PostgreSQL mappings
- repository implementations and database constraints
- Redis driver-location/cache integration
- Bicep modules for Azure resources

Goal:

- connect the system to external systems

### Phase 4: API Layer

Tasks:

- controllers
- routes
- JWT auth
- authorization policies
- SignalR hubs

Goal:

- expose business capabilities to the frontend

### Phase 5: Frontend Layer

Tasks:

- rider portal
- driver portal
- admin portal
- maps
- ride tracking UI
- wallet UI

Goal:

- user-facing flows

### Phase 6: Real-Time Updates

Tasks:

- authorized SignalR ride updates
- reconnect and delivery behavior
- background processing only if a concrete use case requires it

Goal:

- show ride status updates live without introducing an unnecessary broker

### Phase 7: Testing and Hardening

Tasks:

- unit tests for domain rules
- integration tests
- API tests
- performance checks
- security testing

Goal:

- production-ready reliability

---

## 17. System Design We Are Following

The target design is a layered modular monolith built around a ride-hailing domain. The current workspace contains the Domain project and tests plus a partial Application request-ride flow; the other layers below are planned.

### Main components:

- .NET 10 (`net10.0`) API
- standalone Angular frontend
- PostgreSQL Flexible Server for persistent data
- Redis for cache/driver-location data when implemented
- Backend route/distance calculation (planned; no implementation exists yet)
- SignalR for real-time ride updates in a later phase
- seeded demo JWT Bearer authentication in a later API phase
- Azure Static Web Apps for the web app and Azure App Service for the API

### Main flow:

1. Rider opens app and requests a ride.
2. The API receives the request.
3. The application layer validates the command.
4. The domain handles the ride creation and pricing logic.
5. A trusted backend route/distance implementation and category pricing produce a demo fare quote (planned).
6. Eligible drivers view requested ride offers and one accepts the ride.
7. Ride and driver lifecycle changes are saved in PostgreSQL.
8. Rider and driver receive authorized status updates through SignalR in a later phase.
9. A payment strategy processes the selected demo/sandbox method in Phase 7.

This is the planned architecture; the Domain foundation is present and the Application phase is incomplete.

---

## 18. Good Architecture Rules to Follow

- Keep domain free from infrastructure
- Keep controllers thin
- Keep the database behind repositories
- Keep external services behind abstractions
- Use meaningful domain names, not technical names in the domain
- Validate business rules in the domain, not in the UI
- Move code to the correct layer when it becomes too technical

---

## 19. What We Must Avoid

- Putting database code in the controller
- Putting business logic in Angular or API controller methods
- Using random strings instead of enums
- Hard-coding fare logic in the API endpoint
- Using ad hoc validation in many places instead of domain rules
- Allowing domain objects to be mutated without rules

---

## 20. Final Summary

The target architecture is a reasonable modular-monolith direction for this portfolio scope, but no architecture can be called “perfect” or production-ready without implementation-specific requirements and tests.

The Domain foundation is in place; complete the partial Application request flow and its tests before moving to Infrastructure.

The most important rule is this:

- Domain first
- Application second
- Infrastructure third
- API fourth
- Frontend last

This keeps the codebase understandable, scalable, and aligned with real business logic.

Layer boundaries help, but they do not make future layers automatic: each use case still needs explicit identity, persistence, concurrency, error, and test decisions.

---

## 21. Simple Developer Checklist

Use this list while working on the project:

### Domain Layer Checklist

- [ ] Is the rule about the actual business?
- [ ] Does it belong to the domain and not the API?
- [ ] Are entities validating themselves?
- [ ] Are repository contracts clear?
- [ ] Are value objects used for meaningful concepts?
- [ ] Is the logic not tied to database or HTTP?

### Application Layer Checklist

- [ ] Is this a use case or command?
- [ ] Is this orchestration logic?
- [ ] Does it coordinate domain services properly?

### Infrastructure Layer Checklist

- [ ] Is this communicating with external systems?
- [ ] Is the database implementation hidden behind interfaces?
- [ ] Is the code independent from the UI?

### API Layer Checklist

- [ ] Is the controller thin?
- [ ] Does it validate only HTTP concerns?
- [ ] Is it not containing domain logic?

---

## 22. Identity and Roles: Rider, Driver, and Admin

Tawseelah uses one authentication identity (the Master ID) for a human. That identity can have more than one business profile. For example, the same person can use Tawseelah as both a rider and a driver.

### Important distinction

- Authentication answers: “Who signed in?” The identity provider issues the stable Master ID.
- Authorization answers: “What may this signed-in person do?” The application/API checks roles and permissions.
- A domain profile answers: “What business capabilities and data does this person have?” `Rider` and `Driver` represent different profiles and rules.

The Rider and Driver profiles can use the same Master ID. Do not make one exclusive `UserRole` enum that forces a human to be only a Rider or only a Driver. Do not create separate login identities merely because the person has multiple profiles.

Admin is different: Admin access and permissions such as `CanManageTickets` or `CanIssueDiscounts` are security/authorization concerns. JWT claims, role assignment, and authorization policies belong outside the domain layer. The domain may still record which identity performed an action (for example, who resolved a support ticket), but it should not parse JWTs or decide whether an API request is authenticated.

When a use case is implemented later:

1. The API authenticates the request and obtains the Master ID from the trusted token.
2. The application layer uses that ID to load the correct Rider/Driver profile and check authorization.
3. The domain checks whether the requested business transition is valid.
4. IDs in a request body are not trusted to establish who the caller is.

This protects the rule that a user cannot claim to be another rider or driver simply by changing JSON.

---

## 23. Current Domain Progress

The Domain phase is complete for the approved portfolio scope. It includes:

- Core Rider, Driver, Ride, Vehicle, VehicleCategory, Subscription, and SupportTicket entities
- Location and Money value objects
- One `RideStatus` lifecycle enum; the redundant `RideState` enum was removed
- Ride lifecycle transitions and cancellation reasons
- Monotonic ride timestamps for creation, acceptance, arrival, start, completion, and cancellation
- A JOD-only `Money` value object rounded to fils (three decimal places); PostgreSQL is planned to use `NUMERIC(18,3)`
- Fare calculation inputs for distance, duration, discounts, and surge
- A Rider wallet balance with an append-only-in-the-model transaction history
- Ride-bound ratings that only trip participants can submit, once per participant
- Domain events for ride request, acceptance, arrival, start, completion, cancellation, and rating
- Driver/vehicle/category matching eligibility checks
- A configurable 2.000 JOD fee rule after five minutes from driver acceptance or five minutes of driver wait after arrival; this is a project rule, not verified Uber policy
- Domain unit tests for lifecycle, cancellation, matching, money, location, ratings, profiles, and support tickets

These are domain foundations, not a claim that the full product is production-ready. Persistence, payment-provider confirmation, database-level concurrency, outbox delivery, API authentication, and cross-layer tests are still later work.

### Domain progression checklist

- [x] Model main business concepts and basic invariants
- [x] Keep Rider and Driver profiles compatible with one shared Master ID
- [x] Consolidate ride lifecycle into one RideStatus enum
- [x] Add wallet transaction records for domain-level credits and debits
- [x] Restrict trip ratings to completed rides and prevent duplicate ratings per participant
- [x] Add configurable cancellation-fee policy and validate fare inputs
- [x] Record domain events without depending on Kafka or another framework
- [x] Add focused domain unit tests for principal invariants and transitions
- [ ] Define whether wallet balance is a cached total or derived from ledger entries; design persistence/concurrency accordingly
- [ ] Define payment/refund states and provider-confirmation boundaries with the business
- [ ] Decide whether ratings need moderation, comments, or an appeal process
- [ ] Review aggregate boundaries and concurrency rules before implementing repositories
- [x] Move to Phase 2 after documenting the current demo assumptions and domain limits

### Important financial boundary

`Rider.AddFunds` and `Rider.DeductFunds` represent domain balance changes and record the corresponding ledger entry. They do not charge a card, prove that a bank transfer succeeded, or guarantee database durability. The application/infrastructure layers must only call them after the appropriate payment outcome is confirmed, and must persist the balance and transaction consistently. A production wallet also needs idempotency, reconciliation, refund handling, currency rules, and concurrency protection.

### Application progression

The Application phase is incomplete. Present files include `RequestRideCommand`, its MediatR handler and FluentValidation validator, ride/category repository interfaces, a unit-of-work interface, a routing interface, and basic result/validation types. There is no Application test project, routing implementation, DI registration, or API endpoint. The command accepts `RiderId` from its request and has no current-user/profile authorization check, so do not expose it until the trusted-identity boundary is implemented and tested. Persistence, atomic active-ride enforcement, API/JWT wiring, and the remaining use cases are future work.

---

## 24. Amazon-Style Software Engineering Interview Preparation

This section helps you explain Tawseelah as an engineering project in interviews. It is a study guide, not a claim that every production feature has already been implemented.

### 24.1 A concise project introduction

> “Tawseelah is an Uber-inspired portfolio project targeting .NET 10 and standalone Angular. Its Domain project models rider/driver profiles, JOD money, vehicle categories, ride lifecycle, and policy rules, with 39 focused Domain tests currently passing. The Application project has a request-ride command and validator, but it is not yet covered by Application tests or wired to a routing implementation or API. PostgreSQL, Redis, JWT demo authentication, SignalR, and Azure hosting remain planned; this is not a production-scale ride-hailing service.”

Be precise about what exists now versus what is planned. Interviewers value honest scope more than claiming unfinished features.

### 24.2 A useful project walkthrough

Use this sequence when asked to describe the design:

1. **Problem:** Riders need a reliable way to request transportation; drivers need to become available, receive work, and complete trips.
2. **Core business model:** Rider, Driver, Ride, Vehicle, pricing category, wallet, rating, and support.
3. **Invariant:** A ride cannot start until the assigned driver arrives; only ride participants can rate a completed ride, and each participant may rate only once.
4. **Architecture:** Domain owns business rules; Application coordinates use cases; Infrastructure implements persistence/integrations; API authenticates and exposes operations; Angular presents portals.
5. **Scale boundary:** PostgreSQL is the planned durable source of truth; Redis can support location/cache lookups; SignalR can deliver live status updates. A broker is intentionally not in the initial scope.
6. **Trade-offs and next steps:** Explain what is not built, how you would test it, and what risks you would solve next.

### 24.3 Amazon Leadership Principles: connect them to real evidence

Amazon interviews commonly use behavioral questions. Prepare truthful examples using the STAR structure:

- **Situation:** What was happening?
- **Task:** What were you responsible for?
- **Action:** What did you personally do, and why?
- **Result:** What changed? Use measurable evidence when you have it.

Potential project connections (only use them when they are true):

- **Ownership:** You identified a domain rule that could otherwise be scattered across controllers and made the Ride entity enforce it.
- **Dive Deep:** You traced a ride lifecycle edge case through its status, timestamps, and cancellation reason instead of accepting a superficial fix.
- **Insist on the Highest Standards:** You validate inputs and prevent invalid transitions or duplicate trip ratings.
- **Are Right, A Lot:** You compare alternatives, state assumptions, and change your design when evidence shows a better model.
- **Learn and Be Curious:** You can explain what you learned about aggregates, value objects, event-driven design, or testing and how it changed your implementation.
- **Bias for Action:** You deliver a tested vertical slice rather than designing an unbounded microservice architecture prematurely.
- **Customer Obsession:** You reason about rider and driver experience, safety, clarity, and recovery from failed trips.
- **Invent and Simplify:** You keep infrastructure out of the domain and avoid introducing Redis or payment-provider dependencies into business entities.
- **Deliver Results:** You demonstrate working code and tests; distinguish completed results from future roadmap items.

Prepare at least 6–8 examples from your real work, school, volunteering, or personal projects. Do not invent users, traffic, revenue, performance numbers, or outcomes.

### 24.4 System design interview method

For a “design Uber/Careem” question, do not start by listing technologies. Work through these steps:

1. **Clarify requirements:** Rider and driver flows, cancellation, payment, location freshness, safety, geography, and expected scale.
2. **State assumptions:** Give approximate numbers only if asked or clearly label them as assumptions.
3. **Define APIs and data:** Request ride, accept ride, update driver location, cancel, complete, rate; identify the durable records.
4. **Draw the high-level flow:** Client → API → application use case → domain/persistence; separate live SignalR notifications from the synchronous ride workflow.
5. **Choose data stores by access pattern:** Relational storage for durable transactional ride records; a fast cache for frequently updated driver locations; add a broker only when measured asynchronous workload justifies its operational cost.
6. **Discuss correctness:** Two drivers must not win the same ride; wallet/payment actions must be idempotent; a retry must not create duplicate charges or ratings.
7. **Discuss failure modes:** No nearby driver, stale GPS, timeout, payment decline, worker restart, duplicate event, lost notification, and database outage.
8. **Discuss scale and observability:** Partitioning/geography, back-pressure, queue lag, latency, error rates, logs, metrics, and tracing.
9. **Compare trade-offs:** Explain why a simpler single service may be better initially and what evidence would justify splitting it.
10. **Summarize:** Restate guarantees, known limitations, and the next design decision.

### 24.5 Likely questions about Tawseelah

**Why use one RideStatus instead of both RideStatus and RideState?**  
The two enums represented overlapping lifecycle state and could drift out of sync. One explicit lifecycle enum is simpler to validate, persist, query, and explain. If a separate concept is later needed (for example, payment state), it should be modeled independently rather than added as a second ride lifecycle.

**Why is the Ride an important domain object?**  
It owns trip-specific identity, assignment, lifecycle transitions, cancellation information, timestamps, participant ratings, and events. Those rules should not be duplicated in controllers.

**Why is Kafka not in the initial architecture?**  
The current portfolio matching flow is bounded and synchronous, so a broker would add operations and failure modes without demonstrated need. The domain records framework-independent events; durable external delivery requires persistence and an outbox or equivalent before it is relied on.

**How do you prevent two drivers accepting the same ride?**  
The in-memory domain guard prevents invalid sequential transitions within one object. It does not solve simultaneous requests from different processes. The application/infrastructure layer needs an atomic database update, optimistic concurrency token, or another transactional claim mechanism, with a clear conflict response.

**How do Rider and Driver share one identity?**  
They are separate profiles linked by the same stable Master ID. A person may have both profiles. Authentication and access policies remain in outer layers; the domain enforces each profile's business rules.

**Why keep a wallet ledger if there is already a balance?**  
The balance is convenient for reads; the transaction history explains how it changed and supports audit/reconciliation. Production code must update the total and ledger consistently and handle retries and concurrent writes.

**What is the hardest trade-off?**  
Choose a real one and explain both sides. Examples include synchronous versus asynchronous matching, consistency versus location freshness, monolith versus services, and a cached wallet balance versus deriving it from transactions.

### 24.6 Complexity and data structures

For coding interviews:

- Explain the data structure before optimizing.
- State time and space complexity using Big O.
- Mention edge cases and constraints.
- Test empty, minimal, typical, and boundary inputs.
- For driver search, distinguish a full scan (roughly O(n)) from a spatial index/geo query; do not claim Redis makes matching correct by itself.

### 24.7 Interview practice plan

- [ ] Practice a 60-second project introduction
- [ ] Practice a 5-minute architecture walkthrough
- [ ] Draw the ride request/accept/complete flow from memory
- [ ] Prepare STAR examples based on real outcomes
- [ ] Practice one system design prompt and explicitly discuss failure handling
- [ ] Practice data structures/algorithms and explain complexity aloud
- [ ] Be ready to identify what is implemented, tested, planned, and unknown

---

## 25. Final Recommendation

Complete and test the Application request-ride flow before proceeding:

- Derive caller identity from a trusted source instead of accepting `RiderId` as authority.
- Verify the rider/category and validate routing estimates and fare inputs.
- Test successful requests, invalid inputs, unavailable categories, existing active rides, and persistence failures.
- Decide how active-ride uniqueness is enforced under concurrent requests.

After that gate passes, move to Infrastructure persistence and concurrency, then API authentication/endpoints.

That is the correct order for a project like Tawseelah.
