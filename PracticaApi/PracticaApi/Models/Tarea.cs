namespace PracticaApi.Models
{
    public class Tarea
    {
        public int _id { get; set; }
        public string _descripcion { get; set; }
        public bool _completada { get; set; }

        public Tarea()
        {

        }
        
        public Tarea(string descripcion, bool completada)
        {
            this._id = new Random().Next();
            this._descripcion = descripcion;
            this._completada = completada;
        }
    }
}
