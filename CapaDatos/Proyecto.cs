using System;
using System.Collections.Generic;
using System.Linq;

namespace SGTareas.CapaDatos
{
    public class Proyecto
    {
        // Atributos
        public int IdProyecto { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public List<Tarea> ListaTareas { get; set; }

        // Constructor por defecto
        public Proyecto()
        {
            ListaTareas = new List<Tarea>();
        }

        // Constructor con parámetros
        public Proyecto(int idProyecto, string nombre, string descripcion)
        {
            IdProyecto = idProyecto;
            Nombre = nombre;
            Descripcion = descripcion;
            ListaTareas = new List<Tarea>();
        }

        // Métodos
        public void AgregarTarea(Tarea tarea)
        {
            // Agrega una tarea al proyecto
            if (tarea != null && !ListaTareas.Contains(tarea))
            {
                ListaTareas.Add(tarea);
            }
        }

        public List<Tarea> MostrarTareas()
        {
            // Lista todas las tareas del proyecto
            return ListaTareas.ToList(); // Retorna una copia de la lista
        }

        public double ProgresoGeneral()
        {
            // Calcula el porcentaje de avance
            if (ListaTareas.Count == 0)
                return 0;

            int tareasCompletadas = ListaTareas.Count(t => t.Estado == "finalizada");
            return (double)tareasCompletadas / ListaTareas.Count * 100;
        }

        // Métodos adicionales útiles
        public List<Tarea> ObtenerTareasPorEstado(string estado)
        {
            return ListaTareas.Where(t => t.Estado == estado).ToList();
        }

        public List<Tarea> ObtenerTareasVencidas()
        {
            return ListaTareas.Where(t => t.EstaVencida).ToList();
        }

        public int ContarTareasPorEstado(string estado)
        {
            return ListaTareas.Count(t => t.Estado == estado);
        }

        public void RemoverTarea(Tarea tarea)
        {
            if (tarea != null && ListaTareas.Contains(tarea))
            {
                ListaTareas.Remove(tarea);
            }
        }

        // Propiedades calculadas
        public int TotalTareas
        {
            get { return ListaTareas.Count; }
        }

        public int TareasPendientes
        {
            get { return ContarTareasPorEstado("pendiente"); }
        }

        public int TareasEnProgreso
        {
            get { return ContarTareasPorEstado("en progreso"); }
        }

        public int TareasFinalizadas
        {
            get { return ContarTareasPorEstado("finalizada"); }
        }

        public override string ToString()
        {
            return $"Proyecto: {Nombre} - {TotalTareas} tareas ({ProgresoGeneral():F1}% completado)";
        }
    }
}