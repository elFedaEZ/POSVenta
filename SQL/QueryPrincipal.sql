CREATE DATABASE DB_pos
go
USE DB_pos
go

CREATE TABLE productos (
	IDprod bigint NOT NULL PRIMARY KEY,
	nombreProd VARCHAR(250) NOT NULL,
	cantProd int NOT NULL,
	precioCosto int
)
go

CREATE TABLE RegistroCompra (
	IDcompra bigint NOT NULL PRIMARY KEY IDENTITY(1,1),
	FechaCompra DATETIME,
	MetPago VARCHAR(50)
)
go

CREATE TABLE DetalleVenta (
	IDdetalle int PRIMARY KEY IDENTITY(1,1),
	IDcompra bigint,
	IDprod bigint,
	Cantidad int,
	Subtotal Decimal,
	MetPago VARCHAR(50),
	FOREIGN KEY (IDprod) REFERENCES productos(IDprod),
	FOREIGN KEY (IDcompra) REFERENCES RegistroCompra(IDcompra)
)
go

CREATE TABLE HorariosAyC (
	HoraApert VARCHAR(5),
	HoraCierre VARCHAR(5)
)
go

SELECT * FROM DetalleVenta

SELECT * FROM productos

go

SELECT 
                        P.IDprod AS 'Código',
                        P.nombreProd AS 'Producto',
                        D.Cantidad,
                        D.Subtotal
                    FROM DetalleVenta D
                    INNER JOIN Productos P ON D.IDprod = P.IDprod
                    WHERE D.IDCompra = 1

SELECT IDCompra AS 'Codigo de Compra', FechaCompra AS 'Fecha de compra' FROM RegistroCompra

ALTER TABLE productos
ALTER COLUMN cantProd int NOT NULL
go

SELECT * FROM productos