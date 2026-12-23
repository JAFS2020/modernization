# Decisions

## 1. Replace it by screens, not at once

**Decision.** A gateway sends each address to the old or the new system.
**Cost.** Two systems to look after for some months.

## 2. Share the database during the change

**Decision.** Both systems use the same tables, and the migrations only add.
**Cost.** The new model cannot be perfect until the old one is gone.

## 3. SQL for the report, Entity Framework for the rest

**Decision.** The report is a stored procedure that a database administrator can read and tune. The screens use EF Core.
**Cost.** Two ways to reach the data. The rule is simple: one row at a time, EF. Thousands of rows into one answer, SQL.

## 4. Static files for the new screen

**Decision.** Next.js exports plain files. There is no web server to maintain or attack.
**Cost.** No server components with live data. The screen asks the API.

## 5. Measure pages read, not only time

**Decision.** The test compares logical reads. They are the same on any computer.
**Cost.** They are harder to explain, so the page shows both.

## 6. Open the old pages without IIS

**Decision.** A small program hosts the Web Forms pages, so the tests start with one command on Windows and on Mono.
**Cost.** It is for tests only. Production uses IIS.
