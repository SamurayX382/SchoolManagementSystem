using Colegio.BL.BC;
using Colegio.BL.BE;

namespace Colegio.PL.WebApp.Models
{
    public class EstudianteModel
    {
        public EstudianteBC estudianteBC = new EstudianteBC();
        public EstudianteModel() { }

        public List<EstudianteBE> listarEstudiantes()
        {
            return estudianteBC.listarEstudiantes();
        }

        public int insertarEstudiante(EstudianteBE estudianteBE)
        {
            return estudianteBC.insertarEstudiante(estudianteBE);
        }

        public bool eliminarEstudiante(int estudianteID)
        {
            return estudianteBC.eliminarEstudiante(estudianteID);
        }

        public bool actualizarEstudiante(EstudianteBE estudianteBE)
        {
            return estudianteBC.actualizarEstudiante(estudianteBE);
        }
    }
}
