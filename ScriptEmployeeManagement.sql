IF DB_ID(N'employee_management') IS NULL
BEGIN
    CREATE DATABASE employee_management;
END
GO

USE employee_management;
GO

IF OBJECT_ID('dbo.department', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.department 
    (
        id          UNIQUEIDENTIFIER NOT NULL CONSTRAINT pk_department PRIMARY KEY DEFAULT NEWID(),
        name        NVARCHAR(150) NOT NULL,
        created_at  DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        CONSTRAINT  uq_department_name UNIQUE (name)
    );
    CREATE INDEX ix_job_title_name ON dbo.department(name);
END
GO

IF OBJECT_ID('dbo.job_title', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.job_title 
    (
        id          UNIQUEIDENTIFIER NOT NULL CONSTRAINT pk_job_title PRIMARY KEY DEFAULT NEWID(),
        name        NVARCHAR(150) NOT NULL,
        created_at  DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        CONSTRAINT uq_job_title_name UNIQUE (name)
    );

    CREATE INDEX ix_job_title_name ON dbo.job_title(name);
END
GO

IF OBJECT_ID('dbo.employee', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.employee 
    (
        id              UNIQUEIDENTIFIER NOT NULL CONSTRAINT pk_employee PRIMARY KEY DEFAULT NEWID(),
        full_name       NVARCHAR(200) NOT NULL,
        hired_at        DATE NOT NULL,
        salary_amount   DECIMAL(18,2) NOT NULL,
        department_id   UNIQUEIDENTIFIER NOT NULL,
        job_title_id    UNIQUEIDENTIFIER NOT NULL,
        created_at      DATETIME2 NOT NULL CONSTRAINT df_employee_created_at DEFAULT SYSUTCDATETIME(),
        updated_at      DATETIME2 NULL,

        CONSTRAINT fk_employee_department_department_id
            FOREIGN KEY (department_id) 
                REFERENCES dbo.department(id),

        CONSTRAINT fk_employee_job_title_job_title_id
            FOREIGN KEY (job_title_id) 
                REFERENCES dbo.job_title(id),

        CONSTRAINT ck_employee_salary_amount_positive
            CHECK (salary_amount >= 0)
    );

    CREATE INDEX ix_employee_full_name ON dbo.employee(full_name);
    CREATE INDEX ix_employee_department_id ON dbo.employee(department_id);
    CREATE INDEX ix_employee_job_title_id ON dbo.employee(job_title_id);
END
GO