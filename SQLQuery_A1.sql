CREATE DATABASE UNI;

USE UNI;

CREATE TABLE Centro(
Num_Centro INT PRIMARY KEY,
Nombre_Centro VARCHAR(50) NOT NULL,
Ciudad VARCHAR(50) NOT NULL);

CREATE TABLE Puesto (
Num_Puesto INT PRIMARY KEY,
Descripcion VARCHAR(100) NOT NULL);

CREATE TABLE Empleado (
Num_Empleado INT PRIMARY KEY IDENTITY(1,1),
Nombre_Empleado VARCHAR(50) NOT NULL,
Apellido_Paterno VARCHAR(50) NOT NULL,
Apellido_Materno VARCHAR(50) NOT NULL,
Fecha_Nacimiento DATE NOT NULL,
RFC AS (UPPER(SUBSTRING(Apellido_Paterno,1,2) + SUBSTRING(Apellido_Materno,1,1) + SUBSTRING(Nombre_Empleado,1,1) 
+ FORMAT(Fecha_Nacimiento, 'yyMMdd'))),
Num_Centro INT, FOREIGN KEY (Num_Centro) REFERENCES Centro(Num_Centro),
Num_Puesto INT, FOREIGN KEY (Num_Puesto) REFERENCES Puesto(Num_Puesto),
Directivo BIT NOT NULL);

CREATE TABLE Directivo (
Num_Empleado INT PRIMARY KEY, FOREIGN KEY (Num_Empleado) REFERENCES Empleado(Num_Empleado),
Num_Centro_Directivo INT, FOREIGN KEY (Num_Centro_Directivo) REFERENCES Centro(Num_Centro),
Combustible BIT NOT NULL);


INSERT INTO Centro (Num_Centro, Nombre_Centro, Ciudad)
VALUES
(000201, 'Tiendas Angel Flores Ropa', 'Culiacán'),
(000202, 'Tiendas Angel Flores Muebles', 'Culiacán'),
(000203, 'Tiendas Angel Flores Cajas', 'Culiacán'),
(049001, 'La Primavera Ropa', 'Culiacán'),
(049002, 'La Primavera Muebles', 'Culiacán'),
(049003, 'La Primavera Cajas', 'Culiacán');

INSERT INTO Puesto (Num_Puesto, Descripcion)
VALUES
(10, 'Director'),
(5, 'Vendedor'),
(11, 'Supervisor'),
(6, 'Gerente'),
(2, 'Programador');

INSERT INTO Empleado (Nombre_Empleado, Apellido_Paterno, Apellido_Materno, Fecha_Nacimiento, Num_Centro, Num_Puesto, Directivo)
VALUES
('Alan Giovanni', 'Nieto', 'Becerril', '1999-08-24', 000201, 10, 1),
('Jesus', 'Vega', 'Castro', '1996-03-26', 000202, 5, 0),
('Elena', 'Cruz', 'Diaz', '2000-08-20', 000203, 11, 1),
('Roberto', 'Mora', 'Lopez', '1980-01-13', 049001, 6, 0),
('Ana', 'Gutierrez', 'Espinoza', '1995-02-10', 049002, 2, 0);

INSERT INTO Directivo (Num_Empleado, Num_Centro_Directivo,Combustible)
VALUES
(1, 000201, 1),
(3, 000202, 0);


