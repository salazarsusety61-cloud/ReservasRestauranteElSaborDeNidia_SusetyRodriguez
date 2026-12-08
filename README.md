# Sistema de reservas – El Sabor de Nidia

## Información académica

- Universidad: Universidad Internacional San Isidro Labrador.
- Carrera: Bachillerato en Ingeniería de Sistemas.
- Curso: ISB-13 Programación II.
- Docente: Heilen Segura Cordero.
- Estudiante: Susety Rodríguez Salazar.
- Modalidad: Individual.
- Año: 2026.

## Descripción del proyecto

El Sabor de Nidia es un sistema de reservas para un restaurante de comida típica costarricense, desarrollado para facilitar la administración de mesas, reservaciones, pedidos, platillos y facturación.

## Tecnologías utilizadas

- C#.
- Windows Forms.
- Visual Studio 2026.
- .NET 10.
- MySQL Server 8.0.46.
- MySQL Workbench 8.0.47.
- MySqlConnector 3.0.0.
- QuestPDF 2026.9.2.
- Git y GitHub.

## Funcionalidades del cliente

- Registro e inicio de sesión.
- Consulta del plano del restaurante.
- Consulta de disponibilidad de mesas.
- Creación, modificación y cancelación de reservas.
- Selección de platillos.
- Consulta de facturas.
- Descarga de facturas en PDF.

## Funcionalidades del administrador

- Administración de reservaciones.
- Administración de platillos.
- Configuración del restaurante.
- Distribución y acomodo de mesas.
- Consulta de pedidos mediante la vista de cocina.
- Gestión de facturas.

## Arquitectura del sistema

El proyecto se organiza mediante una arquitectura en capas:

- **Entidades:** clases que representan los objetos del sistema.
- **Datos:** conexión y consultas a MySQL.
- **Logica:** validaciones y reglas de negocio.
- **Presentacion:** formularios e interfaces gráficas.
- **Reportes:** generación de documentos PDF.

## Base de datos

La base de datos se denomina `restaurante` y contiene nueve tablas:

- usuario
- mesa
- reserva
- categoria_plato
- plato
- detalle_orden
- factura
- factura_detalle
- configuracion

## Requisitos de instalación

- Windows 11.
- Visual Studio 2026.
- SDK de .NET 10.
- MySQL Server.
- MySQL Workbench.

## Instrucciones de instalación y ejecución

1. Clonar o descargar el repositorio.
2. Abrir MySQL Workbench.
3. Ejecutar el archivo `BaseDatos/script_restaurante.sql` en un entorno de prueba.
4. Configurar las credenciales locales de conexión a MySQL.
5. Abrir la solución del proyecto en Visual Studio.
6. Restaurar los paquetes NuGet.
7. Compilar la solución.
8. Presionar F5 para ejecutar el sistema.

## Usuarios de prueba

| Rol | Usuario o correo | Contraseña de prueba |
|---|---|---|
| Administrador | Completar | Completar |
| Cliente 1 | Completar | Completar |
| Cliente 2 | Completar | Completar |

## Pruebas realizadas

Se realizaron 28 casos de prueba:

- Pruebas satisfactorias: 27.
- Pruebas no satisfactorias: 1.
- Porcentaje de cumplimiento de las pruebas: 96,43 %.

La incidencia pendiente corresponde a la generación de facturas en reservas sin platillos.

## Documentación

La documentación del proyecto incluye el manual técnico, manual de usuario, diccionario de datos, diagrama entidad-relación y casos de prueba.

## Repositorio

https://github.com/salazarsusety61-cloud/ReservasRestauranteElSaborDeNidia_SusetyRodriguez

## Autora

Susety Rodríguez Salazar.

Proyecto académico de Programación II, 2026.
