# Test Project — De Zachte Heelmeesters

This directory contains all tests for **Project De Zachte Heelmeesters**.
The tests are written using **xUnit** and make use of the **ASP.NET Core test host** for integration and UI tests.

The goal of this test suite is to test the application in a **reliable, repeatable, and maintainable** way across multiple levels.

---

## Overview of test types

### Unit tests
- Fast, isolated tests
- No database, network, or filesystem
- External dependencies are mocked
- Focused on domain logic and services

### Integration tests
- Start the real application layer in-process
- Test controllers, middleware, validation, and EF Core
- Perform HTTP requests against a test host
- Use an in-memory SQLite database

### UI tests
- Use Selenium WebDriver
- Test full user flows through the browser
- Verify that frontend and backend work together correctly
- Used sparingly due to higher runtime cost

---

## Project structure

```text
Tests/
├── Unit/
│   └── Tests/        # Unit tests
│   
│
│
├── UI/
│   ├── Pages/        # Page Object Models
│   ├── Tests/        # Selenium tests
│   └── Base/         # WebDriver & setup
│
│
└── README.md
```

---

## Test naming conventions

Test must follow a specific naming rule to avoid confusion and create clear correlations between testcases and test code. \
The following code shows how a test should be named: \

```C#
[Fact]
public void TestCaseID_TestCaseTitle(){

}
```

---

## Installing test dependencies

Ensure the test project contains the following packages:

* `xunit`
* `xunit.runner.visualstudio`
* `Microsoft.AspNetCore.Mvc.Testing`
* `Microsoft.EntityFrameworkCore.Sqlite`
* `Selenium.WebDriver`
* `Selenium.Support`

Then restore the packages using the following command:

```bash
  $ - dotnet restore
```

---

## Running tests

### Using the CLI

#### Run all tests
First, run the application the same way you normally would. \
Once the application is running, change directories to the test directory and execute the following commands to run the tests:

```bash
  $ - dotnet test
```

#### Run specific tests only

In case you want to run specific tess only, use the following commands:

```bash
  $ - dotnet test --filter FullyQualifiedName~<TestFileName>
```
Or to run a specific type of tests
```bash
  $ - dotnet test --filter FullyQualifiedName~<TestNameSpace>
```

### Using Visual Studio (recommended)
First, run the application the same way you normally would. \
Once the apllication is running, open the `Test Explorer` in a diffrent Visual Studio instance form the one running the application. \
Next, choose one of the following:
* Run all tests
* Select individual tests

---

## Guidelines

### General
* Do not change production code solely for tests
* Replace services via dependency injection
* Tests must be independent and repeatable
* Use `Guid` for unique values
* Avoid hard-coded IDs
* Expect DOM re-renders after submit
* Use explicit waits for visible UI elements
* Re-locate elements after state changes
* Wait for **results**, not time

### Unit tests

### UI tests

#### Best practices

* Use the **Page Object Model (POM)**
* No direct `WebDriver` calls in tests
* Use explicit waits (`WebDriverWait`)
* Do **not** use `Thread.Sleep`
* Use `data-testid` attributes in the frontend
* Assert on visible UI state, not timing

#### Page Object Model rules

* One page = one class
* No assertions in Page Objects
* Page Objects contain no test logic
* All locators are `private`
* Methods are semantic

### Policy and privacy

* Do not log sensitive data (passwords, tokens)
* Use test accounts only
* Keep test data temporary
* Clean up old test data periodically if needed

---

## CI/CD integration

### Recommended strategy

* Unit tests always run (PR & main)
* Integration tests run on PRs
* UI tests run optionally or nightly

### Goal

* Fast feedback for developers
* No flaky tests in CI
* Reliable deployments

---

## Common problems & solutions

### StaleElementReferenceException

**Cause**: frontend re-renders the DOM \
**Solution:** use explicit waits and re-location

### WebDriverTimeoutException

**Cause**: locator cannot find element \
**Solution:** Check HTML structure and `data-testid`

### In-memory SQLite loses schema

**Cause:** connection is closed \
**Solution:** keep the connection open in the test factory

---

## Documentation and useful links

* xUnit:
  https://xunit.net/

* ASP.NET Core integration tests:
  https://learn.microsoft.com/aspnet/core/test/integration-tests

* .NET testing:
  https://learn.microsoft.com/dotnet/core/testing/

* EF Core testing:
  https://learn.microsoft.com/ef/core/testing/

* SQLite in-memory:
  https://learn.microsoft.com/dotnet/standard/data/sqlite/in-memory-databases