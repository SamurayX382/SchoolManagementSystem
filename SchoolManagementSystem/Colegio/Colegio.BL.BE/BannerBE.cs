using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Colegio.BL.BE
{
    public class BannerBE
    {
        public int IdBanner { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public string? RutaImagen { get; set; }
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public EstadoBanner Estado { get; set; }

    }
    public enum EstadoBanner
    {
        Activo,
        Inactivo
    }
}
