# WexaGraph API

## 1. Project Overview

WexaGraph API is a graph-based issue management backend developed using ASP.NET Core Web API and .NET 10 LTS.

The application is designed around a graph database model where users, skills, issues, assignments, and issue status history are represented as connected nodes and relationships.

The backend provides REST APIs that allow the frontend application to:

- Manage users
- Manage user skills
- Create and retrieve issues
- Search and filter issues
- Assign issues to users
- Find suitable users for an issue based on required skills
- Update issue status
- Track issue status history
- Retrieve manager dashboard information
- Retrieve issue details
- Handle database and application errors

The backend communicates with CognoDB using the Neo4j .NET Driver and openCypher queries.

---

## 2. Main Objective

The primary objective of the application is to demonstrate how a graph database can be used to solve an issue-management and employee-skill-matching problem.

Instead of storing users, skills, issues, and assignments as independent relational records, the application represents their relationships directly in the graph.

Example:

```text
User
 |
 | HAS_SKILL
 v
Skill
 ^
 |
 | REQUIRES_SKILL
 |
Issue
 |
 | ASSIGNED_TO
 v
User
```

---

## 3. Technology Stack

### Backend

- .NET 10 LTS
- ASP.NET Core Web API
- C#
- Neo4j.Driver
- Swagger / OpenAPI

### Database

- CognoDB
- openCypher
- Bolt protocol

### Development Tools

- Visual Studio / Visual Studio Code
- Swagger UI
- Git
- Postman
- CognoDB Console

---

## 4. Application Architecture

The application follows a controller-service architecture.

```text
Angular Frontend
       |
       v
ASP.NET Core Web API
       |
       +---- Controllers
       |
       +---- Error Handling
       |
       v
CognoDbService
       |
       | Neo4j Driver
       v
CognoDB
```

Controllers handle HTTP requests and responses. The service layer contains business logic and database operations.

---

## 5. Project Structure

```text
WexaGraphApi/
│
├── Controllers/
│   ├── IssuesController.cs
│   └── UsersController.cs
│
├── Models/
│   ├── AddUserSkillRequest.cs
│   ├── AssignRequestModel.cs
│   ├── Candidate.cs
│   ├── CreateIssueRequest.cs
│   ├── CreateUserRequest.cs
│   ├── Issue.cs
│   ├── IssueAssignment.cs
│   ├── IssuePriority.cs
│   ├── IssueStatus.cs
│   ├── TeamMember.cs
│   ├── UpdateIssueStatusRequest.cs
│   ├── UpdateUserRequest.cs
│   ├── UpdateUserSkillRequest.cs
│   ├── User.cs
│   └── UserSkill.cs
│
├── Services/
│   └── CognoDbService.cs
│
├── Exceptions/
│   └── DatabaseUnavailableException.cs
│
├── Program.cs
├── appsettings.json
└── WexaGraphApi.csproj
```

---

## 6. Graph Database Model

The main graph entities are:

- User
- Skill
- Issue
- StatusChange

### User

```cypher
(:User)
```

A user contains:

- id
- name
- email
- status

### Skill

```cypher
(:Skill)
```

Examples:

- .NET
- Angular
- SQL
- Neo4j
- Azure

### Issue

```cypher
(:Issue)
```

An issue contains:

- id
- title
- description
- priority
- status

### StatusChange

Stores the history of issue status changes.

---

## 7. Graph Relationships

### User to Skill

```cypher
(:User)-[:HAS_SKILL]->(:Skill)
```

The relationship stores `experienceYears`.

### Issue to Skill

```cypher
(:Issue)-[:REQUIRES_SKILL]->(:Skill)
```

### Issue to User

```cypher
(:Issue)-[:ASSIGNED_TO]->(:User)
```

### Issue to Status History

```cypher
(:Issue)-[:HAS_STATUS_HISTORY]->(:StatusChange)
```

---

## 8. Issue Status Workflow

Supported statuses:

```text
Open
Assigned
InProgress
Resolved
Closed
```

Valid workflow:

```text
Open
  |
  v
Assigned
  |
  v
InProgress
  |
  v
Resolved
  |
  v
Closed
```

The service validates status transitions before updating the database.

---

## 9. Users API

### Get Users

```http
GET /api/Users
```

### Get User

```http
GET /api/Users/{userId}
```

### Create User

```http
POST /api/Users
```

Example:

```json
{
  "id": "U005",
  "name": "Alex Kumar",
  "email": "alex@example.com",
  "status": "Available"
}
```

### Update User

```http
PUT /api/Users/{userId}
```

---

## 10. User Skills

Users can be connected to skills through:

```cypher
(:User)-[:HAS_SKILL]->(:Skill)
```

The relationship stores the user's experience in years.

This information is used by candidate-matching operations.

---

## 11. Issues API

### Search and Filter Issues

```http
GET /api/Issues/search
```

Supported query parameters:

- status
- priority
- assigned
- search

Example:

```http
GET /api/Issues/search?status=Open&priority=High
```

### Get Issue

```http
GET /api/Issues/{issueId}
```

### Create Issue

```http
POST /api/Issues
```

Example:

```json
{
  "id": "I006",
  "title": "Login API Failure",
  "description": "Users are unable to login to the application",
  "priority": "High",
  "skillId": "S001"
}
```

