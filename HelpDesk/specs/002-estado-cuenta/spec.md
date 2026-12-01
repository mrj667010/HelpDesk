# Spec 002: Estado de cuenta y perfil

- Estado: borrador
- Depende de: autenticación y gestión de usuarios existente

## 1. Objetivo

Permitir que cada usuario consulte el estado de su propia cuenta y gestione una foto de perfil. La página mostrará la información básica de Identity, el tipo de cuenta determinado por sus roles y los permisos representados actualmente por esos roles.

## 2. Alcance

### Incluye

- Consultar el correo electrónico de la cuenta.
- Consultar la fecha de creación de la cuenta.
- Consultar el tipo de cuenta a partir de los roles de Identity.
- Consultar los roles y permisos disponibles para el usuario.
- Mostrar la foto de perfil actual o un avatar predeterminado.
- Subir una nueva foto de perfil.
- Sustituir de forma segura la foto anterior.
- Permitir que cada usuario consulte y modifique únicamente su propio perfil.
- Mostrar en la página de Inicio una vista previa de la foto de perfil del usuario autenticado.
- Ofrecer desde Inicio un botón Sorpresa que abre el vídeo configurado en una pestaña nueva.

### No incluye

- Consultar o modificar el perfil de otros usuarios.
- Catálogo de permisos independiente de los roles de Identity.
- Edición del correo electrónico o la contraseña desde esta página.
- Recorte, edición o transformación avanzada de imágenes.
- Almacenamiento externo de imágenes.
- Moderación de imágenes.
- Reproducción embebida del vídeo dentro de la aplicación.

## 3. Usuarios y roles

- **Cualquier usuario autenticado**: puede consultar su estado de cuenta y cambiar su foto de perfil.
- **Administrador**: no obtiene acceso adicional en esta página; la regla de acceso sigue siendo el perfil del usuario autenticado.

## 4. Requisitos funcionales

- **RF-1** El sistema debe ofrecer una página de estado de cuenta accesible solo a usuarios autenticados.
- **RF-2** El sistema debe mostrar el correo electrónico asociado a la cuenta.
- **RF-3** El sistema debe mostrar la fecha de creación de la cuenta en formato local, conservando el valor en UTC.
- **RF-4** El sistema debe mostrar el tipo de cuenta según los roles actuales del usuario.
- **RF-5** El sistema debe mostrar los roles del usuario como sus permisos actuales mientras no exista un catálogo de permisos propio.
- **RF-6** El sistema debe mostrar un avatar predeterminado cuando el usuario no tenga foto.
- **RF-7** El sistema debe permitir subir una imagen de perfil mediante un formulario protegido contra CSRF.
- **RF-8** El sistema debe aceptar únicamente formatos de imagen permitidos y limitar el tamaño máximo del archivo.
- **RF-9** El sistema debe generar un nombre de archivo aleatorio y no usar directamente el nombre proporcionado por el usuario.
- **RF-10** El sistema debe guardar en la base de datos únicamente la ruta relativa de la imagen.
- **RF-11** El sistema debe eliminar la foto anterior después de guardar correctamente la nueva.
- **RF-12** El sistema debe impedir que un usuario consulte o modifique la información de otro usuario mediante parámetros manipulables.
- **RF-13** El sistema debe mostrar en la página de Inicio una vista previa de la foto de perfil del usuario autenticado.
- **RF-14** El sistema debe ofrecer desde la página de Inicio un botón Sorpresa que abre el vídeo configurado en una pestaña nueva.

## 5. Requisitos no funcionales

- **RNF-1** La ruta de la foto debe estar dentro de una carpeta pública controlada de `wwwroot`.
- **RNF-2** La validación de tamaño, extensión y contenido debe ejecutarse en servidor.
- **RNF-3** Las imágenes deben almacenarse con nombres aleatorios y extensiones normalizadas.
- **RNF-4** La página debe usar un ViewModel y no exponer directamente la entidad de Identity a la vista.
- **RNF-5** La operación de actualización debe seguir Post/Redirect/Get.
- **RNF-6** Los errores de validación deben mostrarse sin revelar rutas internas del servidor.
- **RNF-7** La aplicación no debe registrar el contenido de la imagen ni datos sensibles de la cuenta.
- **RNF-8** La eliminación de la imagen anterior no debe eliminar archivos fuera de la carpeta de perfiles.

## 6. Modelo de datos

| Entidad | Campo | Tipo | Reglas |
|---------|-------|------|--------|
| ApplicationUser | CreatedAtUtc | DateTimeOffset | Obligatorio, UTC, se establece al crear la cuenta |
| ApplicationUser | ProfileImagePath | string nullable | Ruta relativa dentro de la carpeta de perfiles |

## 7. Interfaces

- `GET /Account/Profile` → muestra el estado de cuenta y la foto actual.
- `POST /Account/Profile` → valida y guarda una nueva foto de perfil.

Ambas acciones requieren autenticación. La página no acepta un identificador de usuario en la URL para determinar el perfil consultado.

## 8. Criterios de aceptación

- **CA-1** Dado un usuario autenticado, cuando accede a `/Account/Profile`, entonces ve su correo, fecha de creación, tipo de cuenta, roles y foto actual o avatar predeterminado.
- **CA-2** Dado un usuario no autenticado, cuando accede a la página, entonces se le redirige al inicio de sesión.
- **CA-3** Dado un usuario autenticado, cuando sube una imagen válida, entonces la imagen se guarda con un nombre generado por el servidor y aparece en su perfil.
- **CA-4** Dado un archivo con extensión o contenido no permitido, cuando se intenta subir, entonces la operación se rechaza y se muestra un error de validación.
- **CA-5** Dado un archivo que supera el límite configurado, cuando se intenta subir, entonces la operación se rechaza sin guardar el archivo.
- **CA-6** Dado un usuario con una foto existente, cuando sube otra válida, entonces la nueva ruta queda asociada y la imagen anterior se elimina solo si está dentro de la carpeta controlada.
- **CA-7** Dado un formulario sin token antiforgery válido, cuando se envía, entonces la operación se rechaza.
- **CA-8** Dado un usuario autenticado, cuando manipula cualquier identificador de usuario en la petición, entonces no puede acceder a los datos de otra cuenta.
- **CA-9** Dado un usuario autenticado, cuando accede a la página de Inicio, entonces ve una vista previa de su foto de perfil si la tiene configurada.
- **CA-10** Dado un usuario autenticado, cuando hace clic en el botón Sorpresa, entonces se abre el vídeo configurado en una pestaña nueva.

## 9. Casos límite y errores

- El usuario no tiene foto de perfil.
- El archivo tiene una extensión válida pero un contenido que no corresponde a una imagen.
- El archivo supera el tamaño máximo.
- La carpeta de perfiles no existe y debe crearse de forma segura.
- La imagen anterior ya no existe en el almacenamiento.
- La ruta almacenada apunta fuera de la carpeta de perfiles y no debe eliminarse.
- Dos peticiones de actualización llegan casi simultáneamente.
- El almacenamiento no permite escribir el archivo; no debe quedar una ruta inválida en la base de datos.

## 10. Preguntas abiertas

- ¿Qué tamaño máximo debe permitirse para una foto de perfil?
- ¿Qué formatos se aceptarán inicialmente: JPG, PNG y WebP?
- ¿El tipo de cuenta debe ser un texto derivado del rol principal o una lista de roles?
- ¿Debe mostrarse una descripción amigable para cada rol?
- ¿Debe permitirse eliminar la foto y volver al avatar predeterminado?
- ¿Se requiere una imagen predeterminada personalizada del proyecto?
