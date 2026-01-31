using Colegio.BL.BC;
using Colegio.BL.BE;

namespace Colegio.PL.WebApp.Models
{
    public class BannerModel
    {
        public BannerBC bannerBC = new BannerBC();
        public BannerModel() { }

        public List<BannerBE> listarBanner()
        {
            return bannerBC.listarBanner();
        }

        public int insertarBanner(BannerBE bannerBE)
        {
            return bannerBC.insertarBanner(bannerBE);
        }

        public bool eliminarBanner(int idBanner)
        {
            return bannerBC.eliminarBanner(idBanner);
        }

        public bool actualizarBanner(BannerBE bannerBE)
        {
            return bannerBC.actualizarBanner(bannerBE);
        }

    }
}
