using Colegio.BL.BE;
using Colegio.DL.DALC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Colegio.BL.BC
{
    public class ProfesorBC
    {
        public ProfesorDALC profesorDALC = new ProfesorDALC();
        
        public List<ProfesorBE> listarProfesores()
        {
            return profesorDALC.listarProfesores();
        }

        public int insertarProfesor(ProfesorBE profesorBE)
        {
            return profesorDALC.insertarProfesor(profesorBE);
        }

        public bool eliminarProfesor(int profesorID)
        {
            return profesorDALC.eliminarProfesor(profesorID);
        }

        public bool actualizarProfesor(ProfesorBE profesorBE)
        {
            return profesorDALC.actualizarProfesor(profesorBE);
        }
        
    }
}
