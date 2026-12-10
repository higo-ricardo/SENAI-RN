-- Script de criação do banco de dados real (SQL Server)
-- Requisito 1: configurar ambiente de desenvolvimento e banco de dados

IF DB_ID('ExoApiDb') IS NULL
BEGIN
    CREATE DATABASE ExoApiDb;
END;
GO

USE ExoApiDb;
GO

IF OBJECT_ID('dbo.Projetos', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Projetos (
        Id          INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Nome        NVARCHAR(100)     NOT NULL,
        Descricao   NVARCHAR(500)     NULL,
        DataInicio  DATETIME2         NOT NULL,
        DataFim     DATETIME2         NOT NULL,
        Ativo       BIT               NOT NULL DEFAULT 1
    );
END;
GO

IF OBJECT_ID('dbo.Usuarios', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Usuarios (
        Id      INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Email   NVARCHAR(150)     NOT NULL UNIQUE,
        Senha   NVARCHAR(100)     NOT NULL,
        Perfil  NVARCHAR(50)      NOT NULL
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WHERE Email = 'admin@exoapi.com')
BEGIN
    INSERT INTO dbo.Usuarios (Email, Senha, Perfil)
    VALUES ('admin@exoapi.com', 'admin123', 'Administrador');
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Projetos)
BEGIN
    INSERT INTO dbo.Projetos (Nome, Descricao, DataInicio, DataFim, Ativo)
    VALUES
        ('Projeto Exemplo', 'Projeto inicial cadastrado pelo script.', SYSDATETIME(), DATEADD(DAY, 30, SYSDATETIME()), 1);
END;
GO
