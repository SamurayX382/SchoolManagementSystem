using Colegio.BL.BC;
using Colegio.BL.BE;

namespace Colegio.PL.WebApp.Models
{
    public class NotaModel
    {
        public NotaBC notaBC = new NotaBC();

        public NotaModel() { }

        public List<NotaBE> listarNotas()
        {
            return notaBC.listarNotas();
        }

        public int insertarNota(NotaBE notaBE)
        {
            return notaBC.insertarNota(notaBE);
        }

        public bool eliminarNota(int notaID)
        {
            return notaBC.eliminarNota(notaID);
        }

        public bool actualizarNota(NotaBE notaBE)
        {
            return notaBC.actualizarNota(notaBE);
        }
    }
}
