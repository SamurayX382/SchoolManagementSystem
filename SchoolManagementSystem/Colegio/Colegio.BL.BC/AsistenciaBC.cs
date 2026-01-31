using Colegio.BL.BE;
using Colegio.DL.DALC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Colegio.BL.BC
{
    public class AsistenciaBC
    {
        public AsistenciaDALC asistenciaDALC = new AsistenciaDALC();
        
        public List<AsistenciaBE> listarAsistencias()
        {
            return asistenciaDALC.listarAsistencias();
        }

        public int insertarAsistencia(AsistenciaBE asistenciaBE)
        {
            return asistenciaDALC.insertarAsistencia(asistenciaBE);
        }

        public bool eliminarAsistencia(int asistenciaID)
        {
            return asistenciaDALC.eliminarAsistencia(asistenciaID);
        }

        public bool actualizarAsistencia(AsistenciaBE asistenciaBE)
        {
            return asistenciaDALC.actualizarAsistencia(asistenciaBE);
        }
        
    }
}
