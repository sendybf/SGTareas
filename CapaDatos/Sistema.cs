using System;
using System.Collections.Generic;
using System.Linq;

namespace SGTareas.CapaDatos
{
    public class Sistema
    {
        // Atributos
        public List<Usuario> ListaUsuarios { get; set; }
        public List<Tarea> ListaTareas { get; set; }

        // Constructor
        public Sistema()
        {
            ListaUsuarios = new List<Usuario>();
            ListaTareas = new List<Tarea>();
        }

        // Métodos para gestión de usuarios
        public void RegistrarUsuario(Usuario usuario)
        {
            if (usuario != null && !ListaUsuarios.Any(u => u.Correo == usuario.Correo))
            {
                ListaUsuarios.Add(usuario);
            }
        }

        public Usuario BuscarUsuarioPorId(int idUsuario)
        {
            return ListaUsuarios.FirstOrDefault(u => u.IdUsuario == idUsuario);
        }

        public Usuario BuscarUsuarioPorCorreo(string correo)
        {
            return ListaUsuarios.FirstOrDefault(u => u.Correo == correo);
        }

        // Métodos para gestión de tareas
        public void CrearTarea(Tarea tarea)
        {
            if (tarea != null)
            {
                // Asignar ID único si no tiene
                if (tarea.IdTarea == 0)
                {
                    tarea.IdTarea = ListaTareas.Count > 0 ? ListaTareas.Max(t => t.IdTarea) + 1 : 1;
                }
                ListaTareas.Add(tarea);
            }
        }

        public List<Tarea> ListarTareas()
        {
            return ListaTareas.ToList();
        }

        public Tarea BuscarTareaPorId(int idTarea)
        {
            return ListaTareas.FirstOrDefault(t => t.IdTarea == idTarea);
        }

        public void EliminarTarea(int idTarea)
        {
            var tarea = BuscarTareaPorId(idTarea);
            if (tarea != null)
            {
                ListaTareas.Remove(tarea);
            }
        }

        // Métodos de consulta y filtrado
        public List<Tarea> ObtenerTareasPorUsuario(int idUsuario)
        {
            return ListaTareas.Where(t => t.Responsable?.IdUsuario == idUsuario).ToList();
        }

        public List<Tarea> ObtenerTareasPorEstado(string estado)
        {
            return ListaTareas.Where(t => t.Estado == estado).ToList();
        }

        public List<Tarea> ObtenerTareasVencidas()
        {
            return ListaTareas.Where(t => t.EstaVencida).ToList();
        }

        public List<Tarea> ObtenerTareasProximasAVencer(int dias = 3)
        {
            DateTime fechaLimite = DateTime.Now.AddDays(dias);
            return ListaTareas.Where(t => t.FechaLimite <= fechaLimite && t.Estado != "finalizada").ToList();
        }

        // Métodos estadísticos
        public Dictionary<string, int> ObtenerEstadisticasPorEstado()
        {
            return new Dictionary<string, int>
            {
                ["pendiente"] = ListaTareas.Count(t => t.Estado == "pendiente"),
                ["en progreso"] = ListaTareas.Count(t => t.Estado == "en progreso"),
                ["finalizada"] = ListaTareas.Count(t => t.Estado == "finalizada")
            };
        }

        public Dictionary<string, int> ObtenerEstadisticasPorUsuario()
        {
            return ListaTareas
                .Where(t => t.Responsable != null)
                .GroupBy(t => t.Responsable.Nombre)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        // Métodos de validación
        public bool ValidarCredenciales(string correo, string password)
        {
            // Implementación básica - en producción usar hash de contraseñas
            var usuario = BuscarUsuarioPorCorreo(correo);
            return usuario != null;
        }

        // Propiedades calculadas
        public int TotalUsuarios => ListaUsuarios.Count;
        public int TotalTareas => ListaTareas.Count;
        public int TareasCompletadas => ListaTareas.Count(t => t.Estado == "finalizada");
        public double PorcentajeCompletado => TotalTareas > 0 ? (double)TareasCompletadas / TotalTareas * 100 : 0;

        // Método para obtener resumen del sistema
        public string ObtenerResumenSistema()
        {
            var estadisticas = ObtenerEstadisticasPorEstado();
            return $"Sistema SGTareas - Resumen:\n" +
                   $"Usuarios registrados: {TotalUsuarios}\n" +
                   $"Total de tareas: {TotalTareas}\n" +
                   $"Pendientes: {estadisticas["pendiente"]}\n" +
                   $"En progreso: {estadisticas["en progreso"]}\n" +
                   $"Finalizadas: {estadisticas["finalizada"]}\n" +
                   $"Progreso general: {PorcentajeCompletado:F1}%";
        }
    }
}