# Alert Management Api
A simple backend API built with C# and .NET for managing alerts, inspired by systems like public emergency notifications.

The focus of this implementation is on clear structure, readable code, and well-defined business rules

<br/>

## Getting Started

### Prerequisites

Before you begin, make sure you have the .NET 8 or 9 SDK installed.

### Start the project

1.  Clone the Repository

```
git clone git@github.com:HeidiDragomir/alert-management-api.git
```

2.  Run the project

```
cd alert-management-api
dotnet run
```

The API will start locally, typically at https://localhost:7090 or http://localhost:5187 (check the console for the exact port).

<br/>

## API Documentation
The API has been tested using Postman.
Create requests manually against the base URL using the endpoint reference from the documentation.

🔗 [Postman Documentation](https://documenter.getpostman.com/view/22983418/2sBXqJL1fK)

<br/>

## Solution Structure
The project follows a simplified Clean Architecture with four layers:
```text
AlertManagementAPI
├── Domain/
│   ├── Entities/
│   └── Enums/
├── Application/
│   ├── DTOs/
│   ├── Interfaces/
│   └── Services/
├── Infrastructure/
└── Controllers/
```

**Domain**<br/>
Contains the core logic. The `Alert` entity is "self-validating", meaning it protects its own state. Rules regarding status transitions are encapsulated here to prevent invalid states.

**Application**<br/>
Contains the `AlertService`, which handles business logic orchestration and `DTOs` to decouple the internal domain model from the external API contracts.

**Infrastructure**<br/>
Implements the `IAlertRepository` using an in-memory storage solution.

**Controllers**<br/>
Handles HTTP requests, maps data and returns appropriate RESTful status codes (201 Created, 400 Bad Request, 404 Not Found).

<br/>

## Design Decisions
**Domain-driven approach**
- The `Alert` entity controls its own state (Publish, Cancel)
- Prevents invalid state transitions

**Service layer**
- Handles rules that require querying data (checking existing published alerts per area)

**Repository pattern**
- `IAlertRepository` abstracts data access
- Makes the system easier to extend (swap to database)

**In-memory storage**
- Implemented using `InMemoryAlertRepository`
- Chosen to keep the solution simple and aligned with requirements


## Omissions
To keep the solution focused and within scope, the following were intentionally omitted:
- Database
- Authentication and authorization
- Logging
- Global exception handling middleware
- Validation libraries
- Unit tests

## Assumptions
- Area is represented as a simple string
- I assumed that areas should be treated case-insensitively ("Stockholm" and "stockholm" are the same area)
- Since an in-memory solution was requested, I used a `Singleton` lifetime for the repository so that data persists across different HTTP requests as long as the application is running.
- To keep this test simple, I assumed only one person would use the API at a time. In a real-world app, I would add protection to make sure the data doesn't get corrupted if multiple people try to update the same alert at the exact same second.


## 👩‍💻 Contact

Email: [@HeidiDragomir](heididragomir@gmail.com)

LinkedIn: [Marinela-Adelheid Dragomir](https://www.linkedin.com/in/heidi-dragomir/)

