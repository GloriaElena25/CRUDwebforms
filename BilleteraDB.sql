CREATE DATABASE BilleteraDB;
GO

USE BilleteraDB;
GO

CREATE TABLE Usuarios (
    IdUsuario INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    Saldo DECIMAL(18,2) NOT NULL DEFAULT 0,
    FechaRegistro DATETIME NOT NULL DEFAULT GETDATE()
);
GO

INSERT INTO Usuarios (Nombre, Email, Saldo) VALUES
('Juan Pérez', 'juanperez@example.com', 150.00),
('María López', 'marialopez@example.com', 300.50),
('Carlos Ruiz', 'carlosruiz@example.com', 50.75);
('Gloria Ortega', 'ortegaelena@gmail.com', 7000);
('Gloria Ortega Jaen', 'carlosruiz@example.com', 500);

GO
