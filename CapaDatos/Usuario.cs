using System;
using System.Collections.Generic;

namespace SGTareas.CapaDatos
{
    public class Usuario
    {
        // Atributos
        public int IdUsuario { get; set; }
        public string Nombre { get; set; }
        public string Correo { get; set; }
        public string Rol { get; set; } // ejemplo: administrador, colaborador

        // Constructor por defecto
        public Usuario()
        {
        }

        // Constructor con parámetros
        public Usuario(int idUsuario, string nombre, string correo, string rol)
        {
            IdUsuario = idUsuario;
            Nombre = nombre;
            Correo = correo;
            Rol = rol;
        }

        // Métodos
        public Tarea CrearTarea(string titulo, string descripcion, DateTime fechaLimite)
        {
            // Crea una nueva tarea
            Tarea nuevaTarea = new Tarea
            {
                Titulo = titulo,
                Descripcion = descripcion,
                Estado = "pendiente",
                FechaCreacion = DateTime.Now,
                FechaLimite = fechaLimite,
                Responsable = this
            };
            return nuevaTarea;
        }

        public void AsignarTarea(Tarea tarea, Usuario usuario)
        {
            // Asigna una tarea a un usuario
            if (tarea != null && usuario != null)
            {
                tarea.Responsable = usuario;
                
                // Crear registro de asignación
                Asignacion asignacion = new Asignacion
                {
                    Usuario = usuario,
                    Tarea = tarea,
                    FechaAsignacion = DateTime.Now
                };
            }
        }

        public List<Tarea> ConsultarTareas()
        {
            // Muestra las tareas asignadas al usuario
            // Esta implementación será completada con la lógica de base de datos
            List<Tarea> tareasAsignadas = new List<Tarea>();
            return tareasAsignadas;
        }

        // Método para mostrar información del usuario
        public override string ToString()
        {
            return $"Usuario: {Nombre} ({Correo}) - Rol: {Rol}";
        }
    }
}