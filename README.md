## **SPENDLY**

An expense management and approval API

## Architecture

Spendly follows Clean Architecture. The solution is split into four projects,
each with one responsibility:

- **Domain** – The core business rules and entities. For example, an expense
  can only be approved when it is submitted, and never by its owner.
- **Application** – The use cases: the step-by-step workflows of the system,
  such as submitting or approving an expense. It also defines the interfaces
  (contracts) for anything it needs from the outside world.
- **Infrastructure** – The technical work that communicates with external
  systems: saving data to SQL Server with EF Core, generating JWT tokens, and
  reading the system clock. It implements the interfaces defined in Application.
- **Api** – The entry point. It receives HTTP requests, passes them to
  Application, and returns HTTP responses. At startup it also connects the
  Infrastructure implementations to the Application interfaces.

### Dependency direction

Dependencies point inward only:

```
Api            → Application, Infrastructure
Infrastructure → Application
Application    → Domain
Domain         → (nothing)
```

### Why Domain has no dependencies

The business rules are the most valuable and longest-lived part of the system.
If Domain depended on a database library or a web framework, changes to that
library could force changes to the business rules. Keeping Domain
dependency-free also makes the rules fast to unit test, because no database or
web server is needed.

