# Spec 001: Tickets de soporte

- Estado: borrador
- Depende de: autenticación y gestión de usuarios existente

## 1. Objetivo

Permitir que los usuarios registrados creen y consulten solicitudes de soporte mediante tickets. Los agentes podrán gestionar los tickets que tengan asignados y los administradores podrán supervisar la operación y configurar su gestión.

## 2. Alcance

### Incluye

- Crear un ticket con asunto, descripción y prioridad.
- Consultar el detalle y el estado de un ticket.
- Listar los tickets visibles para el usuario actual.
- Asignar tickets a agentes.
- Cambiar el estado de un ticket durante su atención.
- Añadir respuestas o comentarios a un ticket.
- Registrar fechas de creación, modificación y cierre.
- Aplicar autorización según el rol y los permisos efectivos del usuario.

### No incluye

- Adjuntar archivos.
- Notificaciones por correo electrónico.
- Integración con sistemas externos.
- Acuerdos de nivel de servicio (SLA) y escalado automático.
- Encuestas de satisfacción.
- Base de conocimientos.

## 3. Usuarios y roles

- **Solicitante**: crea tickets y consulta los tickets que ha creado. Puede añadir comentarios mientras el ticket esté abierto o en atención.
- **Agente**: consulta los tickets que tiene asignados, añade comentarios y actualiza su estado. Puede trabajar sobre tickets sin asignar si los permisos efectivos lo permiten.
- **Administrador**: supervisa todos los tickets, asigna tickets a agentes y administra estados, prioridades y permisos.

## 4. Requisitos funcionales

- **RF-1** El sistema debe permitir a un solicitante autenticado crear un ticket con asunto, descripción y prioridad.
- **RF-2** El sistema debe generar un identificador público `UrlId` único para cada ticket.
- **RF-3** El sistema debe crear los tickets en estado inicial pendiente.
- **RF-4** El sistema debe mostrar al solicitante únicamente sus propios tickets, salvo que un permiso efectivo permita consultar otros.
- **RF-5** El sistema debe permitir consultar el detalle de un ticket a los usuarios que tengan permiso sobre él.
- **RF-6** El sistema debe permitir a un agente añadir una respuesta o comentario a un ticket autorizado.
- **RF-7** El sistema debe permitir cambiar el estado de un ticket únicamente mediante las transiciones autorizadas.
- **RF-8** El sistema debe permitir a un administrador asignar un ticket a un agente.
- **RF-9** El sistema debe conservar el historial de comentarios y cambios relevantes del ticket.
- **RF-10** El sistema debe registrar quién creó, modificó, asignó y cerró el ticket.
- **RF-11** El sistema debe impedir que un usuario no autenticado consulte o modifique tickets.
- **RF-12** El sistema debe aplicar permisos de forma acumulativa entre los roles y los permisos directos del usuario, sin reglas de denegación.
- **RF-13** El sistema debe mostrar los tickets mediante listados paginados.
- **RF-14** El sistema debe evitar la creación duplicada de un ticket cuando se reenvía el mismo formulario.

## 5. Requisitos no funcionales

- **RNF-1** Todas las operaciones de base de datos deben ser asíncronas y aceptar cancelación.
- **RNF-2** Los controladores no deben contener lógica de negocio ni acceder directamente al contexto de datos.
- **RNF-3** Las entradas deben validarse en servidor mediante ViewModels y reglas de negocio en servicios.
- **RNF-4** Los formularios de modificación deben usar antiforgery y el patrón Post/Redirect/Get.
- **RNF-5** Las consultas deben seleccionar únicamente los datos necesarios y paginar los listados.
- **RNF-6** Los tickets deben aplicar auditoría y borrado lógico según las reglas del proyecto.
- **RNF-7** Los identificadores internos de base de datos no deben aparecer en URLs, vistas ni campos ocultos.
- **RNF-8** Los mensajes de log no deben contener contraseñas, tokens ni datos personales sensibles.
- **RNF-9** La autorización real debe estar en los endpoints, aunque las vistas oculten botones para usuarios sin permisos.

## 6. Modelo de datos

