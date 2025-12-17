````markdown
# Tests — Project Heelmeesters

Deze map bevat alle testprojecten voor **Project Heelmeesters**.  
De tests zijn geschreven met **xUnit** en maken gebruik van de **ASP.NET Core testhost** voor integratie- en UI-tests.

Het doel van deze testset is om de applicatie **betrouwbaar, herhaalbaar en onderhoudbaar** te testen op verschillende niveaus.

---

## Overzicht testtypes

### Unit tests
- Snelle, geïsoleerde tests
- Geen database, netwerk of filesystem
- Externe afhankelijkheden worden gemockt
- Gericht op domeinlogica en services

### Integratietests
- Starten de echte applicatielaag in-process
- Testen controllers, middleware, validatie en EF Core
- Voeren HTTP-verzoeken uit tegen een testhost
- Gebruiken een in-memory SQLite database

### UI-tests (End-to-End)
- Gebruiken Selenium WebDriver
- Testen volledige gebruikersstromen via de browser
- Verifiëren dat frontend en backend correct samenwerken
- Worden spaarzaam ingezet vanwege hogere runtijd

---

## Projectstructuur

```text
Tests/
├── Unit/
│   ├── Domain/
│   ├── Application/
│   └── Infrastructure/
│
├── Integration/
│   ├── Api/
│   ├── Database/
│   └── Web/
│
├── UI/
│   ├── Pages/        # Page Object Models
│   ├── Tests/        # Selenium tests
│   └── Fixtures/     # WebDriver & setup
│
├── Shared/
│   ├── TestFactories/
│   ├── TestData/
│   └── Assertions/
│
└── README.md
````

---

## Test naming conventions

Gebruik consistente en beschrijvende testnamen.

### Algemene regel

```
MethodUnderTest_StateUnderTest_ExpectedResult
```

### Voorbeelden

```csharp
Register_WithInvalidEmail_ShowsEmailError
Register_MissingGender_ShowsGenderError
UserController_GetById_ReturnsUser
```

### UI-tests

```
Page_Action_Result
```

Voorbeeld:

```csharp
Register_MissingGender_ShouldShowGenderError
```

---

## Installatie van test-dependencies

Zorg dat het testproject minimaal de volgende pakketten bevat:

* `xunit`
* `xunit.runner.visualstudio`
* `Microsoft.AspNetCore.Mvc.Testing`
* `Microsoft.EntityFrameworkCore.Sqlite`
* `Selenium.WebDriver`
* `Selenium.Support`

Herstel daarna de packages:

```bash
dotnet restore
```

---

## Tests uitvoeren

### Via .NET CLI

```bash
dotnet test
```

### Alleen specifieke tests

```bash
dotnet test --filter FullyQualifiedName~RegisterTests
```

### Via Visual Studio

* Open **Test Explorer**
* Run alle tests of selecteer individuele tests

---

## Integratietests — aanbevelingen

### Test-host

* Gebruik een aparte entrypoint (`ProgramForTests`)
* Start de applicatie met minimale configuratie

### Database

* Gebruik **in-memory SQLite**
* Houd de SQLite-verbinding open voor de levensduur van de test-factory
* Pas migraties toe bij startup (`Database.Migrate()`)

### DbContext

* Verwijder de productie-registratie
* Registreer een test-DbContext in de test-servicecontainer

### Richtlijnen

* Verander geen productcode enkel voor tests
* Vervang services via dependency injection
* Tests moeten onafhankelijk en herhaalbaar zijn

---

## UI-tests (Selenium) — richtlijnen

UI-tests verifiëren volledige gebruikersstromen en zijn daarom trager dan andere tests.

### Best practices

* Gebruik **Page Object Model (POM)**
* Geen directe `WebDriver`-calls in tests
* Gebruik expliciete waits (`WebDriverWait`)
* Gebruik **geen** `Thread.Sleep`
* Gebruik `data-testid` attributen in de frontend
* Assert op zichtbare UI-staat, niet op timing

### Page Object Model regels

* Eén pagina = één class
* Geen assertions in Page Objects
* Page Objects bevatten geen testlogica
* Alle locators zijn `private`
* Methodes zijn semantisch (`FillForm`, `Submit`, `SelectRole`)

---

## Testdata & factories

Gebruik **factories** om testdata te genereren en duplicatie te voorkomen.

### Voorbeeld

```csharp
public static class TestUserFactory
{
    public static RegisterUserDto ValidPatient() => new()
    {
        FirstName = "Jan",
        LastName = "Jansen",
        Email = $"test{Guid.NewGuid():N}@test.com",
        Password = "P@ss12345"
    };
}
```

### Richtlijnen

* Gebruik `Guid` voor unieke waarden
* Vermijd hard-coded IDs
* Tests mogen geen afhankelijkheid van elkaar hebben

---

## Asynchrone tests & betrouwbaarheid

Frontend frameworks (zoals Vue of React) renderen asynchroon.

### Richtlijnen

* Verwacht DOM re-renders na submit
* Gebruik expliciete waits voor zichtbare UI-elementen
* Her-lokaliseer elementen na state changes
* Wacht op **resultaat**, niet op tijd

---

## CI/CD integratie

### Aanbevolen strategie

* Unit tests draaien altijd (PR & main)
* Integratietests draaien bij PR’s
* UI-tests draaien optioneel of nightly

### Doel

* Snelle feedback voor developers
* Geen flaky tests in CI
* Betrouwbare deployments

---

## Veelvoorkomende problemen & oplossingen

### StaleElementReferenceException

* Oorzaak: frontend her-rendert DOM
* Oplossing: gebruik expliciete waits en her-lokalisatie

### WebDriverTimeoutException

* Oorzaak: locator vindt geen element
* Controleer HTML-structuur en `data-testid`

### In-memory SQLite verliest schema

* Oorzaak: verbinding wordt gesloten
* Oplossing: houd de verbinding open in de test-factory

### Flaky tests

* Gebruik unieke testdata
* Vermijd gedeelde state
* Vermijd timing-afhankelijke asserts

---

## Beleid en privacy

* Log geen gevoelige gegevens (wachtwoorden, tokens)
* Gebruik alleen testaccounts
* Houd testdata tijdelijk
* Ruim oude testdata periodiek op indien nodig

---

## Documentatie en nuttige links

* xUnit
  [https://xunit.net/](https://xunit.net/)

* ASP.NET Core integratietests
  [https://learn.microsoft.com/aspnet/core/test/integration-tests](https://learn.microsoft.com/aspnet/core/test/integration-tests)

* .NET testing
  [https://learn.microsoft.com/dotnet/core/testing/](https://learn.microsoft.com/dotnet/core/testing/)

* EF Core testing
  [https://learn.microsoft.com/ef/core/testing/](https://learn.microsoft.com/ef/core/testing/)

* SQLite in-memory
  [https://learn.microsoft.com/dotnet/standard/data/sqlite/in-memory-databases](https://learn.microsoft.com/dotnet/standard/data/sqlite/in-memory-databases)

---

Houd tests kort, betrouwbaar en herhaalbaar.
Draai tests regelmatig tijdens ontwikkeling en vóór iedere merge.

```

