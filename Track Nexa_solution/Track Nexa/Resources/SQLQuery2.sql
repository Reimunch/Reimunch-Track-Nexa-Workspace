Create table Clientes (
	ClienteID INT PRIMARY KEY,
	Correo_cliente VARCHAR(100) UNIQUE NOT NULL,
	Nombre_completo VARCHAR(100) NOT NULL,
	Rut VARCHAR(12) UNIQUE NOT NULL,
	Telefono VARCHAR(15)
);
Select * from Clientes;
Insert into Clientes (ClienteID, Correo_cliente, Nombre_completo, Rut, Telefono) 
values
(1, 'Constanza.Peñaloza@correoaiep.cl', 'Constanza Peñaloza', '12345678-9', '+56998760719'),
(2, 'Eduardo.Navarro@correoaiep.cl', 'Eduardo Navarro', '98765432-1', '+56987654321'),
(3, 'Valentina.Rojas@correoaiep.cl', 'Valentina Rojas', '11223344-5', '+56912345678');