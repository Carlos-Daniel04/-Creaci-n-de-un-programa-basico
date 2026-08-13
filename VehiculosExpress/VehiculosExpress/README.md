// VehiculosExpress

Esto es una app de escritorio en c# con Spectre, la base de datos que utilzamos es SQLite.
Esto es un pequeño proyecto de prueba para la creación de un proyecto de prueba en .NET 8.0 con C# 12.0.
Donde trabajamos con ADO.NET para la conexión a base de datos y la creación de un CRUD básico para la gestión de vehículos.

Este proyecto tiene solo una entidad llamada Vehiculo, que tiene las siguientes propiedades:
- Id: int
- Marca: string
- Modelo: string
- Color: string
- Anio: int

la v1.0.0 de este proyecto es una versión inicial que permite realizar operaciones básicas de CRUD 
(Crear, Leer, Actualizar y Eliminar) sobre la entidad Vehiculo.
donde se pueden agregar, modificar, eliminar y listar vehículos en la base de datos ADO.NET SQLite.

la nueva versión v2.0.0 de este proyecto incluye mejoras en la interfaz de usuario y la adición de nuevas funcionalidades
como la búsqueda de vehículos por marca y modelo, así como la validación de datos antes de realizar operaciones en la base de datos.
en esta nueva vercion se migro la base de datos de ADO.NET SQLite a Entity Framework Core, 
lo que permite una mayor flexibilidad y facilidad de uso en la gestión de datos.

 

