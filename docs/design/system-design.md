# System design

## Containers

```mermaid
flowchart TB
  teacher([Teacher]) --> gateway[Gateway<br/>YARP]
  gateway --> web[Web<br/>Next.js, static files]
  gateway --> api[API<br/>.NET 10]
  gateway --> legacy[Old pages<br/>Web Forms, .NET Framework 4.8]
  api -->|EF Core| sql[(SQL Server)]
  legacy -->|ADO.NET| sql
  api -.->|OpenAPI| types[TypeScript types]
  types -.-> web
```

## Data

```mermaid
erDiagram
  COURSE ||--o{ ENROLLMENT : has
  STUDENT ||--o{ ENROLLMENT : takes
  ENROLLMENT ||--o{ MARK : gets
  COURSE {
    int Id
    varchar Code
    char Term
  }
  ENROLLMENT {
    int Id
    int CourseId
    int StudentId
    decimal Score
    rowversion Version
  }
  MARK {
    int EnrollmentId
    tinyint Assessment
    decimal Score
  }
```

`MARK` has a clustered key by student and assessment, so the marks that are read together are stored together. `ENROLLMENT` has an index by course that includes the score.

## Two teachers save the same grade

```mermaid
sequenceDiagram
  participant Ana
  participant Luis
  participant API
  participant SQL as SQL Server
  Ana->>API: 18, version 1
  API->>SQL: UPDATE ... WHERE Id = 7 AND Version = 1
  SQL-->>API: 1 row, now version 2
  API-->>Ana: 200
  Luis->>API: 5, version 1
  API->>SQL: UPDATE ... WHERE Id = 7 AND Version = 1
  SQL-->>API: 0 rows
  API-->>Luis: 409 and the current grades
```

## The report

| Problem in the old one                    | Change                                       |
| ----------------------------------------- | -------------------------------------------- |
| `Marks` was a heap                        | Clustered primary key                        |
| A cursor, one query for each course       | One query for all of them                    |
| Table variable, without statistics        | Temporary table with a key                   |
| `nvarchar` parameter for a `char` column  | The same type                                |
| `RTRIM` around the column                 | The bare column, which the index can use     |

Measured in [the test](../../tests/School.Tests/SchoolDatabase.cs), before and after the migration: 47,827 logical reads against 1,695. The time changes with each computer. The reads do not.

## The contract

The C# records produce the OpenAPI file, and that file produces the TypeScript types. A test fails if the first step is out of date and the build of the web fails if the second one is.
