# Dataconversion
This document details how dataconversion is expected to be handled while using this application.

## Preparation
>Before updating the database, it is important to carefully prepare the migration, including dataconversions, may they be necessary. To do so, it is advised to create the migration locally, based on an environment close to the production environment. \
All existing production migrations must be present in said environment before creating the migration, otherwise problemns may occur while running the new migration.

### Steps
1. Identify the database change

Before any of the follwing steps are executed, it is necessary to identify any changes to the database. Once identified, decide if dataconversion is needed to apply these changes.

2. Implement necessary changes to the database context

Once it is clear how the database will change, and dataconversions are needed, there might have to be changes in the used `DB context`. These changes may be necessary when the default output genereted by `Entity Framework` is desired. Such cases include default table values or relationships. The following code detail where the changes should be added:

```c#
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        // Add changes here

        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(<DbContext>).Assembly);
    }
```

3. Create the migration

Once the `DB context` is up-to-date, a migration may be created.
>For instructions on how to do so, please see the project [README.md](https://github.com/DeadlyFirex/project-heelmeesters/blob/main/README.md) file.

4. Adding to the migration

Upon succesfully creating a new migration, it may be necessary to manually add SQL code depending on the type of dataconversion you wish to apply.


---

## Execution