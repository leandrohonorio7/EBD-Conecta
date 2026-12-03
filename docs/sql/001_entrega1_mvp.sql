CREATE SCHEMA IF NOT EXISTS ebd;

CREATE TABLE IF NOT EXISTS ebd."Churches" (
    "Id" uuid PRIMARY KEY,
    "Name" varchar(160) NOT NULL,
    "Slug" varchar(160) NOT NULL UNIQUE,
    "InviteCode" varchar(32) NOT NULL UNIQUE,
    "LogoUrl" text NULL,
    "PrimaryColor" varchar(16) NOT NULL DEFAULT '#3154c9',
    "IsActive" boolean NOT NULL DEFAULT true,
    "CreatedAt" timestamptz NOT NULL,
    "UpdatedAt" timestamptz NULL
);

CREATE TABLE IF NOT EXISTS ebd."Users" (
    "Id" uuid PRIMARY KEY,
    "DisplayName" varchar(160) NOT NULL,
    "Email" varchar(320) NOT NULL UNIQUE,
    "PasswordHash" varchar(512) NOT NULL,
    "IsActive" boolean NOT NULL DEFAULT true,
    "CreatedAt" timestamptz NOT NULL,
    "UpdatedAt" timestamptz NULL
);

CREATE TABLE IF NOT EXISTS ebd."ChurchMemberships" (
    "Id" uuid PRIMARY KEY,
    "ChurchId" uuid NOT NULL REFERENCES ebd."Churches"("Id") ON DELETE RESTRICT,
    "UserId" uuid NOT NULL REFERENCES ebd."Users"("Id") ON DELETE RESTRICT,
    "Role" integer NOT NULL,
    "IsActive" boolean NOT NULL DEFAULT true,
    "CreatedAt" timestamptz NOT NULL,
    "UpdatedAt" timestamptz NULL,
    UNIQUE ("ChurchId", "UserId")
);

CREATE TABLE IF NOT EXISTS ebd."ChurchClasses" (
    "Id" uuid PRIMARY KEY,
    "ChurchId" uuid NOT NULL REFERENCES ebd."Churches"("Id") ON DELETE RESTRICT,
    "Name" varchar(160) NOT NULL,
    "AgeRange" varchar(100) NULL,
    "Theme" varchar(200) NULL,
    "IsActive" boolean NOT NULL DEFAULT true,
    "CreatedAt" timestamptz NOT NULL,
    "UpdatedAt" timestamptz NULL
);

CREATE TABLE IF NOT EXISTS ebd."Students" (
    "Id" uuid PRIMARY KEY,
    "ChurchId" uuid NOT NULL REFERENCES ebd."Churches"("Id") ON DELETE RESTRICT,
    "UserId" uuid NULL REFERENCES ebd."Users"("Id") ON DELETE RESTRICT,
    "DisplayName" varchar(160) NOT NULL,
    "IsVisitor" boolean NOT NULL DEFAULT false,
    "IsActive" boolean NOT NULL DEFAULT true,
    "CreatedAt" timestamptz NOT NULL,
    "UpdatedAt" timestamptz NULL
);

CREATE TABLE IF NOT EXISTS ebd."ClassEnrollments" (
    "Id" uuid PRIMARY KEY,
    "ChurchId" uuid NOT NULL REFERENCES ebd."Churches"("Id") ON DELETE RESTRICT,
    "ClassId" uuid NOT NULL REFERENCES ebd."ChurchClasses"("Id") ON DELETE RESTRICT,
    "StudentId" uuid NOT NULL REFERENCES ebd."Students"("Id") ON DELETE RESTRICT,
    "IsActive" boolean NOT NULL DEFAULT true,
    "CreatedAt" timestamptz NOT NULL,
    "UpdatedAt" timestamptz NULL,
    UNIQUE ("ChurchId", "ClassId", "StudentId")
);

CREATE TABLE IF NOT EXISTS ebd."Lessons" (
    "Id" uuid PRIMARY KEY,
    "ChurchId" uuid NOT NULL REFERENCES ebd."Churches"("Id") ON DELETE RESTRICT,
    "Title" varchar(200) NOT NULL,
    "LessonDate" date NOT NULL,
    "BibleReference" varchar(200) NOT NULL,
    "Summary" varchar(8000) NOT NULL,
    "PracticalChallenge" varchar(4000) NOT NULL,
    "CreatedAt" timestamptz NOT NULL,
    "UpdatedAt" timestamptz NULL
);

CREATE TABLE IF NOT EXISTS ebd."LessonChallenges" (
    "Id" uuid PRIMARY KEY,
    "ChurchId" uuid NOT NULL REFERENCES ebd."Churches"("Id") ON DELETE RESTRICT,
    "LessonId" uuid NOT NULL REFERENCES ebd."Lessons"("Id") ON DELETE RESTRICT,
    "Title" varchar(200) NOT NULL,
    "Deadline" date NOT NULL,
    "XpReward" integer NOT NULL CHECK ("XpReward" >= 0),
    "CreatedAt" timestamptz NOT NULL,
    "UpdatedAt" timestamptz NULL
);

