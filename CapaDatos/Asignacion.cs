using System;

namespace SGTareas.CapaDatos
{
    public class Asignacion
    {
        // Atributos
        public int IdAsignacion { get; set; }
        public Usuario Usuario { get; set; }
        public Tarea Tarea { get; set; }
        public DateTime FechaAsignacion { get; set; }

        // Constructor por defecto
        public Asignacion()
        {
            FechaAsignacion = DateTime.Now;
        }

        // Constructor con parámetros
        public Asignacion(int idAsignacion, Usuario usuario, Tarea tarea)
        {
            IdAsignacion = idAsignacion;
            Usuario = usuario;
            Tarea = tarea;
            FechaAsignacion = DateTime.Now;
        }

        // Métodos
        public string VerAsignacion()
        {
            // Muestra qué usuario tiene qué tarea
            if (Usuario != null && Tarea != null)
            {
                return $"Usuario: {Usuario.Nombre} - Tarea: {Tarea.Titulo} - Asignada el: {FechaAsignacion:dd/MM/yyyy HH:mm}";
            }
            return "Asignación incompleta";
        }

        // Método para validar la asignación
        public bool EsAsignacionValida()
        {
            return Usuario != null && Tarea != null;
        }

        // Propiedades calculadas
        public int DiasAsignada
        {
            get { return (DateTime.Now - FechaAsignacion).Days; }
        }

        public bool EsAsignacionReciente
        {
            get { return DiasAsignada <= 7; }
        }

        public override string ToString()
        {
            return VerAsignacion();
        }

        // Método para comparar asignaciones
        public override bool Equals(object obj)
        {
            if (obj is Asignacion otraAsignacion)
            {
                return IdAsignacion == otraAsignacion.IdAsignacion;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return IdAsignacion.GetHashCode();
        }
    }
}