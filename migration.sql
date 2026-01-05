USE [acc-team-h];
GO

IF DB_NAME() = 'acc-team-h'
BEGIN

    IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
    BEGIN
        CREATE TABLE [__EFMigrationsHistory] (
            [MigrationId] nvarchar(150) NOT NULL,
            [ProductVersion] nvarchar(32) NOT NULL,
            CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
        );
    END;

    BEGIN TRANSACTION;
    IF NOT EXISTS (
        SELECT * FROM [__EFMigrationsHistory]
        WHERE [MigrationId] = N'20260105114337_InitCreate'
    )
    BEGIN
        CREATE TABLE [EmployeeSpecialism] (
            [Id] int NOT NULL IDENTITY,
            [Name] nvarchar(100) NOT NULL,
            [Description] nvarchar(250) NOT NULL,
            [Code] nvarchar(4) NOT NULL,
            CONSTRAINT [PK_EmployeeSpecialism] PRIMARY KEY ([Id])
        );
    END;

    IF NOT EXISTS (
        SELECT * FROM [__EFMigrationsHistory]
        WHERE [MigrationId] = N'20260105114337_InitCreate'
    )
    BEGIN
        CREATE TABLE [Insurer] (
            [Id] int NOT NULL IDENTITY,
            [Name] nvarchar(100) NOT NULL,
            [PhoneNumber] nvarchar(20) NOT NULL,
            [Email] nvarchar(500) NOT NULL,
            CONSTRAINT [PK_Insurer] PRIMARY KEY ([Id])
        );
    END;

    IF NOT EXISTS (
        SELECT * FROM [__EFMigrationsHistory]
        WHERE [MigrationId] = N'20260105114337_InitCreate'
    )
    BEGIN
        CREATE TABLE [User] (
            [Id] int NOT NULL IDENTITY,
            [FirstName] nvarchar(100) NOT NULL,
            [LastName] nvarchar(100) NOT NULL,
            [Email] nvarchar(200) NOT NULL,
            [Gender] int NOT NULL,
            [PasswordHash] nvarchar(500) NOT NULL,
            CONSTRAINT [PK_User] PRIMARY KEY ([Id])
        );
    END;

    IF NOT EXISTS (
        SELECT * FROM [__EFMigrationsHistory]
        WHERE [MigrationId] = N'20260105114337_InitCreate'
    )
    BEGIN
        CREATE TABLE [UserRole] (
            [Id] int NOT NULL IDENTITY,
            [Name] nvarchar(100) NOT NULL,
            [Description] nvarchar(250) NOT NULL,
            [Code] nvarchar(4) NOT NULL,
            CONSTRAINT [PK_UserRole] PRIMARY KEY ([Id])
        );
    END;

    IF NOT EXISTS (
        SELECT * FROM [__EFMigrationsHistory]
        WHERE [MigrationId] = N'20260105114337_InitCreate'
    )
    BEGIN
        CREATE TABLE [Treatment] (
            [Id] int NOT NULL IDENTITY,
            [Code] nvarchar(5) NOT NULL,
            [SpecialismId] int NOT NULL,
            [Description] nvarchar(250) NOT NULL,
            [Duration] int NOT NULL,
            [Cost] decimal(18,2) NOT NULL,
            CONSTRAINT [PK_Treatment] PRIMARY KEY ([Id]),
            CONSTRAINT [FK_Treatment_EmployeeSpecialism_SpecialismId] FOREIGN KEY ([SpecialismId]) REFERENCES [EmployeeSpecialism] ([Id])
        );
    END;

    IF NOT EXISTS (
        SELECT * FROM [__EFMigrationsHistory]
        WHERE [MigrationId] = N'20260105114337_InitCreate'
    )
    BEGIN
        CREATE TABLE [Audit] (
            [Id] int NOT NULL IDENTITY,
            [CreatedAt] datetime2 NOT NULL,
            [TypeEnum] int NOT NULL,
            [Details] nvarchar(max) NOT NULL,
            [UserId] int NULL,
            CONSTRAINT [PK_Audit] PRIMARY KEY ([Id]),
            CONSTRAINT [FK_Audit_User_UserId] FOREIGN KEY ([UserId]) REFERENCES [User] ([Id])
        );
    END;

    IF NOT EXISTS (
        SELECT * FROM [__EFMigrationsHistory]
        WHERE [MigrationId] = N'20260105114337_InitCreate'
    )
    BEGIN
        CREATE TABLE [Employee] (
            [Id] int NOT NULL IDENTITY,
            [BigNumber] nvarchar(11) NOT NULL,
            [UserId] int NOT NULL,
            CONSTRAINT [PK_Employee] PRIMARY KEY ([Id]),
            CONSTRAINT [FK_Employee_User_UserId] FOREIGN KEY ([UserId]) REFERENCES [User] ([Id])
        );
    END;

    IF NOT EXISTS (
        SELECT * FROM [__EFMigrationsHistory]
        WHERE [MigrationId] = N'20260105114337_InitCreate'
    )
    BEGIN
        CREATE TABLE [UserUserRole] (
            [RolesId] int NOT NULL,
            [UsersId] int NOT NULL,
            CONSTRAINT [PK_UserUserRole] PRIMARY KEY ([RolesId], [UsersId]),
            CONSTRAINT [FK_UserUserRole_UserRole_RolesId] FOREIGN KEY ([RolesId]) REFERENCES [UserRole] ([Id]) ON DELETE CASCADE,
            CONSTRAINT [FK_UserUserRole_User_UsersId] FOREIGN KEY ([UsersId]) REFERENCES [User] ([Id]) ON DELETE CASCADE
        );
    END;

    IF NOT EXISTS (
        SELECT * FROM [__EFMigrationsHistory]
        WHERE [MigrationId] = N'20260105114337_InitCreate'
    )
    BEGIN
        CREATE TABLE [EmployeeEmployeeSpecialism] (
            [EmployeesId] int NOT NULL,
            [SpecializationsId] int NOT NULL,
            CONSTRAINT [PK_EmployeeEmployeeSpecialism] PRIMARY KEY ([EmployeesId], [SpecializationsId]),
            CONSTRAINT [FK_EmployeeEmployeeSpecialism_EmployeeSpecialism_SpecializationsId] FOREIGN KEY ([SpecializationsId]) REFERENCES [EmployeeSpecialism] ([Id]) ON DELETE CASCADE,
            CONSTRAINT [FK_EmployeeEmployeeSpecialism_Employee_EmployeesId] FOREIGN KEY ([EmployeesId]) REFERENCES [Employee] ([Id]) ON DELETE CASCADE
        );
    END;

    IF NOT EXISTS (
        SELECT * FROM [__EFMigrationsHistory]
        WHERE [MigrationId] = N'20260105114337_InitCreate'
    )
    BEGIN
        CREATE TABLE [Patient] (
            [Id] int NOT NULL IDENTITY,
            [DateOfBirth] datetime2 NOT NULL,
            [UserId] int NOT NULL,
            [InsurerId] int NOT NULL,
            [GeneralPractitionerId] int NOT NULL,
            CONSTRAINT [PK_Patient] PRIMARY KEY ([Id]),
            CONSTRAINT [FK_Patient_Employee_GeneralPractitionerId] FOREIGN KEY ([GeneralPractitionerId]) REFERENCES [Employee] ([Id]),
            CONSTRAINT [FK_Patient_Insurer_InsurerId] FOREIGN KEY ([InsurerId]) REFERENCES [Insurer] ([Id]),
            CONSTRAINT [FK_Patient_User_UserId] FOREIGN KEY ([UserId]) REFERENCES [User] ([Id])
        );
    END;

    IF NOT EXISTS (
        SELECT * FROM [__EFMigrationsHistory]
        WHERE [MigrationId] = N'20260105114337_InitCreate'
    )
    BEGIN
        CREATE TABLE [Referral] (
            [Id] int NOT NULL IDENTITY,
            [Description] nvarchar(250) NOT NULL,
            [CreatedAt] datetime2 NOT NULL,
            [PatientId] int NOT NULL,
            [GeneralPractitionerId] int NOT NULL,
            [TreatmentId] int NOT NULL,
            CONSTRAINT [PK_Referral] PRIMARY KEY ([Id]),
            CONSTRAINT [FK_Referral_Employee_GeneralPractitionerId] FOREIGN KEY ([GeneralPractitionerId]) REFERENCES [Employee] ([Id]),
            CONSTRAINT [FK_Referral_Patient_PatientId] FOREIGN KEY ([PatientId]) REFERENCES [Patient] ([Id]),
            CONSTRAINT [FK_Referral_Treatment_TreatmentId] FOREIGN KEY ([TreatmentId]) REFERENCES [Treatment] ([Id])
        );
    END;

    IF NOT EXISTS (
        SELECT * FROM [__EFMigrationsHistory]
        WHERE [MigrationId] = N'20260105114337_InitCreate'
    )
    BEGIN
        CREATE TABLE [Appointment] (
            [Id] int NOT NULL IDENTITY,
            [PatientId] int NOT NULL,
            [SpecialistId] int NOT NULL,
            [ReferralId] int NOT NULL,
            [StartTime] datetime2 NOT NULL,
            [EndTime] datetime2 NOT NULL,
            [Remark] nvarchar(1000) NULL,
            [Result] nvarchar(1000) NULL,
            CONSTRAINT [PK_Appointment] PRIMARY KEY ([Id]),
            CONSTRAINT [FK_Appointment_Employee_SpecialistId] FOREIGN KEY ([SpecialistId]) REFERENCES [Employee] ([Id]),
            CONSTRAINT [FK_Appointment_Patient_PatientId] FOREIGN KEY ([PatientId]) REFERENCES [Patient] ([Id]),
            CONSTRAINT [FK_Appointment_Referral_ReferralId] FOREIGN KEY ([ReferralId]) REFERENCES [Referral] ([Id])
        );
    END;

    IF NOT EXISTS (
        SELECT * FROM [__EFMigrationsHistory]
        WHERE [MigrationId] = N'20260105114337_InitCreate'
    )
    BEGIN
        CREATE TABLE [Declaration] (
            [Id] int NOT NULL IDENTITY,
            [PatientId] int NOT NULL,
            [AppointmentId] int NOT NULL,
            [SpecialistId] int NOT NULL,
            [InsurerId] int NOT NULL,
            [CreatedAt] datetime2 NOT NULL,
            [SubmittedAt] datetime2 NULL,
            CONSTRAINT [PK_Declaration] PRIMARY KEY ([Id]),
            CONSTRAINT [FK_Declaration_Appointment_AppointmentId] FOREIGN KEY ([AppointmentId]) REFERENCES [Appointment] ([Id]),
            CONSTRAINT [FK_Declaration_Employee_SpecialistId] FOREIGN KEY ([SpecialistId]) REFERENCES [Employee] ([Id]),
            CONSTRAINT [FK_Declaration_Insurer_InsurerId] FOREIGN KEY ([InsurerId]) REFERENCES [Insurer] ([Id]),
            CONSTRAINT [FK_Declaration_Patient_PatientId] FOREIGN KEY ([PatientId]) REFERENCES [Patient] ([Id])
        );
    END;

    IF NOT EXISTS (
        SELECT * FROM [__EFMigrationsHistory]
        WHERE [MigrationId] = N'20260105114337_InitCreate'
    )
    BEGIN
        CREATE TABLE [DeclarationLine] (
            [Id] int NOT NULL IDENTITY,
            [TreatmentId] int NOT NULL,
            [DeclarationId] int NOT NULL,
            [Description] nvarchar(1000) NOT NULL,
            CONSTRAINT [PK_DeclarationLine] PRIMARY KEY ([Id]),
            CONSTRAINT [FK_DeclarationLine_Declaration_DeclarationId] FOREIGN KEY ([DeclarationId]) REFERENCES [Declaration] ([Id]),
            CONSTRAINT [FK_DeclarationLine_Treatment_TreatmentId] FOREIGN KEY ([TreatmentId]) REFERENCES [Treatment] ([Id])
        );
    END;

    IF NOT EXISTS (
        SELECT * FROM [__EFMigrationsHistory]
        WHERE [MigrationId] = N'20260105114337_InitCreate'
    )
    BEGIN
        CREATE INDEX [IX_Appointment_PatientId] ON [Appointment] ([PatientId]);
    END;

    IF NOT EXISTS (
        SELECT * FROM [__EFMigrationsHistory]
        WHERE [MigrationId] = N'20260105114337_InitCreate'
    )
    BEGIN
        CREATE UNIQUE INDEX [IX_Appointment_ReferralId] ON [Appointment] ([ReferralId]);
    END;

    IF NOT EXISTS (
        SELECT * FROM [__EFMigrationsHistory]
        WHERE [MigrationId] = N'20260105114337_InitCreate'
    )
    BEGIN
        CREATE INDEX [IX_Appointment_SpecialistId] ON [Appointment] ([SpecialistId]);
    END;

    IF NOT EXISTS (
        SELECT * FROM [__EFMigrationsHistory]
        WHERE [MigrationId] = N'20260105114337_InitCreate'
    )
    BEGIN
        CREATE INDEX [IX_Audit_UserId] ON [Audit] ([UserId]);
    END;

    IF NOT EXISTS (
        SELECT * FROM [__EFMigrationsHistory]
        WHERE [MigrationId] = N'20260105114337_InitCreate'
    )
    BEGIN
        CREATE INDEX [IX_Declaration_AppointmentId] ON [Declaration] ([AppointmentId]);
    END;

    IF NOT EXISTS (
        SELECT * FROM [__EFMigrationsHistory]
        WHERE [MigrationId] = N'20260105114337_InitCreate'
    )
    BEGIN
        CREATE INDEX [IX_Declaration_InsurerId] ON [Declaration] ([InsurerId]);
    END;

    IF NOT EXISTS (
        SELECT * FROM [__EFMigrationsHistory]
        WHERE [MigrationId] = N'20260105114337_InitCreate'
    )
    BEGIN
        CREATE INDEX [IX_Declaration_PatientId] ON [Declaration] ([PatientId]);
    END;

    IF NOT EXISTS (
        SELECT * FROM [__EFMigrationsHistory]
        WHERE [MigrationId] = N'20260105114337_InitCreate'
    )
    BEGIN
        CREATE INDEX [IX_Declaration_SpecialistId] ON [Declaration] ([SpecialistId]);
    END;

    IF NOT EXISTS (
        SELECT * FROM [__EFMigrationsHistory]
        WHERE [MigrationId] = N'20260105114337_InitCreate'
    )
    BEGIN
        CREATE INDEX [IX_DeclarationLine_DeclarationId] ON [DeclarationLine] ([DeclarationId]);
    END;

    IF NOT EXISTS (
        SELECT * FROM [__EFMigrationsHistory]
        WHERE [MigrationId] = N'20260105114337_InitCreate'
    )
    BEGIN
        CREATE INDEX [IX_DeclarationLine_TreatmentId] ON [DeclarationLine] ([TreatmentId]);
    END;

    IF NOT EXISTS (
        SELECT * FROM [__EFMigrationsHistory]
        WHERE [MigrationId] = N'20260105114337_InitCreate'
    )
    BEGIN
        CREATE UNIQUE INDEX [IX_Employee_UserId] ON [Employee] ([UserId]);
    END;

    IF NOT EXISTS (
        SELECT * FROM [__EFMigrationsHistory]
        WHERE [MigrationId] = N'20260105114337_InitCreate'
    )
    BEGIN
        CREATE INDEX [IX_EmployeeEmployeeSpecialism_SpecializationsId] ON [EmployeeEmployeeSpecialism] ([SpecializationsId]);
    END;

    IF NOT EXISTS (
        SELECT * FROM [__EFMigrationsHistory]
        WHERE [MigrationId] = N'20260105114337_InitCreate'
    )
    BEGIN
        CREATE INDEX [IX_Patient_GeneralPractitionerId] ON [Patient] ([GeneralPractitionerId]);
    END;

    IF NOT EXISTS (
        SELECT * FROM [__EFMigrationsHistory]
        WHERE [MigrationId] = N'20260105114337_InitCreate'
    )
    BEGIN
        CREATE INDEX [IX_Patient_InsurerId] ON [Patient] ([InsurerId]);
    END;

    IF NOT EXISTS (
        SELECT * FROM [__EFMigrationsHistory]
        WHERE [MigrationId] = N'20260105114337_InitCreate'
    )
    BEGIN
        CREATE UNIQUE INDEX [IX_Patient_UserId] ON [Patient] ([UserId]);
    END;

    IF NOT EXISTS (
        SELECT * FROM [__EFMigrationsHistory]
        WHERE [MigrationId] = N'20260105114337_InitCreate'
    )
    BEGIN
        CREATE INDEX [IX_Referral_GeneralPractitionerId] ON [Referral] ([GeneralPractitionerId]);
    END;

    IF NOT EXISTS (
        SELECT * FROM [__EFMigrationsHistory]
        WHERE [MigrationId] = N'20260105114337_InitCreate'
    )
    BEGIN
        CREATE INDEX [IX_Referral_PatientId] ON [Referral] ([PatientId]);
    END;

    IF NOT EXISTS (
        SELECT * FROM [__EFMigrationsHistory]
        WHERE [MigrationId] = N'20260105114337_InitCreate'
    )
    BEGIN
        CREATE INDEX [IX_Referral_TreatmentId] ON [Referral] ([TreatmentId]);
    END;

    IF NOT EXISTS (
        SELECT * FROM [__EFMigrationsHistory]
        WHERE [MigrationId] = N'20260105114337_InitCreate'
    )
    BEGIN
        CREATE INDEX [IX_Treatment_SpecialismId] ON [Treatment] ([SpecialismId]);
    END;

    IF NOT EXISTS (
        SELECT * FROM [__EFMigrationsHistory]
        WHERE [MigrationId] = N'20260105114337_InitCreate'
    )
    BEGIN
        CREATE INDEX [IX_UserUserRole_UsersId] ON [UserUserRole] ([UsersId]);
    END;

    IF NOT EXISTS (
        SELECT * FROM [__EFMigrationsHistory]
        WHERE [MigrationId] = N'20260105114337_InitCreate'
    )
    BEGIN
        INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
        VALUES (N'20260105114337_InitCreate', N'9.0.11');
    END;

    COMMIT;
END;
GO
