using Colegio.BL.BE;
using Colegio.DL.DALC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Colegio.BL.BC
{
    public class HorarioClaseBC
    {
        public HorarioClaseDALC horarioDALC = new HorarioClaseDALC();

        
        public List<HorarioClaseBE> listarHorarios()
        {
            return horarioDALC.listarHorarios();
        }

        public int insertarHorario(HorarioClaseBE horarioBE)
        {
            return horarioDALC.insertarHorario(horarioBE);
        }

        public bool eliminarHorario(int horarioID)
        {
            return horarioDALC.eliminarHorario(horarioID);
        }

        public bool actualizarHorario(HorarioClaseBE horarioBE)
        {
            return horarioDALC.actualizarHorario(horarioBE);
        }
        
    }
}