| Entidad | Campo | Tipo | Reglas |
|---------|-------|------|--------|
| Ticket | Id | int IDENTITY | Clave interna, nunca se expone |
| Ticket | UrlId | ULID / CHAR(26) | Obligatorio, único y público |
| Ticket | Asunto | string | Obligatorio, longitud máxima pendiente de confirmar |
| Ticket | Descripcion | string | Obligatorio |
| Ticket | Prioridad | enum | Valor obligatorio |
| Ticket | Estado | enum | Valor inicial Pendiente |
| Ticket | SolicitanteId | int | Usuario que creó el ticket |
| Ticket | AgenteAsignadoId | int nullable | Agente responsable, opcional inicialmente |
| Ticket | FechaCreacion | DateTime UTC | Auditoría |
| Ticket | FechaModificacion | DateTime UTC nullable | Auditoría |
| Ticket | FechaCierre | DateTime UTC nullable | Se establece al cerrar |
| ComentarioTicket | Id | int IDENTITY | Clave interna |
| ComentarioTicket | TicketId | int | Relación con Ticket |
| ComentarioTicket | AutorId | int | Usuario que escribe el comentario |
| ComentarioTicket | Contenido | string | Obligatorio |
| ComentarioTicket | FechaCreacion | DateTime UTC | Auditoría |

## 7. Interfaces

- `GET /Tickets` → listado paginado de tickets visibles para el usuario actual.
- `GET /Tickets/Create` → formulario de creación.
- `POST /Tickets/Create` → crea un ticket y redirige a su detalle si la validación es correcta.
- `GET /Tickets/Details/{urlId}` → detalle de un ticket autorizado.
- `POST /Tickets/AddComment/{urlId}` → añade un comentario al ticket autorizado.
- `POST /Tickets/ChangeStatus/{urlId}` → cambia el estado con una transición válida.
- `POST /Tickets/Assign/{urlId}` → asigna el ticket a un agente autorizado.

Todas las acciones deberán exigir un permiso específico o declarar explícitamente acceso anónimo cuando corresponda. Ninguna acción de tickets será anónima.

## 8. Criterios de aceptación

- **CA-1** Dado un solicitante autenticado, cuando completa un asunto, una descripción y una prioridad válidos, entonces se crea un ticket en estado Pendiente y se muestra su detalle.
- **CA-2** Dado un usuario no autenticado, cuando intenta acceder al listado de tickets, entonces se le exige autenticación.
- **CA-3** Dado un solicitante, cuando consulta el listado, entonces solo ve los tickets que puede consultar según sus permisos efectivos.
- **CA-4** Dado un agente autorizado, cuando añade un comentario válido, entonces el comentario aparece en el historial con su autor y fecha UTC.
- **CA-5** Dado un agente no autorizado, cuando intenta modificar un ticket, entonces la operación se rechaza y el estado no cambia.
- **CA-6** Dado un administrador autorizado, cuando asigna un ticket a un agente válido, entonces el ticket conserva la asignación y registra el usuario que la realizó.
- **CA-7** Dado un ticket cerrado, cuando un usuario intenta cambiar su estado sin permiso de reapertura, entonces la operación se rechaza.
- **CA-8** Dado un formulario de creación reenviado, cuando la clave de negocio detecta que ya fue procesado, entonces no se crea un ticket duplicado.
- **CA-9** Dado un listado con más registros que el tamaño de página, cuando el usuario navega a otra página, entonces solo se cargan los registros de esa página.

## 9. Casos límite y errores

- El asunto o la descripción vacíos se rechazan con errores de validación.
- Una prioridad o estado desconocidos se rechazan.
- Un `UrlId` inexistente devuelve `NotFound` sin revelar información interna.
- Un usuario sin permiso no puede inferir si un ticket existe mediante la respuesta.
- No se permite asignar un ticket a un usuario que no tenga rol o permiso de agente.
- No se permite comentar un ticket eliminado lógicamente.
- Una transición de estado no permitida devuelve un error de negocio sin excepción técnica.
- La pérdida de concurrencia al actualizar un ticket debe detectarse y comunicarse sin sobrescribir cambios ajenos.

## 10. Preguntas abiertas

- ¿Qué estados exactos tendrá el ticket y qué transiciones estarán permitidas?
- ¿Qué prioridades existirán y cuál será la prioridad predeterminada?
- ¿Cuáles serán las longitudes máximas de asunto, descripción y comentario?
- ¿Un agente podrá tomar tickets sin asignar o solo trabajar con tickets asignados explícitamente?
- ¿Qué permisos concretos compondrán el catálogo `Tickets.*`?
- ¿Los solicitantes podrán reabrir tickets cerrados o solo solicitar reapertura mediante un nuevo comentario?
- ¿Debe existir un número de ticket legible para usuarios además del `UrlId`?
- ¿Qué estrategia de concurrencia se usará al modificar simultáneamente un ticket?
- ¿Se incorporarán adjuntos o notificaciones en una spec posterior?
