# Dataconversion
This document details how dataconversion is expected to be handled while using this application.

## Preparation
>Before updating the database, it is important to carefully prepare the migration, including dataconversions, may they be necessary. To do so, it is advised to create the migration locally, based on an environment close to the production environment. \
All existing production migrations must be present in said environment before creating the migration, otherwise problemns may occur while running the new migration.

### Steps
1. Identify the database change

Before any of the follwing steps are executed, it is necessary to identify any changes to the database. Once identified, decide if dataconversion is needed to apply these changes. The following section describes a few 

## Execution