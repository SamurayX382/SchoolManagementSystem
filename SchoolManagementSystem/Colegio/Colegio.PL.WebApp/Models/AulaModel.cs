using Colegio.BL.BC;
using Colegio.BL.BE;

namespace Colegio.PL.WebApp.Models
{
    public class AulaModel
    {
        public AulaBC aulaBC = new AulaBC();
        public AulaModel() { }

        public List<AulaBE> listarAulas()
        {
            return aulaBC.listarAulas();
        }

        public int insertarAula(AulaBE aulaBE)
        {
            return aulaBC.insertarAula(aulaBE);
        }

        public bool eliminarAula(int aulaID)
        {
            return aulaBC.eliminarAula(aulaID);
        }

        public bool actualizarAula(AulaBE aulaBE)
        {
            return aulaBC.actualizarAula(aulaBE);
        }

    }
}
