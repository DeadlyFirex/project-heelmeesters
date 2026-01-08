# README
## Database/Data
This directory contains JSON files that hold seed data for the database.

The `.json` files in this directory are used to seed the database with initial data. \
Each file corresponds to a specific table or collection in the database.

### File Descriptions
- `insurer.json`: Contains initial insurer data including names, phone numbers, e-mailadresses and insured users
- `users.json`: Contains initial user data including usernames, passwords, and roles.
- `userRoles.json`: Defines the different roles available for users in the system.
- `userSpecialism.json`: Lists the specialisms associated with users.\
- `declaration.json`: Contains example declarations with their lines used for seeding the declarations tables.
- `declarationLines.json`: Contains example declaration lines used for seeding the declaration lines tables.


### Passwords
For security reasons, all passwords in the `users.json` file are hashed, so they cannot be read in plain text. \
For local usage, the following default passwords are setup

| Email                             | Password         |
|-----------------------------------|------------------|
| patientXX@patient.com             | Patient@12345    |
| gpXX@gp.com                       | Gp@12345         |
| specialistXX@specialist.com       | Specialist@12345 |
| administration@administration.com | Admin@12345      |
| admin@admin.com                   | Admin@12345      |


