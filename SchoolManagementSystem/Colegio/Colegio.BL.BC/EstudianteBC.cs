using Colegio.BL.BE;
using Colegio.DL.DALC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Colegio.BL.BC
{
    public class EstudianteBC
    {
        public EstudianteDALC estudianteDALC = new EstudianteDALC();
        
        public List<EstudianteBE> listarEstudiantes()
        {
            return estudianteDALC.listarEstudiantes();
        }

        public int insertarEstudiante(EstudianteBE estudianteBE)
        {
            return estudianteDALC.insertarEstudiante(estudianteBE);
        }

        public bool eliminarEstudiante(int estudianteID)
        {
            return estudianteDALC.eliminarEstudiante(estudianteID);
        }

        public bool actualizarEstudiante(EstudianteBE estudianteBE)
        {
            return estudianteDALC.actualizarEstudiante(estudianteBE);
        }
        
    }
}
