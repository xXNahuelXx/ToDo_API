using PracticaApi.Models;
using System.Text;

namespace PracticaApi.Repository
{
    public static class TareaRepository
    {
        public static List<Tarea> listaTareas = new List<Tarea>();

        public static void initTareasHardcodeadas()
        {
            TareaRepository.listaTareas.Add(new Tarea("Hacer las compra", false));
            TareaRepository.listaTareas.Add(new Tarea("Limpiar la casa", true));
            TareaRepository.listaTareas.Add(new Tarea("Estudiar para el examen", true));
            TareaRepository.listaTareas.Add(new Tarea("Ir al gimnasio", false));
            TareaRepository.listaTareas.Add(new Tarea("Codear API", false));
        }

        public static string mostrarInformacionTarea(Tarea tarea)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append($"ID: {tarea._id}\nDescripcion: {tarea._descripcion}\nCompletada: {tarea._completada}");
            return sb.ToString();
        }

        public static string mostrarListaDeTareas()
        {
            if (listaTareas.Count == 0)
            {
                return "No hay tareas disponibles.";
            }
            StringBuilder sb = new StringBuilder();
            foreach (var tarea in listaTareas)
            {
                sb.AppendLine(TareaRepository.mostrarInformacionTarea(tarea));
                sb.AppendLine("--------------------");
            }
            return sb.ToString();
        }

        /*public static string altaNuevaTarea(string descripcion, bool compeltado)
        {
            Tarea nuevaTarea = new Tarea(descripcion, compeltado);
            if (nuevaTarea != null)
            {
                ManejadorTareas.listaTareas.Add(nuevaTarea);
                return "Tarea creada con exito.";
            }
            return "Error al crear la tarea.";
        }*/

        /*public static Tarea buscarTareaporId(int id)
        {
            if (id > 0)
            {
                return ManejadorTareas.listaTareas.Find(tarea => tarea.Id == id);
            }
            return null;
        }*/

        /*public static Tarea modificarTarea(Tarea tarea, string descripcion, bool completado)
        {
            tarea.Descripcion = descripcion;
            tarea.Completada = completado;
            return tarea;
        }*/

        /*public static string eliminarTarea(Tarea tarea)
        {
            if (tarea != null)
            {
                ManejadorTareas.listaTareas.Remove(tarea);
                return "Tarea eliminada con exito.";
            }
            return "Error al eliminar la tarea.";
        }*/


    }
}
