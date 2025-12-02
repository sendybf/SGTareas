using System;
using System.Collections.Generic;
using System.Linq;
using SGTareas.CapaDatos;

namespace SGTareas.CapaNegocio
{
    public class GestorTareas
    {
        private Sistema sistema;

        public GestorTareas(Sistema sistema)
        {
            this.sistema = sistema ?? throw new ArgumentNullException(nameof(sistema));
        }

        // Métodos principales de gestión de tareas
        public bool CrearTarea(string titulo, string descripcion, DateTime fechaLimite, int idResponsable, int? idProyecto = null)
        {
            try
            {
                // Validaciones
                if (string.IsNullOrWhiteSpace(titulo))
                    throw new ArgumentException("El título es requerido");

                if (fechaLimite <= DateTime.Now)
                    throw new ArgumentException("La fecha límite debe ser futura");

                var responsable = sistema.BuscarUsuarioPorId(idResponsable);
                if (responsable == null)
                    throw new ArgumentException("El responsable especificado no existe");

                // Crear nueva tarea
                var nuevaTarea = new Tarea
                {
                    IdTarea = GenerarNuevoId(),
                    Titulo = titulo.Trim(),
                    Descripcion = descripcion?.Trim() ?? "",
                    Estado = "pendiente",
                    FechaCreacion = DateTime.Now,
                    FechaLimite = fechaLimite,
                    Responsable = responsable
                };

                sistema.CrearTarea(nuevaTarea);

                // Registrar en seguimiento
                RegistrarSeguimiento(nuevaTarea.IdTarea, idResponsable, null, "pendiente", "Tarea creada");

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear tarea: {ex.Message}");
                return false;
            }
        }

        public bool ActualizarEstadoTarea(int idTarea, string nuevoEstado, int idUsuario, string comentarios = null)
        {
            try
            {
                var tarea = sistema.BuscarTareaPorId(idTarea);
                if (tarea == null)
                    return false;

                if (!EsEstadoValido(nuevoEstado))
                    throw new ArgumentException("Estado no válido");

                var estadoAnterior = tarea.Estado;
                tarea.ActualizarEstado(nuevoEstado);

                // Registrar en seguimiento
                RegistrarSeguimiento(idTarea, idUsuario, estadoAnterior, nuevoEstado, comentarios);

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar estado: {ex.Message}");
                return false;
            }
        }

        public bool AsignarResponsable(int idTarea, int idNuevoResponsable, int idUsuarioQueAsigna)
        {
            try
            {
                var tarea = sistema.BuscarTareaPorId(idTarea);
                if (tarea == null)
                    return false;

                var nuevoResponsable = sistema.BuscarUsuarioPorId(idNuevoResponsable);
                if (nuevoResponsable == null)
                    throw new ArgumentException("El nuevo responsable no existe");

                var responsableAnterior = tarea.Responsable?.Nombre ?? "Sin asignar";
                tarea.AsignarResponsable(nuevoResponsable);

                // Registrar en seguimiento
                RegistrarSeguimiento(idTarea, idUsuarioQueAsigna, responsableAnterior, 
                    nuevoResponsable.Nombre, $"Responsable cambiado a {nuevoResponsable.Nombre}");

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al asignar responsable: {ex.Message}");
                return false;
            }
        }

