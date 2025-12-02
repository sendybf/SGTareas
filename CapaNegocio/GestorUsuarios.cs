using System;
using System.Collections.Generic;
using System.Linq;
using SGTareas.CapaDatos;

namespace SGTareas.CapaNegocio
{
    public class GestorUsuarios
    {
        private Sistema sistema;

        public GestorUsuarios(Sistema sistema)
        {
            this.sistema = sistema ?? throw new ArgumentNullException(nameof(sistema));
        }

        // Métodos de gestión de usuarios
        public bool RegistrarUsuario(string nombre, string correo, string rol = "Usuario")
        {
            try
            {
                // Validaciones
                if (string.IsNullOrWhiteSpace(nombre))
                    throw new ArgumentException("El nombre es requerido");

                if (string.IsNullOrWhiteSpace(correo))
                    throw new ArgumentException("El correo es requerido");

                if (!EsCorreoValido(correo))
                    throw new ArgumentException("El formato del correo no es válido");

                if (sistema.BuscarUsuarioPorCorreo(correo) != null)
                    throw new InvalidOperationException("Ya existe un usuario con este correo");

                // Crear usuario
                var nuevoUsuario = new Usuario
                {
                    IdUsuario = GenerarNuevoId(),
                    Nombre = nombre.Trim(),
                    Correo = correo.Trim().ToLower(),
                    Rol = rol
                };

                sistema.RegistrarUsuario(nuevoUsuario);
                return true;
            }
            catch (Exception ex)
            {
                // En una aplicación real, aquí se registraría el error
                Console.WriteLine($"Error al registrar usuario: {ex.Message}");
                return false;
            }
        }

        public Usuario BuscarUsuario(int idUsuario)
        {
            return sistema.BuscarUsuarioPorId(idUsuario);
        }

        public Usuario BuscarUsuarioPorCorreo(string correo)
        {
            if (string.IsNullOrWhiteSpace(correo))
                return null;

            return sistema.BuscarUsuarioPorCorreo(correo.Trim().ToLower());
        }

        public List<Usuario> ListarUsuarios()
        {
            return sistema.ListaUsuarios.ToList();
        }

        public bool ActualizarUsuario(int idUsuario, string nombre = null, string correo = null, string rol = null)
        {
            try
            {
                var usuario = sistema.BuscarUsuarioPorId(idUsuario);
                if (usuario == null)
                    return false;

                // Actualizar campos si se proporcionan
                if (!string.IsNullOrWhiteSpace(nombre))
                    usuario.Nombre = nombre.Trim();

                if (!string.IsNullOrWhiteSpace(correo))
                {
                    if (!EsCorreoValido(correo))
                        throw new ArgumentException("El formato del correo no es válido");

                    var correoNormalizado = correo.Trim().ToLower();
                    var usuarioExistente = sistema.BuscarUsuarioPorCorreo(correoNormalizado);
                    
                    if (usuarioExistente != null && usuarioExistente.IdUsuario != idUsuario)
                        throw new InvalidOperationException("Ya existe otro usuario con este correo");

                    usuario.Correo = correoNormalizado;
                }

                if (!string.IsNullOrWhiteSpace(rol))
                {
                    if (Rol.EsRolValido(rol))
                        usuario.Rol = rol;
                    else
                        throw new ArgumentException("Rol no válido");
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar usuario: {ex.Message}");
                return false;
            }
        }

        public bool EliminarUsuario(int idUsuario)
        {
            try
            {
                var usuario = sistema.BuscarUsuarioPorId(idUsuario);
                if (usuario == null)
                    return false;

                // Verificar si el usuario tiene tareas asignadas
                var tareasAsignadas = sistema.ObtenerTareasPorUsuario(idUsuario);
                if (tareasAsignadas.Any(t => t.Estado != "finalizada"))
                {
                    throw new InvalidOperationException("No se puede eliminar un usuario con tareas pendientes o en progreso");
                }

                sistema.ListaUsuarios.Remove(usuario);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar usuario: {ex.Message}");
                return false;
            }
        }

        // Métodos de autenticación básica
        public Usuario IniciarSesion(string correo, string password = null)
        {
            if (string.IsNullOrWhiteSpace(correo))
                return null;

            // Implementación básica - en producción usar hash de contraseñas
            var usuario = sistema.BuscarUsuarioPorCorreo(correo.Trim().ToLower());
            
            // Por ahora solo verificamos que el usuario exista
            return usuario;
        }

        public bool CambiarRol(int idUsuario, string nuevoRol)
        {
            try
            {
                var usuario = sistema.BuscarUsuarioPorId(idUsuario);
                if (usuario == null)
                    return false;

                if (!Rol.EsRolValido(nuevoRol))
                    throw new ArgumentException("Rol no válido");

                usuario.Rol = nuevoRol;
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al cambiar rol: {ex.Message}");
                return false;
            }
        }

        // Métodos de consulta y estadísticas
        public List<Usuario> ObtenerUsuariosPorRol(string rol)
        {
            return sistema.ListaUsuarios.Where(u => u.Rol == rol).ToList();
        }

        public Dictionary<string, int> ObtenerEstadisticasUsuarios()
        {
            var usuarios = sistema.ListaUsuarios;
            return new Dictionary<string, int>
            {
                ["Total"] = usuarios.Count,
                ["Administradores"] = usuarios.Count(u => u.Rol == "Administrador"),
                ["Usuarios"] = usuarios.Count(u => u.Rol == "Usuario"),
                ["Invitados"] = usuarios.Count(u => u.Rol == "Invitado")
            };
        }

        public List<Usuario> ObtenerUsuariosActivos()
        {
            // Usuarios que han tenido actividad reciente (tienen tareas asignadas)
            return sistema.ListaUsuarios
                .Where(u => sistema.ObtenerTareasPorUsuario(u.IdUsuario).Any())
                .ToList();
        }

        // Métodos de validación privados
        private bool EsCorreoValido(string correo)
        {
            if (string.IsNullOrWhiteSpace(correo))
                return false;

            try
            {
                var addr = new System.Net.Mail.MailAddress(correo);
                return addr.Address == correo;
            }
            catch
            {
                return false;
            }
        }

        private int GenerarNuevoId()
        {
            return sistema.ListaUsuarios.Count > 0 
                ? sistema.ListaUsuarios.Max(u => u.IdUsuario) + 1 
                : 1;
        }

        // Método para obtener resumen de usuario
        public string ObtenerResumenUsuario(int idUsuario)
        {
            var usuario = sistema.BuscarUsuarioPorId(idUsuario);
            if (usuario == null)
                return "Usuario no encontrado";

            var tareas = sistema.ObtenerTareasPorUsuario(idUsuario);
            var tareasCompletadas = tareas.Count(t => t.Estado == "finalizada");
            var tareasPendientes = tareas.Count(t => t.Estado == "pendiente");
            var tareasEnProgreso = tareas.Count(t => t.Estado == "en progreso");

            return $"Usuario: {usuario.Nombre} ({usuario.Correo})\n" +
                   $"Rol: {usuario.Rol}\n" +
                   $"Tareas totales: {tareas.Count}\n" +
                   $"Completadas: {tareasCompletadas}\n" +
                   $"En progreso: {tareasEnProgreso}\n" +
                   $"Pendientes: {tareasPendientes}";
        }
    }
}