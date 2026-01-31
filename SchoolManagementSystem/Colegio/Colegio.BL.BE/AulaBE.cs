using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Colegio.BL.BE
{
    public class AulaBE
    {
        public int aulaID { get; set; }
        public string Nombre { get; set; }
        public int Capacidad { get; set; }
        public TipoAula Tipo { get; set; }
        public EstadoAula Estado { get; set; }
    }

    public enum TipoAula
    {
        ClaseGeneral,
        Laboratorio,
        Auditorio
    }

    public enum EstadoAula
    {
        Disponible,
        Ocupado,
        Mantenimiento
    }
}
