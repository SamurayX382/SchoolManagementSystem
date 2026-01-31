using Colegio.BL.BC;
using Colegio.BL.BE;

namespace Colegio.PL.WebApp.Models
{
    public class AsistenciaModel
    {
        public AsistenciaBC asistenciaBC = new AsistenciaBC();
        public AsistenciaModel() { }

        public List<AsistenciaBE> listarAsistencias()
        {
            return asistenciaBC.listarAsistencias();
        }

        public int insertarAsistencia(AsistenciaBE asistenciaBE)
        {
            return asistenciaBC.insertarAsistencia(asistenciaBE);
        }

        public bool eliminarAsistencia(int asistenciaID)
        {
            return asistenciaBC.eliminarAsistencia(asistenciaID);
        }

        public bool actualizarAsistencia(AsistenciaBE asistenciaBE)
        {
            return asistenciaBC.actualizarAsistencia(asistenciaBE);
        }

    }
}
