# AGENTS.md

## Agent Rules

- Be concise
- Use bullet points when there is information to structure
- No repetition
- Ask questions if you are not sure how to proceed or if the instructions are not clear
- Ask before applying a change

## Global Rules (All Code)

- Do not add unnesessary comments. Add comments only when the change is not obvious / a workaround.
- Do not use single-letter variable names across the repository.
- Single-letter names are allowed only for loop iterators (`for`, `foreach`, LINQ lambda iterators).
- Prefer descriptive names like `request`, `response`, `actualResult`, `expectedResult`, `matchingItem`.
- Private method must always be declared after public methods.

## Integration Test Style Guide

This repository uses endpoint-focused integration tests.

### 1. Naming

- Tests that call HTTP endpoints must be named by endpoint action, not by handler.
- Pattern:
  - `<EndpointAction>_When<Condition>_Should<ExpectedResult>`
- Examples:
  - `GetById_WhenEntityExists_ShouldReturnOk`
  - `Create_WhenRequestIsInvalid_ShouldReturnUnprocessableEntity`
  - `List_WhenNoRecordsExist_ShouldReturnEmptyCollection`

### 2. Endpoint-first tests

- Test behavior through HTTP (`Client.GetAsync`, `PostAsJsonAsync`, etc.).
- Do not name endpoint tests as `*QueryHandlerTests` / `*HandlerTests`.
- Keep class names endpoint/controller oriented, e.g.:
  - `OrdersControllerTests`
  - `CustomerSummaryTests`

### 3. URL style

- Define URL explicitly inside each test.
- Do not hide URL composition in shared URL helper methods.
- Use a local `url` variable or inline string interpolation in `Act`.
- Keep route and query parameters visible in the test body.

### 4. Test structure

- Keep explicit `// Arrange`, `// Act`, `// Assert` sections.
- Keep setup data local to each test.
- Assert HTTP status first, then response payload.
- Prefer clear, direct assertions over compact but opaque logic.

### 5. IDs and deterministic data

- Prefer fixed, simple IDs (`const int ...`) in tests.
- Avoid random ID generation and sequence helpers like `NextOid()` / `Interlocked`.
- Prefer stable test timestamps over `DateTime.Now` when possible.
- Use obvious, readable values scoped per test.

### 6. Scoped or tenant-aware APIs

If the endpoint supports request scoping (for example by tenant, organization, workspace, or account):

- Always include the scope key in URL, query, header, or claim, matching endpoint contract.
- Always seed scope-bound records with the same scope value used by the request.
- Scope related lookup records the same way to avoid false positives.
- When fixed IDs are reused across test classes, run against a clean or reseeded test database to avoid collisions.

### 7. Keep tests readable first

- Favor clarity over abstraction in tests.
- Small helper methods are acceptable for repeated domain object creation/assertions.
- Avoid helpers that hide core request/response behavior (especially endpoint URL and query params).

### 8. Minimum behavior coverage per endpoint

- Cover at least one happy-path scenario.
- Cover one validation/invalid-input scenario.
- Cover one empty/not-found scenario where applicable.
- Cover one upstream/dependency failure scenario where applicable.
