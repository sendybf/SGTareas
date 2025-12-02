using System;
using System.Collections.Generic;
using System.Linq;
using SGTareas.CapaDatos;

namespace SGTareas.CapaNegocio
{
    public class GestorProyectos
    {
        private Sistema sistema;
        private List<Proyecto> listaProyectos;

        public GestorProyectos(Sistema sistema)
        {
            this.sistema = sistema ?? throw new ArgumentNullException(nameof(sistema));
            this.listaProyectos = new List<Proyecto>();
        }

        // Métodos principales de gestión de proyectos
        public bool CrearProyecto(string nombre, string descripcion, int idCreador)
        {
            try
            {
                // Validaciones
                if (string.IsNullOrWhiteSpace(nombre))
                    throw new ArgumentException("El nombre del proyecto es requerido");

                var creador = sistema.BuscarUsuarioPorId(idCreador);
                if (creador == null)
                    throw new ArgumentException("El creador especificado no existe");

                if (listaProyectos.Any(p => p.Nombre.Equals(nombre.Trim(), StringComparison.OrdinalIgnoreCase)))
                    throw new InvalidOperationException("Ya existe un proyecto con este nombre");

                // Crear nuevo proyecto
                var nuevoProyecto = new Proyecto
                {
                    IdProyecto = GenerarNuevoId(),
                    Nombre = nombre.Trim(),
                    Descripcion = descripcion?.Trim() ?? ""
                };

                listaProyectos.Add(nuevoProyecto);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear proyecto: {ex.Message}");
                return false;
            }
        }

        public bool ActualizarProyecto(int idProyecto, string nombre = null, string descripcion = null)
        {
            try
            {
                var proyecto = BuscarProyecto(idProyecto);
                if (proyecto == null)
                    return false;

                // Actualizar campos si se proporcionan
                if (!string.IsNullOrWhiteSpace(nombre))
                {
                    // Verificar que no exista otro proyecto con el mismo nombre
                    if (listaProyectos.Any(p => p.IdProyecto != idProyecto && 
                        p.Nombre.Equals(nombre.Trim(), StringComparison.OrdinalIgnoreCase)))
                        throw new InvalidOperationException("Ya existe otro proyecto con este nombre");

                    proyecto.Nombre = nombre.Trim();
                }

                if (descripcion != null)
                    proyecto.Descripcion = descripcion.Trim();

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar proyecto: {ex.Message}");
                return false;
            }
        }

        public bool EliminarProyecto(int idProyecto)
        {
            try
            {
                var proyecto = BuscarProyecto(idProyecto);
                if (proyecto == null)
                    return false;

                // Verificar si el proyecto tiene tareas asociadas
                if (proyecto.ListaTareas.Any())
                {
                    var tareasActivas = proyecto.ListaTareas.Where(t => t.Estado != "finalizada").ToList();
                    if (tareasActivas.Any())
                        throw new InvalidOperationException("No se puede eliminar un proyecto con tareas activas");
                }

                listaProyectos.Remove(proyecto);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar proyecto: {ex.Message}");
                return false;
            }
        }

        // Métodos de gestión de tareas en proyectos
        public bool AgregarTareaAProyecto(int idProyecto, Tarea tarea)
        {
            try
            {
                var proyecto = BuscarProyecto(idProyecto);
                if (proyecto == null)
                    return false;

                if (tarea == null)
                    throw new ArgumentNullException(nameof(tarea));

                proyecto.AgregarTarea(tarea);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al agregar tarea al proyecto: {ex.Message}");
                return false;
            }
        }

        public bool RemoverTareaDeProyecto(int idProyecto, int idTarea)
        {
            try
            {
                var proyecto = BuscarProyecto(idProyecto);
                if (proyecto == null)
                    return false;

                var tarea = proyecto.ListaTareas.FirstOrDefault(t => t.IdTarea == idTarea);
                if (tarea == null)
                    return false;

                proyecto.ListaTareas.Remove(tarea);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al remover tarea del proyecto: {ex.Message}");
                return false;
            }
        }

        // Métodos de consulta
        public List<Proyecto> ListarProyectos()
        {
            return listaProyectos.ToList();
        }

        public Proyecto BuscarProyecto(int idProyecto)
        {
            return listaProyectos.FirstOrDefault(p => p.IdProyecto == idProyecto);
        }

