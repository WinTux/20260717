
using SQLite;

namespace SuperAplicacion.Models
{
    public class AudioRecord
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Ruta { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}
