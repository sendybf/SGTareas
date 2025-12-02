# Sistema de Gestión de Tareas (SGTareas)

## Descripción del Proyecto
Sistema web desarrollado en C# para la gestión eficiente de tareas en equipos de trabajo, implementando una arquitectura de 3 capas y programación orientada a objetos.

## Arquitectura del Sistema

### Capas del Sistema
- **Capa de Presentación**: Interfaz web con el usuario
- **Capa de Negocio**: Lógica principal del sistema
- **Capa de Datos**: Conexión y manipulación de la base de datos

### Entidades Principales
- **Usuario**: Miembros del equipo que crean, asignan o gestionan tareas
- **Tarea**: Actividades que deben completarse
- **Proyecto**: Agrupación opcional de tareas relacionadas
- **Asignación**: Relación entre usuarios y tareas
- **Seguimiento**: Historial de cambios y actualizaciones
- **Roles**: Definición de permisos y accesos

## Funcionalidades MVP
1. **Crear Tarea**: Registro de nuevas tareas con descripción y fecha límite
2. **Asignar Responsable**: Asignación de usuarios como responsables
3. **Actualizar Estado**: Cambio de estado (pendiente → en progreso → finalizada)
4. **Dar Seguimiento**: Listado y filtrado de tareas por estado o responsable

## Tecnologías
- **Backend**: C# con .NET
- **Frontend**: HTML5, CSS3, JavaScript
- **Base de Datos**: SQL Server
- **Servidor Web**: Apache (XAMPP)

## Estructura del Proyecto
```
SGTareas/
├── CapaDatos/          # Modelos y acceso a datos
├── CapaNegocio/        # Lógica de negocio
├── CapaPresentacion/   # Interfaz web
├── Database/           # Scripts SQL
├── Assets/             # Recursos (CSS, JS, imágenes)
└── Documentation/      # Documentación del proyecto
```

## Estado del Desarrollo
🚧 **En Desarrollo** - Implementando arquitectura base del sistema