        public Proyecto BuscarProyectoPorNombre(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                return null;

            return listaProyectos.FirstOrDefault(p => 
                p.Nombre.Equals(nombre.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        public List<Tarea> ObtenerTareasDeProyecto(int idProyecto)
        {
            var proyecto = BuscarProyecto(idProyecto);
            return proyecto?.ListarTareas() ?? new List<Tarea>();
        }

        public List<Tarea> ObtenerTareasDeProyectoPorEstado(int idProyecto, string estado)
        {
            var proyecto = BuscarProyecto(idProyecto);
            if (proyecto == null)
                return new List<Tarea>();

            return proyecto.ListaTareas.Where(t => t.Estado == estado).ToList();
        }

        // Métodos estadísticos y de progreso
        public double ObtenerProgresoProyecto(int idProyecto)
        {
            var proyecto = BuscarProyecto(idProyecto);
            return proyecto?.CalcularProgreso() ?? 0;
        }

        public Dictionary<string, object> ObtenerEstadisticasProyecto(int idProyecto)
        {
            var proyecto = BuscarProyecto(idProyecto);
            if (proyecto == null)
                return new Dictionary<string, object>();

            var tareas = proyecto.ListaTareas;
            var tareasCompletadas = tareas.Count(t => t.Estado == "finalizada");
            var tareasEnProgreso = tareas.Count(t => t.Estado == "en progreso");
            var tareasPendientes = tareas.Count(t => t.Estado == "pendiente");

            return new Dictionary<string, object>
            {
                ["NombreProyecto"] = proyecto.Nombre,
                ["TotalTareas"] = tareas.Count,
                ["TareasCompletadas"] = tareasCompletadas,
                ["TareasEnProgreso"] = tareasEnProgreso,
                ["TareasPendientes"] = tareasPendientes,
                ["ProgresoProyecto"] = proyecto.CalcularProgreso(),
                ["TareasVencidas"] = tareas.Count(t => t.EstaVencida && t.Estado != "finalizada")
            };
        }

        public Dictionary<string, object> ObtenerResumenGeneral()
        {
            var proyectos = listaProyectos;
            var totalTareas = proyectos.SelectMany(p => p.ListaTareas).Count();
            var tareasCompletadas = proyectos.SelectMany(p => p.ListaTareas).Count(t => t.Estado == "finalizada");

            return new Dictionary<string, object>
            {
                ["TotalProyectos"] = proyectos.Count,
                ["ProyectosActivos"] = proyectos.Count(p => p.ListaTareas.Any(t => t.Estado != "finalizada")),
                ["ProyectosCompletados"] = proyectos.Count(p => p.ListaTareas.All(t => t.Estado == "finalizada") && p.ListaTareas.Any()),
                ["TotalTareasEnProyectos"] = totalTareas,
                ["TareasCompletadasEnProyectos"] = tareasCompletadas,
                ["ProgresoGeneralProyectos"] = totalTareas > 0 ? Math.Round((double)tareasCompletadas / totalTareas * 100, 2) : 0
            };
        }

        // Métodos de filtrado y búsqueda
        public List<Proyecto> FiltrarProyectos(string textoBusqueda = null, bool? soloActivos = null)
        {
            var proyectos = listaProyectos.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(textoBusqueda))
            {
                var texto = textoBusqueda.ToLower();
                proyectos = proyectos.Where(p => 
                    p.Nombre.ToLower().Contains(texto) || 
                    p.Descripcion.ToLower().Contains(texto));
            }

            if (soloActivos.HasValue && soloActivos.Value)
            {
                proyectos = proyectos.Where(p => p.ListaTareas.Any(t => t.Estado != "finalizada"));
            }

            return proyectos.ToList();
        }

        public List<Proyecto> ObtenerProyectosConTareasVencidas()
        {
            return listaProyectos.Where(p => 
                p.ListaTareas.Any(t => t.EstaVencida && t.Estado != "finalizada")).ToList();
        }

        public List<Proyecto> ObtenerProyectosConTareasProximasAVencer(int dias = 3)
        {
            var fechaLimite = DateTime.Now.AddDays(dias);
            return listaProyectos.Where(p => 
                p.ListaTareas.Any(t => t.FechaLimite <= fechaLimite && t.Estado != "finalizada")).ToList();
        }

        // Métodos de reportes
        public string GenerarReporteProyecto(int idProyecto)
        {
            var proyecto = BuscarProyecto(idProyecto);
            if (proyecto == null)
                return "Proyecto no encontrado";

            var estadisticas = ObtenerEstadisticasProyecto(idProyecto);
            
            return $"=== REPORTE DEL PROYECTO ===\n" +
                   $"Nombre: {proyecto.Nombre}\n" +
                   $"Descripción: {proyecto.Descripcion}\n" +
                   $"Total de tareas: {estadisticas["TotalTareas"]}\n" +
                   $"Completadas: {estadisticas["TareasCompletadas"]}\n" +
                   $"En progreso: {estadisticas["TareasEnProgreso"]}\n" +
                   $"Pendientes: {estadisticas["TareasPendientes"]}\n" +
                   $"Vencidas: {estadisticas["TareasVencidas"]}\n" +
                   $"Progreso: {estadisticas["ProgresoProyecto"]:F1}%\n" +
                   $"=========================";
        }

        // Métodos privados de apoyo
        private int GenerarNuevoId()
        {
            return listaProyectos.Count > 0 
                ? listaProyectos.Max(p => p.IdProyecto) + 1 
                : 1;
        }

        // Método para sincronizar tareas del sistema con proyectos
        public void SincronizarTareasConSistema()
        {
            var todasLasTareas = sistema.ListarTareas();
            
            foreach (var proyecto in listaProyectos)
            {
                // Limpiar lista actual
                proyecto.ListaTareas.Clear();
                
                // Agregar tareas que pertenecen a este proyecto
                // (En una implementación real, las tareas tendrían un IdProyecto)
                // Por ahora, esto es conceptual
            }
        }
    }
}