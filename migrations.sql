IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [migration_id] nvarchar(150) NOT NULL,
        [product_version] nvarchar(32) NOT NULL,
        CONSTRAINT [pk___ef_migrations_history] PRIMARY KEY ([migration_id])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [migration_id] = N'20261015194728_InitialCreate'
)
BEGIN
    CREATE TABLE [students] (
        [student_id] int NOT NULL IDENTITY,
        [username] nvarchar(100) NOT NULL,
        [first_name] nvarchar(100) NOT NULL,
        [last_name] nvarchar(100) NOT NULL,
        [email] nvarchar(191) NOT NULL,
        [password] nvarchar(255) NOT NULL,
        [phone_number] nvarchar(30) NULL,
        [university] nvarchar(255) NULL,
        [major] nvarchar(100) NULL,
        [created_at_utc] datetime2 NOT NULL,
        [updated_at_utc] datetime2 NULL,
        CONSTRAINT [pk_students] PRIMARY KEY ([student_id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [migration_id] = N'20261015194728_InitialCreate'
)
BEGIN
    CREATE TABLE [training_providers] (
        [provider_id] int NOT NULL IDENTITY,
        [provider_name] nvarchar(255) NOT NULL,
        [provider_type] nvarchar(100) NOT NULL,
        [location] nvarchar(100) NULL,
        [website] nvarchar(255) NULL,
        [contact_email] nvarchar(191) NOT NULL,
        [phone_number] nvarchar(30) NULL,
        [password] nvarchar(255) NOT NULL,
        [status] nvarchar(20) NOT NULL DEFAULT N'Pending',
        [description] nvarchar(max) NULL,
        [created_at_utc] datetime2 NOT NULL,
        [updated_at_utc] datetime2 NULL,
        CONSTRAINT [pk_training_providers] PRIMARY KEY ([provider_id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [migration_id] = N'20261015194728_InitialCreate'
)
BEGIN
    CREATE TABLE [internships] (
        [internship_id] int NOT NULL IDENTITY,
        [provider_id] int NOT NULL,
        [title] nvarchar(255) NOT NULL,
        [training_nature] nvarchar(max) NULL,
        [location] nvarchar(100) NULL,
        [work_type] nvarchar(50) NULL,
        [category] nvarchar(255) NULL,
        [target_major] nvarchar(255) NOT NULL,
        [max_applicants] int NOT NULL,
        [status] nvarchar(20) NOT NULL DEFAULT N'Pending',
        [slug] nvarchar(255) NULL,
        [created_at_utc] datetime2 NOT NULL,
        [updated_at_utc] datetime2 NULL,
        CONSTRAINT [pk_internships] PRIMARY KEY ([internship_id]),
        CONSTRAINT [fk_internships_training_providers_provider_id] FOREIGN KEY ([provider_id]) REFERENCES [training_providers] ([provider_id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [migration_id] = N'20261015194728_InitialCreate'
)
BEGIN
    CREATE TABLE [applications] (
        [application_id] int NOT NULL IDENTITY,
        [student_id] int NOT NULL,
        [internship_id] int NOT NULL,
        [status] nvarchar(20) NOT NULL DEFAULT N'Pending',
        [apply_date] datetime2 NOT NULL,
        [updated_at_utc] datetime2 NULL,
        CONSTRAINT [pk_applications] PRIMARY KEY ([application_id]),
        CONSTRAINT [fk_applications_internships_internship_id] FOREIGN KEY ([internship_id]) REFERENCES [internships] ([internship_id]) ON DELETE CASCADE,
        CONSTRAINT [fk_applications_students_student_id] FOREIGN KEY ([student_id]) REFERENCES [students] ([student_id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [migration_id] = N'20261015194728_InitialCreate'
)
BEGIN
    CREATE TABLE [saved_internships] (
        [saved_internship_id] int NOT NULL IDENTITY,
        [student_id] int NOT NULL,
        [internship_id] int NOT NULL,
        [created_at_utc] datetime2 NOT NULL,
        [updated_at_utc] datetime2 NULL,
        CONSTRAINT [pk_saved_internships] PRIMARY KEY ([saved_internship_id]),
        CONSTRAINT [fk_saved_internships_internships_internship_id] FOREIGN KEY ([internship_id]) REFERENCES [internships] ([internship_id]) ON DELETE CASCADE,
        CONSTRAINT [fk_saved_internships_students_student_id] FOREIGN KEY ([student_id]) REFERENCES [students] ([student_id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [migration_id] = N'20261015194728_InitialCreate'
)
BEGIN
    CREATE INDEX [ix_applications_internship_id] ON [applications] ([internship_id]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [migration_id] = N'20261015194728_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [ix_applications_student_id_internship_id] ON [applications] ([student_id], [internship_id]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [migration_id] = N'20261015194728_InitialCreate'
)
BEGIN
    CREATE INDEX [ix_internships_provider_id] ON [internships] ([provider_id]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [migration_id] = N'20261015194728_InitialCreate'
)
BEGIN
    CREATE INDEX [ix_internships_slug] ON [internships] ([slug]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [migration_id] = N'20261015194728_InitialCreate'
)
BEGIN
    CREATE INDEX [ix_internships_status] ON [internships] ([status]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [migration_id] = N'20261015194728_InitialCreate'
)
BEGIN
    CREATE INDEX [ix_saved_internships_internship_id] ON [saved_internships] ([internship_id]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [migration_id] = N'20261015194728_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [ix_saved_internships_student_id_internship_id] ON [saved_internships] ([student_id], [internship_id]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [migration_id] = N'20261015194728_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [ix_students_email] ON [students] ([email]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [migration_id] = N'20261015194728_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [ix_students_username] ON [students] ([username]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [migration_id] = N'20261015194728_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [ix_training_providers_contact_email] ON [training_providers] ([contact_email]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [migration_id] = N'20261015194728_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([migration_id], [product_version])
    VALUES (N'20261015194728_InitialCreate', N'10.0.13');
END;

COMMIT;
GO

