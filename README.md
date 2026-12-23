# Modernization

A gradebook from 2009, replaced screen by screen without stopping the school. **[Open it](https://jafs2020.github.io/modernization/)** and pull the old system aside.

|                             | Old                         | New                                      |
| --------------------------- | --------------------------- | ---------------------------------------- |
| Screen                      | ASP.NET Web Forms, jQuery   | Next.js, React, TypeScript, Tailwind     |
| Server                      | .NET Framework 4.8, ADO.NET | .NET 10, Entity Framework Core           |
| To change one score         | 22 KB and a white page      | 160 bytes                                |
| Report over 600,000 marks   | 47,827 pages read           | 1,695 pages read                         |
| Two teachers, the same grade | The last one erases the first | The second one is told and decides     |

Every number comes from a test, not from memory.

## How it changes without stopping

```mermaid
flowchart LR
  teacher([Teacher]) --> door[Gateway<br/>YARP]
  door -->|screens already moved| new[Next.js + .NET 10]
  door -->|the rest| old[Web Forms]
  new --> db[(SQL Server)]
  old --> db
```

Both systems share the same tables. Moving a screen, or going back, is one line in the gateway.

## Run it

You need .NET 10, Node 24 and a SQL Server for tests, such as the free developer edition.

```
export SCHOOL_SQL="Server=localhost;User Id=...;Password=...;TrustServerCertificate=true"
dotnet test tests/School.Tests
dotnet test tests/School.Legacy.Tests   # Windows, or Mono on other systems
cd web && npm ci && npm test && npm run build && npm run e2e
```

## Read more

[Documentation](docs/README.md): requirements, backlog, design, migration plan, tests and threats. [Exercises](exercises/README.md): five bugs to find and fix.

**Real:** both systems, the database and the tests. **Simulated:** the two windows of the public page, with sample students. The servers are not deployed.
