-- Script para insertar datos de ejemplo en SGTareas
-- Ejecutar después de CrearBaseDatos.sql

USE SGTareas;
GO

-- Insertar usuarios de ejemplo
INSERT INTO Usuarios (Nombre, Correo, Rol, IdRol) VALUES 
('Juan Pérez', 'juan.perez@empresa.com', 'Usuario', 2),
('María García', 'maria.garcia@empresa.com', 'Usuario', 2),
('Carlos López', 'carlos.lopez@empresa.com', 'Administrador', 1),
('Ana Martínez', 'ana.martinez@empresa.com', 'Usuario', 2),
('Luis Rodríguez', 'luis.rodriguez@empresa.com', 'Usuario', 2);

-- Insertar proyectos de ejemplo
INSERT INTO Proyectos (Nombre, Descripcion, IdCreador) VALUES 
('Desarrollo Web Corporativo', 'Proyecto para desarrollar el sitio web principal de la empresa', 3),
('Sistema de Inventario', 'Implementación de sistema para control de inventarios', 3),
('Campaña Marketing Digital', 'Estrategia de marketing digital para Q1 2024', 1),
('Migración Base de Datos', 'Migración de base de datos legacy al nuevo sistema', 3);

-- Insertar tareas de ejemplo
INSERT INTO Tareas (Titulo, Descripcion, Estado, FechaLimite, Prioridad, IdResponsable, IdProyecto, IdCreador) VALUES 
-- Proyecto Desarrollo Web
('Diseñar mockups de la página principal', 'Crear diseños visuales para la landing page', 'finalizada', '2024-01-15', 'Alta', 2, 1, 3),
('Implementar sistema de login', 'Desarrollar autenticación de usuarios', 'en progreso', '2024-01-25', 'Alta', 4, 1, 3),
('Crear base de datos de productos', 'Diseñar y crear tablas para catálogo', 'pendiente', '2024-01-30', 'Media', 5, 1, 3),
('Optimizar rendimiento del sitio', 'Mejorar velocidad de carga', 'pendiente', '2024-02-05', 'Media', 2, 1, 3),

-- Proyecto Sistema de Inventario
('Análisis de requerimientos', 'Documentar necesidades del sistema', 'finalizada', '2024-01-10', 'Alta', 4, 2, 3),
('Diseño de arquitectura', 'Definir estructura del sistema', 'en progreso', '2024-01-20', 'Alta', 5, 2, 3),
('Desarrollo módulo de reportes', 'Crear reportes de inventario', 'pendiente', '2024-02-01', 'Media', 2, 2, 3),

-- Proyecto Marketing Digital
('Investigación de mercado', 'Análisis de competencia y target', 'en progreso', '2024-01-18', 'Alta', 2, 3, 1),
('Crear contenido para redes sociales', 'Desarrollar posts para enero', 'pendiente', '2024-01-22', 'Media', 4, 3, 1),
('Configurar Google Analytics', 'Implementar tracking en sitio web', 'pendiente', '2024-01-28', 'Baja', 5, 3, 1),

-- Proyecto Migración BD
('Backup de datos actuales', 'Respaldar información existente', 'finalizada', '2024-01-12', 'Alta', 5, 4, 3),
('Configurar nuevo servidor', 'Instalar y configurar SQL Server', 'en progreso', '2024-01-26', 'Alta', 5, 4, 3),
('Migrar datos de usuarios', 'Transferir información de usuarios', 'pendiente', '2024-02-02', 'Alta', 4, 4, 3),

-- Tareas sin proyecto asignado
('Actualizar documentación técnica', 'Revisar y actualizar manuales', 'pendiente', '2024-01-31', 'Baja', 2, NULL, 3),
('Capacitación equipo desarrollo', 'Sesión sobre nuevas tecnologías', 'pendiente', '2024-02-10', 'Media', 4, NULL, 1);

-- Insertar asignaciones adicionales (colaboradores)
INSERT INTO Asignaciones (IdUsuario, IdTarea, TipoAsignacion) VALUES 
(2, 2, 'Colaborador'), -- María colabora en sistema de login
(4, 1, 'Observador'),  -- Ana observa el diseño de mockups
(5, 6, 'Colaborador'), -- Luis colabora en diseño de arquitectura
(2, 8, 'Colaborador'); -- María colabora en investigación de mercado

-- Insertar registros de seguimiento de ejemplo
INSERT INTO Seguimiento (IdTarea, IdUsuario, EstadoAnterior, EstadoNuevo, Comentarios, TipoCambio) VALUES 
-- Seguimiento para tarea 1 (Diseñar mockups)
(1, 3, NULL, 'pendiente', 'Tarea asignada a María García', 'Creación'),
(1, 2, 'pendiente', 'en progreso', 'Iniciando trabajo en los mockups', 'Estado'),
(1, 2, 'en progreso', 'finalizada', 'Mockups completados y aprobados', 'Estado'),

-- Seguimiento para tarea 2 (Sistema de login)
(2, 3, NULL, 'pendiente', 'Tarea asignada a Ana Martínez', 'Creación'),
(2, 4, 'pendiente', 'en progreso', 'Comenzando desarrollo del login', 'Estado'),

-- Seguimiento para tarea 5 (Análisis de requerimientos)
(5, 3, NULL, 'pendiente', 'Tarea asignada para análisis', 'Creación'),
(5, 4, 'pendiente', 'en progreso', 'Iniciando reuniones con stakeholders', 'Estado'),
(5, 4, 'en progreso', 'finalizada', 'Documento de requerimientos completado', 'Estado'),

-- Seguimiento para tarea 8 (Investigación de mercado)
(8, 1, NULL, 'pendiente', 'Tarea creada para campaña de marketing', 'Creación'),
(8, 2, 'pendiente', 'en progreso', 'Comenzando análisis de competencia', 'Estado'),

-- Seguimiento para tarea 10 (Backup de datos)
(10, 3, NULL, 'pendiente', 'Tarea crítica para migración', 'Creación'),
(10, 5, 'pendiente', 'en progreso', 'Iniciando proceso de backup', 'Estado'),
(10, 5, 'en progreso', 'finalizada', 'Backup completado exitosamente', 'Estado');

-- Verificar datos insertados
SELECT 'Usuarios creados:' AS Resumen, COUNT(*) AS Cantidad FROM Usuarios
UNION ALL
SELECT 'Proyectos creados:', COUNT(*) FROM Proyectos
UNION ALL
SELECT 'Tareas creadas:', COUNT(*) FROM Tareas
UNION ALL
SELECT 'Asignaciones creadas:', COUNT(*) FROM Asignaciones
UNION ALL
SELECT 'Registros de seguimiento:', COUNT(*) FROM Seguimiento;

-- Mostrar resumen por estado de tareas
SELECT 
    Estado,
    COUNT(*) AS CantidadTareas,
    CAST(COUNT(*) * 100.0 / (SELECT COUNT(*) FROM Tareas) AS DECIMAL(5,2)) AS Porcentaje
FROM Tareas
GROUP BY Estado
ORDER BY CantidadTareas DESC;

PRINT 'Datos de ejemplo insertados exitosamente en SGTareas.';