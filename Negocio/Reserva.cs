using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TUP_PI_EF_GIMNASIO.Negocio
{
    public class Reserva
    {
        public int Numero { get; set; }
        public string Cliente { get; set; }
        public int Dificultad { get; set; }
        public Modalidad Modalidad { get; set; }
        public DateTime Fecha { get; set; }

    }
}
