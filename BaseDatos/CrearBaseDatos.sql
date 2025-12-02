-- Script para crear la base de datos SGTareas
-- Sistema de Gestión de Tareas

-- Crear la base de datos
CREATE DATABASE SGTareas;
GO

-- Usar la base de datos
USE SGTareas;
GO

-- Tabla Roles (opcional pero útil para permisos)
CREATE TABLE Roles (
    IdRol INT PRIMARY KEY IDENTITY(1,1),
    NombreRol NVARCHAR(50) NOT NULL UNIQUE,
    Descripcion NVARCHAR(200),
    FechaCreacion DATETIME DEFAULT GETDATE()
);

-- Tabla Usuarios
CREATE TABLE Usuarios (
    IdUsuario INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100) NOT NULL,
    Correo NVARCHAR(150) NOT NULL UNIQUE,
    Rol NVARCHAR(50) NOT NULL DEFAULT 'Usuario',
    IdRol INT,
    FechaRegistro DATETIME DEFAULT GETDATE(),
    Activo BIT DEFAULT 1,
    FOREIGN KEY (IdRol) REFERENCES Roles(IdRol)
);

-- Tabla Proyectos
CREATE TABLE Proyectos (
    IdProyecto INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(200) NOT NULL,
    Descripcion NVARCHAR(500),
    FechaCreacion DATETIME DEFAULT GETDATE(),
    FechaFinalizacion DATETIME NULL,
    Estado NVARCHAR(50) DEFAULT 'Activo',
    IdCreador INT,
    FOREIGN KEY (IdCreador) REFERENCES Usuarios(IdUsuario)
);

-- Tabla Tareas
CREATE TABLE Tareas (
    IdTarea INT PRIMARY KEY IDENTITY(1,1),
    Titulo NVARCHAR(200) NOT NULL,
    Descripcion NVARCHAR(1000),
    Estado NVARCHAR(50) DEFAULT 'pendiente',
    FechaCreacion DATETIME DEFAULT GETDATE(),
    FechaLimite DATETIME,
    FechaFinalizacion DATETIME NULL,
    Prioridad NVARCHAR(20) DEFAULT 'Media',
    IdResponsable INT,
    IdProyecto INT,
    IdCreador INT,
    FOREIGN KEY (IdResponsable) REFERENCES Usuarios(IdUsuario),
    FOREIGN KEY (IdProyecto) REFERENCES Proyectos(IdProyecto),
    FOREIGN KEY (IdCreador) REFERENCES Usuarios(IdUsuario)
);

-- Tabla Asignaciones (relación muchos a muchos entre usuarios y tareas)
CREATE TABLE Asignaciones (
    IdAsignacion INT PRIMARY KEY IDENTITY(1,1),
    IdUsuario INT NOT NULL,
    IdTarea INT NOT NULL,
    FechaAsignacion DATETIME DEFAULT GETDATE(),
    TipoAsignacion NVARCHAR(50) DEFAULT 'Responsable', -- Responsable, Colaborador, Observador
    Activa BIT DEFAULT 1,
    FOREIGN KEY (IdUsuario) REFERENCES Usuarios(IdUsuario),
    FOREIGN KEY (IdTarea) REFERENCES Tareas(IdTarea),
    UNIQUE(IdUsuario, IdTarea, TipoAsignacion)
);

-- Tabla Seguimiento (historial de cambios)
CREATE TABLE Seguimiento (
    IdSeguimiento INT PRIMARY KEY IDENTITY(1,1),
    IdTarea INT NOT NULL,
    IdUsuario INT NOT NULL, -- quien realizó el cambio
    EstadoAnterior NVARCHAR(50),
    EstadoNuevo NVARCHAR(50),
    FechaCambio DATETIME DEFAULT GETDATE(),
    Comentarios NVARCHAR(500),
    TipoCambio NVARCHAR(50) DEFAULT 'Estado', -- Estado, Asignación, Descripción, etc.
    FOREIGN KEY (IdTarea) REFERENCES Tareas(IdTarea),
    FOREIGN KEY (IdUsuario) REFERENCES Usuarios(IdUsuario)
);

