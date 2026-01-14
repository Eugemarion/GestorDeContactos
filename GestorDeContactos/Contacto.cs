using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestorDeContactos
{
    public class Contacto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public string Email { get; set; } = "";
        public string Telefono { get; set; } = "";
        public string Etiqueta { get; set; } = "General";
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
    }
}
