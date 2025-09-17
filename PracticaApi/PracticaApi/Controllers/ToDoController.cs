using Microsoft.AspNetCore.Mvc;

using PracticaApi.Repository;
using PracticaApi.Service;

namespace PracticaApi.Controllers
{
    public class ToDoController : ControllerBase
    {
        [HttpGet]
        [Route("inicializador")]
        public void inicializarTareas()
        {
            TareaRepository.initTareasHardcodeadas();
        }

        [HttpGet]
        [Route("tareas")]
        public string? obtenerListaDeTareas()
        {
            return ManejadorTareas.obtenerListaDeTareas();
        }

        [HttpPost]
        [Route("generarTareaNueva")]
        public string generarTareaNueva([FromBody] string  descripcion, bool completado)
        { 
           return Tarea.altaNuevaTarea(descripcion,completado);
        }

        [HttpPut]
        [Route("modificarTarea")]
        public string ModificarTareaExistente([FromBody] int id, string descripcion, bool completado)
        {
            Tarea tareaModificada = Tarea.modificarTarea(Tarea.buscarTareaporId(id), descripcion, completado);
            if(tareaModificada != null)
            {
                return "Tarea modificada con exito.";
            }
            return "Error al modificar la tarea.";
        }

        [HttpDelete]
        [Route("eliminarTarea")]
        public string EliminarTareaExistente([FromBody] int id)
        {
            return Tarea.eliminarTarea(Tarea.buscarTareaporId(id));
        }
    }
}
