 # Employee Management - SGE

## Que es este proyecto
Este repo contiene el backend del Sistema de Gestion de Empleados. Expone una API REST con CRUD de empleados, busqueda por nombre o ID y paginacion. El front (Angular/IONIC) no viene aqui, pero la API ya tiene CORS para http://localhost:4200.

## Arquitectura usada (en palabras simples)
Se uso una arquitectura por capas tipo Clean Architecture:
- Presentation: API ASP.NET Core, controllers y manejo de respuestas.
- Application: casos de uso (Commands/Queries), DTOs y reglas de orquestacion.
- Domain: entidades y value objects, sin dependencias externas.
- Infrastructure: acceso a datos con EF Core y SQL Server.

La idea es que lo de negocio no dependa de la base ni del framework, y sea facil de probar o extender.

## Patrones y decisiones de diseno
- CQRS + Mediator (MediatR): separa consultas y comandos; los controllers solo envian requests.
- Repository: acceso a datos en un solo lugar (IEmployeeRepository).
- Unit of Work: maneja transacciones y SaveChanges en comandos.
- DDD basico: entidades (Employee, Department, JobTitle), value object (Money) y agregado (Employee).
- DTOs: respuesta y entrada separadas para no exponer la entidad tal cual.
- ErrorOr + ApiBaseController: manejo uniforme de errores y validaciones.
- Fluent API de EF Core: mapeos, indices y relaciones en configuraciones.

## Flujo del aplicativo
1. El cliente llama a un endpoint (ej: `GET /api/employee`).
2. El controller arma un Command o Query y lo envia a MediatR.
3. El handler ejecuta la logica y llama al repositorio.
4. El repositorio consulta o modifica la DB con EF Core.
5. Si es comando, el TransactionBehavior abre transaccion y guarda cambios.
6. Se devuelve un DTO o un error estandar.

## Librerias usadas y por que
- ASP.NET Core Web API: base del servidor HTTP y routing.
- MediatR: desacopla controllers de la logica y facilita CQRS.
- ErrorOr: respuesta limpia con exito o errores tipados.
- Entity Framework Core: ORM para hablar con SQL Server sin SQL manual.
- EF Core SqlServer: proveedor para SQL Server.
- Microsoft.AspNetCore.OpenApi: genera el contrato OpenAPI en desarrollo.

## Estructura de carpetas
- `EmployeeManagement.Presentation`: API y controllers.
- `EmployeeManagement.Application`: casos de uso, DTOs, behaviors.
- `EmployeeManagement.Domain`: entidades y value objects.
- `EmployeeManagement.Infrastructure`: EF Core, repositorios y DB context.

## Endpoints principales
- `GET /api/employee`: lista con busqueda y paginacion (`search`, `pageNumber`, `pageSize`).
- `GET /api/employee/{id}`: obtiene un empleado por id.
- `POST /api/employee`: crea empleado.
- `PATCH /api/employee/{id}`: actualiza nombre y salario.
- `DELETE /api/employee/{id}`: elimina empleado.

## Datos y modelo
- Employee: nombre, salario, hiredAt, departmentId, jobTitleId.
- Department y JobTitle existen como tablas y relaciones.
- Salary se guarda como value object (Money) y se persiste en `salary_amount`.

## Configuracion rapida
- La conexion esta en `EmployeeManagement.Presentation/appsettings.json`.
- CORS habilitado para `http://localhost:4200`.
- En desarrollo, la API publica OpenAPI (ver `app.MapOpenApi()`).

## Notas
- No hay autenticacion ni autorizacion configurada, solo `UseAuthorization()` base.
- Department y JobTitle no tienen endpoints propios en este repo (solo se usan en la relacion con Employee).
