# Testdata
## Database/Data
This directory contains JSON files that hold seed data for the database.

The `.json` files in this directory are used to seed the database with initial data. \
Each file corresponds to a specific table or collection in the database.

### File Descriptions
- `appointment.json`: Contains example appointment data including involved parties, relevant times and results.
- `declaration.json`: Contains example declarations data including involved parites and relevant times.
- `declarationLines.json`: Contains example declaration lines data including treatments and descriptions.
- `employee.json`: Contains example employee data including BIG-number and specialisms.
- `employeeSpecialism.json`: Contains initial specialism data available for employees using the system.
- `insurer.json`: Contains example insurer data including names, phone numbers, e-mailadresses and insured users.
- `medicalRecord.json`: Contains example medical record data inclusing involved parites and descriptions.
- `patient.json`: Contains example patient data including date of birth, insurers and general practitioners.
- `referral.json`: Contains example referral data including involved parites, descriptions and treatments.
- `treatment.json`: Contains initial treatment data available for employees using the system.
- `users.json`: Contains example user data including usernames, passwords, and roles.
- `userRole.json`: Contains initial roles available for users using the system.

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