CREATE TABLE IF NOT EXISTS ebd."ChallengeAcceptances" (
    "Id" uuid PRIMARY KEY,
    "ChurchId" uuid NOT NULL REFERENCES ebd."Churches"("Id") ON DELETE RESTRICT,
    "StudentId" uuid NOT NULL REFERENCES ebd."Students"("Id") ON DELETE RESTRICT,
    "LessonChallengeId" uuid NOT NULL REFERENCES ebd."LessonChallenges"("Id") ON DELETE RESTRICT,
    "AcceptedAt" timestamptz NOT NULL,
    "CompletedAt" timestamptz NULL,
    "CreatedAt" timestamptz NOT NULL,
    "UpdatedAt" timestamptz NULL,
    UNIQUE ("ChurchId", "StudentId", "LessonChallengeId")
);

CREATE TABLE IF NOT EXISTS ebd."QrAttendanceSessions" (
    "Id" uuid PRIMARY KEY,
    "ChurchId" uuid NOT NULL REFERENCES ebd."Churches"("Id") ON DELETE RESTRICT,
    "ClassId" uuid NOT NULL REFERENCES ebd."ChurchClasses"("Id") ON DELETE RESTRICT,
    "LessonId" uuid NOT NULL REFERENCES ebd."Lessons"("Id") ON DELETE RESTRICT,
    "TokenHash" varchar(512) NOT NULL UNIQUE,
    "ExpiresAt" timestamptz NOT NULL,
    "IsActive" boolean NOT NULL DEFAULT true,
    "CreatedAt" timestamptz NOT NULL,
    "UpdatedAt" timestamptz NULL
);

CREATE TABLE IF NOT EXISTS ebd."Attendances" (
    "Id" uuid PRIMARY KEY,
    "ChurchId" uuid NOT NULL REFERENCES ebd."Churches"("Id") ON DELETE RESTRICT,
    "ClassId" uuid NOT NULL REFERENCES ebd."ChurchClasses"("Id") ON DELETE RESTRICT,
    "LessonId" uuid NOT NULL REFERENCES ebd."Lessons"("Id") ON DELETE RESTRICT,
    "StudentId" uuid NOT NULL REFERENCES ebd."Students"("Id") ON DELETE RESTRICT,
    "Present" boolean NOT NULL,
    "BroughtBible" boolean NOT NULL,
    "IsVisitor" boolean NOT NULL,
    "IsOnTime" boolean NOT NULL,
    "Source" integer NOT NULL,
    "ClientOperationId" varchar(100) NULL,
    "RecordedAt" timestamptz NOT NULL,
    "CreatedAt" timestamptz NOT NULL,
    "UpdatedAt" timestamptz NULL,
    UNIQUE ("ChurchId", "LessonId", "StudentId")
);

CREATE TABLE IF NOT EXISTS ebd."XpLedgers" (
    "Id" uuid PRIMARY KEY,
    "ChurchId" uuid NOT NULL REFERENCES ebd."Churches"("Id") ON DELETE RESTRICT,
    "StudentId" uuid NOT NULL REFERENCES ebd."Students"("Id") ON DELETE RESTRICT,
    "EventType" integer NOT NULL,
    "Points" integer NOT NULL,
    "ReferenceId" uuid NULL,
    "IdempotencyKey" varchar(100) NOT NULL,
    "CreatedAt" timestamptz NOT NULL,
    "UpdatedAt" timestamptz NULL,
    UNIQUE ("ChurchId", "IdempotencyKey")
);

CREATE TABLE IF NOT EXISTS ebd."StudentXpBalances" (
    "Id" uuid PRIMARY KEY,
    "ChurchId" uuid NOT NULL REFERENCES ebd."Churches"("Id") ON DELETE RESTRICT,
    "StudentId" uuid NOT NULL REFERENCES ebd."Students"("Id") ON DELETE RESTRICT,
    "Balance" integer NOT NULL DEFAULT 0,
    "CreatedAt" timestamptz NOT NULL,
    "UpdatedAt" timestamptz NULL,
    UNIQUE ("ChurchId", "StudentId")
);

CREATE TABLE IF NOT EXISTS ebd."RefreshTokens" (
    "Id" uuid PRIMARY KEY,
    "UserId" uuid NOT NULL REFERENCES ebd."Users"("Id") ON DELETE CASCADE,
    "TokenHash" varchar(512) NOT NULL UNIQUE,
    "FamilyId" varchar(64) NOT NULL,
    "ExpiresAt" timestamptz NOT NULL,
    "RevokedAt" timestamptz NULL,
    "CreatedAt" timestamptz NOT NULL,
    "UpdatedAt" timestamptz NULL
);

CREATE INDEX IF NOT EXISTS "IX_Lessons_ChurchId_LessonDate"
    ON ebd."Lessons"("ChurchId", "LessonDate");
CREATE INDEX IF NOT EXISTS "IX_Attendances_ChurchId_ClassId_RecordedAt"
    ON ebd."Attendances"("ChurchId", "ClassId", "RecordedAt");
CREATE INDEX IF NOT EXISTS "IX_XpLedgers_ChurchId_StudentId_CreatedAt"
    ON ebd."XpLedgers"("ChurchId", "StudentId", "CreatedAt");
