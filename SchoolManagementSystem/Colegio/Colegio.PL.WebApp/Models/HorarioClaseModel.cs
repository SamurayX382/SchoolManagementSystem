using Colegio.BL.BC;
using Colegio.BL.BE;

namespace Colegio.PL.WebApp.Models
{
    public class HorarioClaseModel
    {
        public HorarioClaseBC horarioBC = new HorarioClaseBC();
        public HorarioClaseModel() { }

        public List<HorarioClaseBE> listarHorarios()
        {
            return horarioBC.listarHorarios();
        }

        public int insertarHorario(HorarioClaseBE horarioBE)
        {
            return horarioBC.insertarHorario(horarioBE);
        }

        public bool eliminarHorario(int horarioID)
        {
            return horarioBC.eliminarHorario(horarioID);
        }

        public bool actualizarHorario(HorarioClaseBE horarioBE)
        {
            return horarioBC.actualizarHorario(horarioBE);
        }

    }
}
