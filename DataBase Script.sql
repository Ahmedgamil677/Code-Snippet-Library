-- Create Database
CREATE DATABASE CodeSnippetLibrary;
GO

USE CodeSnippetLibrary;
GO

-- Create Snippets Table
CREATE TABLE Snippets (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500) NULL,
    Code NVARCHAR(MAX) NOT NULL,
    Language NVARCHAR(50) NOT NULL,
    CreatedDate DATETIME2 NOT NULL,
    ModifiedDate DATETIME2 NOT NULL,
    Author NVARCHAR(50) NULL,
    IsPublic BIT NOT NULL DEFAULT 1
);
GO

-- Insert Seed Data
INSERT INTO Snippets (Title, Description, Code, Language, CreatedDate, ModifiedDate, Author, IsPublic)
VALUES 
(
    'Hello World in C#',
    'Basic C# console application',
    'using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Hello, World!");
    }
}',
    'C#',
    GETDATE(),
    GETDATE(),
    'System',
    1
),
(
    'JavaScript Fibonacci',
    'Fibonacci sequence implementation',
    'function fibonacci(n) {
    if (n <= 1) return n;
    return fibonacci(n - 1) + fibonacci(n - 2);
}

console.log(fibonacci(10));',
    'JavaScript',
    GETDATE(),
    GETDATE(),
    'System',
    1
);
GO

-- Create Indexes for Better Performance
CREATE INDEX IX_Snippets_Language ON Snippets(Language);
CREATE INDEX IX_Snippets_CreatedDate ON Snippets(CreatedDate DESC);
CREATE INDEX IX_Snippets_IsPublic ON Snippets(IsPublic);
GO

-- Verify the data was inserted
SELECT * FROM Snippets;
GO