        public bool ActualizarTarea(int idTarea, string titulo = null, string descripcion = null, DateTime? fechaLimite = null)
        {
            try
            {
                var tarea = sistema.BuscarTareaPorId(idTarea);
                if (tarea == null)
                    return false;

                // Actualizar campos si se proporcionan
                if (!string.IsNullOrWhiteSpace(titulo))
                    tarea.Titulo = titulo.Trim();

                if (descripcion != null)
                    tarea.Descripcion = descripcion.Trim();

                if (fechaLimite.HasValue)
                {
                    if (fechaLimite.Value <= DateTime.Now)
                        throw new ArgumentException("La fecha límite debe ser futura");
                    
                    tarea.FechaLimite = fechaLimite.Value;
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar tarea: {ex.Message}");
                return false;
            }
        }

        public bool EliminarTarea(int idTarea)
        {
            try
            {
                var tarea = sistema.BuscarTareaPorId(idTarea);
                if (tarea == null)
                    return false;

                // Solo permitir eliminar tareas pendientes
                if (tarea.Estado == "en progreso")
                    throw new InvalidOperationException("No se puede eliminar una tarea en progreso");

                sistema.EliminarTarea(idTarea);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar tarea: {ex.Message}");
                return false;
            }
        }

        // Métodos de consulta
        public List<Tarea> ListarTareas()
        {
            return sistema.ListarTareas();
        }

        public List<Tarea> ObtenerTareasPorUsuario(int idUsuario)
        {
            return sistema.ObtenerTareasPorUsuario(idUsuario);
        }

        public List<Tarea> ObtenerTareasPorEstado(string estado)
        {
            return sistema.ObtenerTareasPorEstado(estado);
        }

        public List<Tarea> ObtenerTareasVencidas()
        {
            return sistema.ObtenerTareasVencidas();
        }

        public List<Tarea> ObtenerTareasProximasAVencer(int dias = 3)
        {
            return sistema.ObtenerTareasProximasAVencer(dias);
        }

        public Tarea BuscarTarea(int idTarea)
        {
            return sistema.BuscarTareaPorId(idTarea);
        }

        // Métodos de filtrado avanzado
        public List<Tarea> FiltrarTareas(string estado = null, int? idResponsable = null, 
            DateTime? fechaDesde = null, DateTime? fechaHasta = null, string textoBusqueda = null)
        {
            var tareas = sistema.ListarTareas();

            if (!string.IsNullOrWhiteSpace(estado))
                tareas = tareas.Where(t => t.Estado == estado).ToList();

            if (idResponsable.HasValue)
                tareas = tareas.Where(t => t.Responsable?.IdUsuario == idResponsable.Value).ToList();

            if (fechaDesde.HasValue)
                tareas = tareas.Where(t => t.FechaCreacion >= fechaDesde.Value).ToList();

            if (fechaHasta.HasValue)
                tareas = tareas.Where(t => t.FechaCreacion <= fechaHasta.Value).ToList();

            if (!string.IsNullOrWhiteSpace(textoBusqueda))
            {
                var texto = textoBusqueda.ToLower();
                tareas = tareas.Where(t => 
                    t.Titulo.ToLower().Contains(texto) || 
                    t.Descripcion.ToLower().Contains(texto)).ToList();
            }

            return tareas;
        }

        // Métodos estadísticos
        public Dictionary<string, int> ObtenerEstadisticasPorEstado()
        {
            return sistema.ObtenerEstadisticasPorEstado();
        }

        public Dictionary<string, int> ObtenerEstadisticasPorUsuario()
        {
            return sistema.ObtenerEstadisticasPorUsuario();
        }

        public Dictionary<string, object> ObtenerResumenGeneral()
        {
            var tareas = sistema.ListarTareas();
            var tareasVencidas = ObtenerTareasVencidas();
            var tareasProximas = ObtenerTareasProximasAVencer();

            return new Dictionary<string, object>
            {
                ["TotalTareas"] = tareas.Count,
                ["TareasCompletadas"] = tareas.Count(t => t.Estado == "finalizada"),
                ["TareasEnProgreso"] = tareas.Count(t => t.Estado == "en progreso"),
                ["TareasPendientes"] = tareas.Count(t => t.Estado == "pendiente"),
                ["TareasVencidas"] = tareasVencidas.Count,
                ["TareasProximasAVencer"] = tareasProximas.Count,
                ["PorcentajeCompletado"] = tareas.Count > 0 ? 
                    Math.Round((double)tareas.Count(t => t.Estado == "finalizada") / tareas.Count * 100, 2) : 0
            };
        }

        // Métodos de notificación y alertas
        public List<Tarea> ObtenerTareasQueRequierenAtencion()
        {
            var tareasVencidas = ObtenerTareasVencidas();
            var tareasProximas = ObtenerTareasProximasAVencer();
            
            return tareasVencidas.Union(tareasProximas).ToList();
        }

        public List<string> GenerarAlertas()
        {
            var alertas = new List<string>();
            var tareasVencidas = ObtenerTareasVencidas();
            var tareasProximas = ObtenerTareasProximasAVencer();

            if (tareasVencidas.Any())
                alertas.Add($"Hay {tareasVencidas.Count} tarea(s) vencida(s)");

            if (tareasProximas.Any())
                alertas.Add($"Hay {tareasProximas.Count} tarea(s) próxima(s) a vencer");

            return alertas;
        }

        // Métodos privados de apoyo
        private bool EsEstadoValido(string estado)
        {
            var estadosValidos = new[] { "pendiente", "en progreso", "finalizada" };
            return estadosValidos.Contains(estado);
        }

        private int GenerarNuevoId()
        {
            return sistema.ListaTareas.Count > 0 
                ? sistema.ListaTareas.Max(t => t.IdTarea) + 1 
                : 1;
        }

        private void RegistrarSeguimiento(int idTarea, int idUsuario, string estadoAnterior, 
            string estadoNuevo, string comentarios)
        {
            // En una implementación completa, esto se registraría en la base de datos
            // Por ahora solo lo mostramos en consola para debugging
            Console.WriteLine($"Seguimiento: Tarea {idTarea} - {estadoAnterior} -> {estadoNuevo} por usuario {idUsuario}");
        }

        // Método para obtener detalle completo de una tarea
        public string ObtenerDetalleTarea(int idTarea)
        {
            var tarea = sistema.BuscarTareaPorId(idTarea);
            if (tarea == null)
                return "Tarea no encontrada";

            return tarea.MostrarDetalle();
        }
    }
}