The issue is connected to its required skill using `REQUIRES_SKILL`.

---

## 12. Assign Issue

```http
POST /api/Issues/{issueId}/assign
```

Example:

```json
{
  "userId": "U002"
}
```

The assignment operation verifies:

1. The issue exists.
2. The user exists.
3. The issue has a required skill.
4. The selected user has that skill.

Then:

```cypher
(:Issue)-[:ASSIGNED_TO]->(:User)
```

is created.

---

## 13. Suitable Users

```http
GET /api/Issues/{issueId}/suitable-users
```

This identifies users who have the skill required by the issue.

The result can include:

- User ID
- User name
- Matching skill
- Experience years

---

## 14. Update Issue Status

```http
PUT /api/Issues/{issueId}/status
```

Example:

```json
{
  "status": "InProgress",
  "changedByUserId": "U003"
}
```

The service:

1. Gets the current status.
2. Validates the transition.
3. Verifies the user.
4. Updates the issue.
5. Creates status history.
6. Returns the result.

---

## 15. Status History

```http
GET /api/Issues/{issueId}/status-history
```

Example:

```http
GET /api/Issues/I001/status-history
```

Status history contains:

- Previous status
- New status
- Changed by user
- Changed by user name
- Changed timestamp

---

## 16. Manager Dashboard

```http
GET /api/Issues/dashboard
```

The dashboard API returns:

- Total issues
- Issues grouped by status
- User workload
- Unassigned issues

Example:

```json
{
  "totalIssues": 3,
  "issuesByStatus": [
    {
      "status": "InProgress",
      "count": 1
    },
    {
      "status": "Open",
      "count": 2
    }
  ],
  "userWorkload": [
    {
      "userId": "U002",
      "userName": "David Kumar",
      "issueCount": 1
    }
  ],
  "unassignedIssues": [
    {
      "issueId": "I002",
      "title": "Database Connection Failure",
      "status": "Open",
      "priority": "Critical"
    }
  ]
}
```

---

## 17. Error Handling

Database exceptions are handled at the service level.

Example:

```csharp
catch (Neo4jException ex)
{
    throw new DatabaseUnavailableException(
        "Unable to communicate with the graph database.",
        ex);
}
```

The application handles:

- User not found
- Issue not found
- Missing skill
- Skill mismatch
- Invalid status transitions
- Database communication failures

---

## 18. Validation

Request models use data annotations.

Example:

```csharp
public class CreateIssueRequest
{
    [Required]
    public string Id { get; set; } = string.Empty;

    [Required]
    [MinLength(3)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MinLength(5)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public string Priority { get; set; } = string.Empty;

    [Required]
    public string SkillId { get; set; } = string.Empty;
}
```

---

## 19. Swagger

Swagger/OpenAPI is enabled for API documentation and testing.

After starting the application:

```text
https://localhost:<port>/swagger
```

Swagger can be used to:

- View APIs
- Inspect request models
- Test endpoints
- Inspect responses

---

## 20. CognoDB Connection

The application uses the Neo4j .NET Driver to communicate with CognoDB through Bolt.

Example:

```csharp
await using var session = _driver.AsyncSession();
```

Queries use parameters:

```cypher
MATCH (i:Issue {id: $issueId})
RETURN i
```

This keeps queries clean and avoids directly concatenating user input.

---

## 21. Setup

### Prerequisites

- .NET 10 SDK
- Git
- CognoDB access
- CognoDB credentials

Verify:

```bash
dotnet --version
```

### Clone

```bash
git clone <repository-url>
cd wexa-manager-api
```

### Restore

```bash
dotnet restore
```

### Build

```bash
dotnet build
```

### Configure Database

Configure the CognoDB connection using secure configuration.

Do not commit real credentials to GitHub.

### Run

```bash
dotnet run
```

Then open Swagger using the configured API URL.

---

## 22. Testing

The API can be tested using:

- Swagger
- Postman
- Angular frontend

Recommended workflow:

```text
Create users
   |
Create/add skills
   |
Connect users to skills
   |
Create issues
   |
Connect issues to skills
   |
Find suitable users
   |
Assign issue
   |
Update issue status
   |
View status history
   |
View dashboard
```

---

## 23. Design Decisions

### Why Graph Database?

The application is relationship-heavy. Important operations involve finding connections between:

- Issues
- Required skills
- Users
- User experience
- Assignments
- Status history

A graph database naturally represents these relationships.

### Why Controller-Service Architecture?

Controllers handle HTTP concerns while the service layer handles business and database logic.

This improves maintainability, readability, and testability.

### Why Status Transition Validation?

It prevents invalid workflows such as:

```text
Open -> Closed
```

when the intended process is:

```text
Open -> Assigned -> InProgress -> Resolved -> Closed
```

---

## 24. Future Improvements

Potential improvements:

- Authentication
- Authorization
- Role-based access
- Unit tests
- Integration tests
- Pagination
- Advanced candidate ranking
- Candidate scoring
- Audit logging
- Docker
- CI/CD
- Production monitoring

---

## 25. Conclusion

WexaGraph API demonstrates a graph-based issue management system using .NET 10 LTS and CognoDB.

The system models users, skills, issues, assignments, and status history as connected graph entities and exposes REST APIs for the Angular manager dashboard.
