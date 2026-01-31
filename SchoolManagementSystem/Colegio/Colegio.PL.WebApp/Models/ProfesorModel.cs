using Colegio.BL.BC;
using Colegio.BL.BE;

namespace Colegio.PL.WebApp.Models
{
    public class ProfesorModel
    {
        public ProfesorBC profesorBC = new ProfesorBC();
        public ProfesorModel() { }

        public List<ProfesorBE> listarProfesores()
        {
            return profesorBC.listarProfesores();
        }

        public int insertarProfesor(ProfesorBE profesorBE)
        {
            return profesorBC.insertarProfesor(profesorBE);
        }

        public bool eliminarProfesor(int profesorID)
        {
            return profesorBC.eliminarProfesor(profesorID);
        }

        public bool actualizarProfesor(ProfesorBE profesorBE)
        {
            return profesorBC.actualizarProfesor(profesorBE);
        }
    }
}
