using Colegio.BL.BE;
using Colegio.DL.DALC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Colegio.BL.BC
{
    public class BannerBC
    {
        public BannerDALC bannerDALC = new BannerDALC();

        public List<BannerBE> listarBanner()
        {
            return bannerDALC.listarBanner();
        }

        public int insertarBanner(BannerBE bannerBE)
        {
            return bannerDALC.insertarBanner(bannerBE);
        }

        public bool eliminarBanner(int idBanner)
        {
            return bannerDALC.eliminarBanner(idBanner);
        }

        public bool actualizarBanner(BannerBE bannerBE)
        {
            return bannerDALC.actualizarBanner(bannerBE);
        }
    }
}
