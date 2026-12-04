Create table Reportes (
	ReporteID INT IDENTITY(1,1) PRIMARY KEY,
	Servicio_Realizado VARCHAR(100) NOT NULL,
	Monto DECIMAL(10,2) NOT NULL,
	ClienteID INT NOT NULL,
	Forma_de_pago VARCHAR(100) NOT NULL,
	CONSTRAINT FK_Reportes_Clientes
	FOREIGN KEY (ClienteID)
	REFERENCES Clientes(ClienteID)
);
Insert into Reportes (Servicio_Realizado, Monto, ClienteID, Forma_de_pago)
values
('Corte de cabello', 10000, 1, 'Efectivo'),
('Masaje capilar', 7500, 2, 'Tarjeta de crédito'),
('Masaje de cuerpo completo', 40000, 3, 'Transferencia bancaria');
Select * from Reportes;