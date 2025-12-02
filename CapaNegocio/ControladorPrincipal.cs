using System;
using System.Collections.Generic;
using SGTareas.CapaDatos;

namespace SGTareas.CapaNegocio
{
    public class ControladorPrincipal
    {
        // Instancias de los gestores
        private Sistema sistema;
        private GestorUsuarios gestorUsuarios;
        private GestorTareas gestorTareas;
        private GestorProyectos gestorProyectos;

        // Constructor
        public ControladorPrincipal()
        {
            InicializarSistema();
        }

        private void InicializarSistema()
        {
            sistema = new Sistema();
            gestorUsuarios = new GestorUsuarios(sistema);
            gestorTareas = new GestorTareas(sistema);
            gestorProyectos = new GestorProyectos(sistema);

            // Crear usuario administrador por defecto
            CrearUsuarioAdministradorPorDefecto();
        }

        // Propiedades públicas para acceder a los gestores
        public GestorUsuarios Usuarios => gestorUsuarios;
        public GestorTareas Tareas => gestorTareas;
        public GestorProyectos Proyectos => gestorProyectos;
        public Sistema Sistema => sistema;

        // Métodos de operaciones integradas (MVP)
        
        /// <summary>
        /// Función MVP: Crear una nueva tarea
        /// </summary>
        public bool CrearTareaMVP(string titulo, string descripcion, DateTime fechaLimite, 
            string correoResponsable, string nombreProyecto = null)
        {
            try
            {
                // Buscar responsable por correo
                var responsable = gestorUsuarios.BuscarUsuarioPorCorreo(correoResponsable);
                if (responsable == null)
                {
                    Console.WriteLine($"Error: No se encontró usuario con correo {correoResponsable}");
                    return false;
                }

                // Buscar proyecto si se especifica
                int? idProyecto = null;
                if (!string.IsNullOrWhiteSpace(nombreProyecto))
                {
                    var proyecto = gestorProyectos.BuscarProyectoPorNombre(nombreProyecto);
                    if (proyecto != null)
                        idProyecto = proyecto.IdProyecto;
                }

                // Crear la tarea
                bool resultado = gestorTareas.CrearTarea(titulo, descripcion, fechaLimite, 
                    responsable.IdUsuario, idProyecto);

                if (resultado)
                {
                    Console.WriteLine($"✓ Tarea '{titulo}' creada exitosamente para {responsable.Nombre}");
                    
                    // Si hay proyecto, agregar la tarea al proyecto
                    if (idProyecto.HasValue)
                    {
                        var tarea = sistema.ListaTareas.Find(t => t.Titulo == titulo);
                        if (tarea != null)
                            gestorProyectos.AgregarTareaAProyecto(idProyecto.Value, tarea);
                    }
                }

                return resultado;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear tarea MVP: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Función MVP: Asignar responsable a una tarea
        /// </summary>
        public bool AsignarResponsableMVP(int idTarea, string correoNuevoResponsable, string correoUsuarioQueAsigna)
        {
            try
            {
                var nuevoResponsable = gestorUsuarios.BuscarUsuarioPorCorreo(correoNuevoResponsable);
                var usuarioQueAsigna = gestorUsuarios.BuscarUsuarioPorCorreo(correoUsuarioQueAsigna);

                if (nuevoResponsable == null)
                {
                    Console.WriteLine($"Error: No se encontró usuario con correo {correoNuevoResponsable}");
                    return false;
                }

                if (usuarioQueAsigna == null)
                {
                    Console.WriteLine($"Error: No se encontró usuario que asigna con correo {correoUsuarioQueAsigna}");
                    return false;
                }

                bool resultado = gestorTareas.AsignarResponsable(idTarea, nuevoResponsable.IdUsuario, usuarioQueAsigna.IdUsuario);

                if (resultado)
                {
                    var tarea = gestorTareas.BuscarTarea(idTarea);
                    Console.WriteLine($"✓ Tarea '{tarea?.Titulo}' asignada a {nuevoResponsable.Nombre}");
                }

                return resultado;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al asignar responsable MVP: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Función MVP: Actualizar estado de una tarea
        /// </summary>
        public bool ActualizarEstadoTareaMVP(int idTarea, string nuevoEstado, string correoUsuario, string comentarios = null)
        {
            try
            {
                var usuario = gestorUsuarios.BuscarUsuarioPorCorreo(correoUsuario);
                if (usuario == null)
                {
                    Console.WriteLine($"Error: No se encontró usuario con correo {correoUsuario}");
                    return false;
                }

                bool resultado = gestorTareas.ActualizarEstadoTarea(idTarea, nuevoEstado, usuario.IdUsuario, comentarios);

                if (resultado)
                {
                    var tarea = gestorTareas.BuscarTarea(idTarea);
                    Console.WriteLine($"✓ Estado de tarea '{tarea?.Titulo}' actualizado a '{nuevoEstado}' por {usuario.Nombre}");
                }

                return resultado;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar estado MVP: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Función MVP: Dar seguimiento a las tareas
        /// </summary>
        public Dictionary<string, object> ObtenerSeguimientoMVP()
        {
            try
            {
                var resumenTareas = gestorTareas.ObtenerResumenGeneral();
                var resumenProyectos = gestorProyectos.ObtenerResumenGeneral();
                var resumenUsuarios = gestorUsuarios.ObtenerEstadisticasUsuarios();
                var alertas = gestorTareas.GenerarAlertas();

                return new Dictionary<string, object>
                {
                    ["ResumenTareas"] = resumenTareas,
                    ["ResumenProyectos"] = resumenProyectos,
                    ["ResumenUsuarios"] = resumenUsuarios,
                    ["Alertas"] = alertas,
                    ["TareasVencidas"] = gestorTareas.ObtenerTareasVencidas(),
                    ["TareasProximasAVencer"] = gestorTareas.ObtenerTareasProximasAVencer(),
                    ["FechaConsulta"] = DateTime.Now
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener seguimiento MVP: {ex.Message}");
                return new Dictionary<string, object> { ["Error"] = ex.Message };
            }
        }

        // Métodos de inicialización y configuración
        private void CrearUsuarioAdministradorPorDefecto()
        {
            try
            {
                // Verificar si ya existe un administrador
                var adminExistente = gestorUsuarios.BuscarUsuarioPorCorreo("admin@sgtareas.com");
                if (adminExistente == null)
                {
                    gestorUsuarios.RegistrarUsuario("Administrador", "admin@sgtareas.com", "Administrador");
                    Console.WriteLine("✓ Usuario administrador creado por defecto");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear administrador por defecto: {ex.Message}");
            }
        }

        // Métodos de utilidad para la interfaz
        public string GenerarResumenCompleto()
        {
            try
            {
                var seguimiento = ObtenerSeguimientoMVP();
                var resumenTareas = (Dictionary<string, object>)seguimiento["ResumenTareas"];
                var resumenProyectos = (Dictionary<string, object>)seguimiento["ResumenProyectos"];
                var resumenUsuarios = (Dictionary<string, object>)seguimiento["ResumenUsuarios"];
                var alertas = (List<string>)seguimiento["Alertas"];

                string resumen = "=== RESUMEN COMPLETO DEL SISTEMA SGTareas ===\n\n";
                
                resumen += "USUARIOS:\n";
                resumen += $"- Total: {resumenUsuarios["Total"]}\n";
                resumen += $"- Administradores: {resumenUsuarios["Administradores"]}\n";
                resumen += $"- Usuarios: {resumenUsuarios["Usuarios"]}\n\n";

                resumen += "TAREAS:\n";
                resumen += $"- Total: {resumenTareas["TotalTareas"]}\n";
                resumen += $"- Completadas: {resumenTareas["TareasCompletadas"]}\n";
                resumen += $"- En progreso: {resumenTareas["TareasEnProgreso"]}\n";
                resumen += $"- Pendientes: {resumenTareas["TareasPendientes"]}\n";
                resumen += $"- Vencidas: {resumenTareas["TareasVencidas"]}\n";
                resumen += $"- Progreso general: {resumenTareas["PorcentajeCompletado"]}%\n\n";

                resumen += "PROYECTOS:\n";
                resumen += $"- Total: {resumenProyectos["TotalProyectos"]}\n";
                resumen += $"- Activos: {resumenProyectos["ProyectosActivos"]}\n";
                resumen += $"- Completados: {resumenProyectos["ProyectosCompletados"]}\n\n";

                if (alertas.Count > 0)
                {
                    resumen += "ALERTAS:\n";
                    foreach (var alerta in alertas)
                    {
                        resumen += $"⚠️ {alerta}\n";
                    }
                }

                resumen += $"\nFecha de consulta: {DateTime.Now:dd/MM/yyyy HH:mm:ss}";
                resumen += "\n==========================================";

                return resumen;
            }
            catch (Exception ex)
            {
                return $"Error al generar resumen: {ex.Message}";
            }
        }

        // Método para validar integridad del sistema
        public bool ValidarIntegridadSistema()
        {
            try
            {
                // Verificar que existe al menos un administrador
                var administradores = gestorUsuarios.ObtenerUsuariosPorRol("Administrador");
                if (!administradores.Any())
                {
                    Console.WriteLine("⚠️ Advertencia: No hay administradores en el sistema");
                    return false;
                }

                // Verificar que todas las tareas tienen responsable válido
                var tareas = gestorTareas.ListarTareas();
                foreach (var tarea in tareas)
                {
                    if (tarea.Responsable == null)
                    {
                        Console.WriteLine($"⚠️ Advertencia: Tarea '{tarea.Titulo}' no tiene responsable asignado");
                    }
                }

                Console.WriteLine("✓ Validación de integridad completada");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en validación de integridad: {ex.Message}");
                return false;
            }
        }

        // Método para obtener estadísticas completas para dashboard
        public Dictionary<string, object> ObtenerEstadisticasCompletas()
        {
            return new Dictionary<string, object>
            {
                ["Sistema"] = sistema.ObtenerResumenSistema(),
                ["Usuarios"] = gestorUsuarios.ObtenerEstadisticasUsuarios(),
                ["Tareas"] = gestorTareas.ObtenerResumenGeneral(),
                ["Proyectos"] = gestorProyectos.ObtenerResumenGeneral(),
                ["Alertas"] = gestorTareas.GenerarAlertas(),
                ["UltimaActualizacion"] = DateTime.Now
            };
        }
    }
}