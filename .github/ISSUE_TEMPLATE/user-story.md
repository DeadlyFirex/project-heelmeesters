---
name: User Story
about: Write your User Story according to this template
title: "[US] "
labels: enhancement
assignees: ''

---

## User Story  
Als een **[type of user]**, wil ik **[een feature of capabiltieit]** zodat **[de waarde of voordeel]**.

---

## Acceptance Criteria  
- [ ] **GEGEVEN** [context]  
  **WANNEER** [action]  
  **DAN** [outcome]
Meer AC's wanneer nodig...

---

## Testcases
### Test Case 1
**Test Case ID:** TC-[UserStoryID]-01  
**Titel:** [Korte beschrijving van wat deze test valideert]

**Precondities**  
_Alle vereiste instellingen, omgevingsstatus, gegevens of configuraties_

**Teststappen**  
1. [Stap 1]  
2. [Stap 2]

**Verwacht resultaat**  
_Wat zou er moeten gebeuren als de functie correct werkt?_

---

## Description / Notes  
_Voeg extra context, vereisten, beperkingen, discussies of links._

---

## Definition of Ready
- [ ] De user story is opgesteld volgens het format:
  - Als (rol) wil ik (functionaliteit), zodat (reden).
- [ ] De user story voldoet aan de INVEST-principes en aan de 3 V’s voor testbaarheid.
- [ ] De acceptatiecriteria zijn geformuleerd volgens het Gherkin-formaat:
  - **GEGEVEN** (voorwaarde), **WANNEER** (actie), **DAN** (resultaat).
- [ ] Afhankelijkheden met andere taken of externe factoren zijn geïdentificeerd en vormen geen blokkade.
- [ ] De user story, acceptatiecriteria en testcases bevatten de afgesproken ID-structuur.
- [ ] De user story, taken en acceptatiecriteria zijn voor elk teamlid volledig begrijpelijk zonder extra toelichting.

---

## Definition of Done 
### Basis
- [ ] De functionaliteit voldoet aan alle acceptatiecriteria van de user story.
- [ ] Er zijn geen bekende bugs of errors.
- [ ] De implementatie maakt gebruik van audit-trails.
- [ ] De code logt acties, waarschuwingen en errors
### Testing
- [ ] Alle GitHub Actions zijn succesvol afgerond.
- [ ] Tests voor de nieuwe implementatie zijn toegevoegd en slagen.
- [ ] Bestaande tests slagen zonder regressies.
### Accessibility
- [ ] De implementatie voldoet aan de afgesproken toegankelijkheids­vereisten.
- [ ] De implementatie voldoet aan de AVG-richtlijnen.
### Documentatie
- [ ] Complexe codeblokken zijn voorzien van duidelijke comments.
- [ ] Functies en classes bevatten een correcte en volledige docstring.
- [ ] De nieuwe of aangepaste functionaliteit is gedocumenteerd in een .md-bestand. 
### Pre-acceptance
- [ ] De code is gereviewd door minimaal twee teamleden en alle feedback is verwerkt.
- [ ] De code is gedeployed op de server, en werkt zoals verwacht.