-- Insertar roles predefinidos
INSERT INTO Roles (NombreRol, Descripcion) VALUES 
('Administrador', 'Acceso completo al sistema'),
('Usuario', 'Usuario estándar con permisos básicos'),
('Invitado', 'Acceso de solo lectura');

-- Insertar usuario administrador por defecto
INSERT INTO Usuarios (Nombre, Correo, Rol, IdRol) VALUES 
('Administrador', 'admin@sgtareas.com', 'Administrador', 1);

-- Crear índices para mejorar rendimiento
CREATE INDEX IX_Tareas_Estado ON Tareas(Estado);
CREATE INDEX IX_Tareas_FechaLimite ON Tareas(FechaLimite);
CREATE INDEX IX_Tareas_IdResponsable ON Tareas(IdResponsable);
CREATE INDEX IX_Seguimiento_IdTarea ON Seguimiento(IdTarea);
CREATE INDEX IX_Seguimiento_FechaCambio ON Seguimiento(FechaCambio);

-- Crear vistas útiles
CREATE VIEW VistaTareasCompleta AS
SELECT 
    t.IdTarea,
    t.Titulo,
    t.Descripcion,
    t.Estado,
    t.FechaCreacion,
    t.FechaLimite,
    t.Prioridad,
    u.Nombre AS Responsable,
    u.Correo AS CorreoResponsable,
    p.Nombre AS Proyecto,
    CASE 
        WHEN t.FechaLimite < GETDATE() AND t.Estado != 'finalizada' THEN 'Vencida'
        WHEN DATEDIFF(day, GETDATE(), t.FechaLimite) <= 3 AND t.Estado != 'finalizada' THEN 'Próxima a vencer'
        ELSE 'Normal'
    END AS EstadoVencimiento
FROM Tareas t
LEFT JOIN Usuarios u ON t.IdResponsable = u.IdUsuario
LEFT JOIN Proyectos p ON t.IdProyecto = p.IdProyecto;

-- Crear procedimientos almacenados básicos
GO
CREATE PROCEDURE sp_CrearTarea
    @Titulo NVARCHAR(200),
    @Descripcion NVARCHAR(1000),
    @FechaLimite DATETIME,
    @IdResponsable INT,
    @IdProyecto INT = NULL,
    @IdCreador INT,
    @Prioridad NVARCHAR(20) = 'Media'
AS
BEGIN
    INSERT INTO Tareas (Titulo, Descripcion, FechaLimite, IdResponsable, IdProyecto, IdCreador, Prioridad)
    VALUES (@Titulo, @Descripcion, @FechaLimite, @IdResponsable, @IdProyecto, @IdCreador, @Prioridad);
    
    DECLARE @IdTarea INT = SCOPE_IDENTITY();
    
    -- Registrar en seguimiento
    INSERT INTO Seguimiento (IdTarea, IdUsuario, EstadoAnterior, EstadoNuevo, Comentarios, TipoCambio)
    VALUES (@IdTarea, @IdCreador, NULL, 'pendiente', 'Tarea creada', 'Creación');
    
    SELECT @IdTarea AS IdTarea;
END;

GO
CREATE PROCEDURE sp_ActualizarEstadoTarea
    @IdTarea INT,
    @NuevoEstado NVARCHAR(50),
    @IdUsuario INT,
    @Comentarios NVARCHAR(500) = NULL
AS
BEGIN
    DECLARE @EstadoAnterior NVARCHAR(50);
    
    -- Obtener estado anterior
    SELECT @EstadoAnterior = Estado FROM Tareas WHERE IdTarea = @IdTarea;
    
    -- Actualizar tarea
    UPDATE Tareas 
    SET Estado = @NuevoEstado,
        FechaFinalizacion = CASE WHEN @NuevoEstado = 'finalizada' THEN GETDATE() ELSE NULL END
    WHERE IdTarea = @IdTarea;
    
    -- Registrar en seguimiento
    INSERT INTO Seguimiento (IdTarea, IdUsuario, EstadoAnterior, EstadoNuevo, Comentarios, TipoCambio)
    VALUES (@IdTarea, @IdUsuario, @EstadoAnterior, @NuevoEstado, @Comentarios, 'Estado');
END;

GO
PRINT 'Base de datos SGTareas creada exitosamente con todas las tablas, índices, vistas y procedimientos.';