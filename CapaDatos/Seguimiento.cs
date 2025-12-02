using System;

namespace SGTareas.CapaDatos
{
    public class Seguimiento
    {
        // Atributos
        public int IdSeguimiento { get; set; }
        public Tarea Tarea { get; set; }
        public Usuario Usuario { get; set; } // quien realizó el cambio
        public string EstadoAnterior { get; set; }
        public string EstadoNuevo { get; set; }
        public DateTime FechaCambio { get; set; }
        public string Comentarios { get; set; }

        // Constructor por defecto
        public Seguimiento()
        {
            FechaCambio = DateTime.Now;
        }

        // Constructor con parámetros
        public Seguimiento(int idSeguimiento, Tarea tarea, Usuario usuario, string estadoAnterior, string estadoNuevo, string comentarios = "")
        {
            IdSeguimiento = idSeguimiento;
            Tarea = tarea;
            Usuario = usuario;
            EstadoAnterior = estadoAnterior;
            EstadoNuevo = estadoNuevo;
            FechaCambio = DateTime.Now;
            Comentarios = comentarios;
        }

        // Métodos
        public string MostrarSeguimiento()
        {
            string cambio = EstadoAnterior != EstadoNuevo 
                ? $"Estado cambiado de '{EstadoAnterior}' a '{EstadoNuevo}'"
                : "Actualización sin cambio de estado";

            return $"[{FechaCambio:dd/MM/yyyy HH:mm}] {Usuario?.Nombre}: {cambio}" +
                   (string.IsNullOrEmpty(Comentarios) ? "" : $" - {Comentarios}");
        }

        // Propiedades calculadas
        public bool HuboCambioDeEstado
        {
            get { return EstadoAnterior != EstadoNuevo; }
        }

        public int HorasTranscurridas
        {
            get { return (int)(DateTime.Now - FechaCambio).TotalHours; }
        }

        public bool EsCambioReciente
        {
            get { return HorasTranscurridas <= 24; }
        }

        // Método para obtener el tipo de cambio
        public string TipoCambio
        {
            get
            {
                if (!HuboCambioDeEstado)
                    return "Actualización";
                
                if (EstadoNuevo == "en progreso")
                    return "Inicio de trabajo";
                else if (EstadoNuevo == "finalizada")
                    return "Finalización";
                else if (EstadoNuevo == "pendiente")
                    return "Regreso a pendiente";
                
                return "Cambio de estado";
            }
        }

        public override string ToString()
        {
            return MostrarSeguimiento();
        }

        // Método para validar el seguimiento
        public bool EsSeguimientoValido()
        {
            return Tarea != null && Usuario != null && 
                   !string.IsNullOrEmpty(EstadoAnterior) && 
                   !string.IsNullOrEmpty(EstadoNuevo);
        }
    }
}