using System;

namespace SGTareas.CapaDatos
{
    public class Tarea
    {
        // Atributos
        public int IdTarea { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public string Estado { get; set; } // pendiente, en progreso, finalizada
        public DateTime FechaCreacion { get; set; }
        public DateTime FechaLimite { get; set; }
        public Usuario Responsable { get; set; }

        // Constructor por defecto
        public Tarea()
        {
            FechaCreacion = DateTime.Now;
            Estado = "pendiente";
        }

        // Constructor con parámetros
        public Tarea(int idTarea, string titulo, string descripcion, DateTime fechaLimite, Usuario responsable)
        {
            IdTarea = idTarea;
            Titulo = titulo;
            Descripcion = descripcion;
            Estado = "pendiente";
            FechaCreacion = DateTime.Now;
            FechaLimite = fechaLimite;
            Responsable = responsable;
        }

        // Métodos
        public void ActualizarEstado(string nuevoEstado)
        {
            // Cambia el estado de la tarea
            if (EsEstadoValido(nuevoEstado))
            {
                string estadoAnterior = Estado;
                Estado = nuevoEstado;
                
                // Crear registro de seguimiento
                Seguimiento seguimiento = new Seguimiento
                {
                    Tarea = this,
                    Usuario = Responsable,
                    EstadoAnterior = estadoAnterior,
                    EstadoNuevo = nuevoEstado,
                    FechaCambio = DateTime.Now,
                    Comentarios = $"Estado cambiado de {estadoAnterior} a {nuevoEstado}"
                };
            }
        }

        public void AsignarResponsable(Usuario usuario)
        {
            // Asigna un responsable a la tarea
            if (usuario != null)
            {
                Responsable = usuario;
                
                // Crear registro de seguimiento
                Seguimiento seguimiento = new Seguimiento
                {
                    Tarea = this,
                    Usuario = usuario,
                    EstadoAnterior = Estado,
                    EstadoNuevo = Estado,
                    FechaCambio = DateTime.Now,
                    Comentarios = $"Responsable asignado: {usuario.Nombre}"
                };
            }
        }

        public string MostrarDetalle()
        {
            // Muestra toda la información de la tarea
            return $"Tarea ID: {IdTarea}\n" +
                   $"Título: {Titulo}\n" +
                   $"Descripción: {Descripcion}\n" +
                   $"Estado: {Estado}\n" +
                   $"Fecha Creación: {FechaCreacion:dd/MM/yyyy}\n" +
                   $"Fecha Límite: {FechaLimite:dd/MM/yyyy}\n" +
                   $"Responsable: {(Responsable != null ? Responsable.Nombre : "Sin asignar")}";
        }

        // Método auxiliar para validar estados
        private bool EsEstadoValido(string estado)
        {
            return estado == "pendiente" || estado == "en progreso" || estado == "finalizada";
        }

        // Propiedades calculadas
        public bool EstaVencida
        {
            get { return DateTime.Now > FechaLimite && Estado != "finalizada"; }
        }

        public int DiasRestantes
        {
            get { return (FechaLimite - DateTime.Now).Days; }
        }

        public override string ToString()
        {
            return $"{Titulo} - {Estado} (Vence: {FechaLimite:dd/MM/yyyy})";
        }
    }
}