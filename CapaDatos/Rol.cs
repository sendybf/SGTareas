using System;
using System.Collections.Generic;

namespace SGTareas.CapaDatos
{
    public class Rol
    {
        // Atributos
        public int IdRol { get; set; }
        public string NombreRol { get; set; } // ej. Administrador, Usuario

        // Constructor por defecto
        public Rol()
        {
        }

        // Constructor con parámetros
        public Rol(int idRol, string nombreRol)
        {
            IdRol = idRol;
            NombreRol = nombreRol;
        }

        // Métodos para verificar permisos
        public bool PuedeCrearTareas()
        {
            return NombreRol == "Administrador" || NombreRol == "Usuario";
        }

        public bool PuedeAsignarTareas()
        {
            return NombreRol == "Administrador";
        }

        public bool PuedeEliminarTareas()
        {
            return NombreRol == "Administrador";
        }

        public bool PuedeGestionarUsuarios()
        {
            return NombreRol == "Administrador";
        }

        public bool PuedeVerTodasLasTareas()
        {
            return NombreRol == "Administrador";
        }

        public bool PuedeModificarEstadoTarea()
        {
            return NombreRol == "Administrador" || NombreRol == "Usuario";
        }

        // Método para obtener lista de permisos
        public List<string> ObtenerPermisos()
        {
            List<string> permisos = new List<string>();

            if (PuedeCrearTareas())
                permisos.Add("Crear tareas");
            
            if (PuedeAsignarTareas())
                permisos.Add("Asignar tareas");
            
            if (PuedeEliminarTareas())
                permisos.Add("Eliminar tareas");
            
            if (PuedeGestionarUsuarios())
                permisos.Add("Gestionar usuarios");
            
            if (PuedeVerTodasLasTareas())
                permisos.Add("Ver todas las tareas");
            
            if (PuedeModificarEstadoTarea())
                permisos.Add("Modificar estado de tareas");

            return permisos;
        }

        public override string ToString()
        {
            return $"Rol: {NombreRol} (ID: {IdRol})";
        }

        // Método estático para crear roles predefinidos
        public static List<Rol> ObtenerRolesPredefinidos()
        {
            return new List<Rol>
            {
                new Rol(1, "Administrador"),
                new Rol(2, "Usuario"),
                new Rol(3, "Invitado")
            };
        }

        // Método para validar nombre de rol
        public static bool EsRolValido(string nombreRol)
        {
            var rolesValidos = new List<string> { "Administrador", "Usuario", "Invitado" };
            return rolesValidos.Contains(nombreRol);
        }
    }
}