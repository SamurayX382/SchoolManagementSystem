using Colegio.BL.BE;
using Colegio.DL.DALC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Colegio.BL.BC
{
    public class AulaBC
    {
        public AulaDALC aulaDALC = new AulaDALC();
        
        public List<AulaBE> listarAulas()
        {
            return aulaDALC.listarAulas();
        }

        public int insertarAula(AulaBE aulaBE)
        {
            return aulaDALC.insertarAula(aulaBE);
        }

        public bool eliminarAula(int aulaID)
        {
            return aulaDALC.eliminarAula(aulaID);
        }

        public bool actualizarAula(AulaBE aulaBE)
        {
            return aulaDALC.actualizarAula(aulaBE);
        }
        
    }
}
