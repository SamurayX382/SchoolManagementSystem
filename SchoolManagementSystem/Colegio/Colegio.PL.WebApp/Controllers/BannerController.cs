using Colegio.BL.BE;
using Colegio.PL.WebApp.Filters;
using Colegio.PL.WebApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Colegio.PL.WebApp.Controllers
{
    [RolAuthorize("Administrador")]
    public class BannerController : Controller
    {
        private readonly BannerModel _bannerModel;
        private readonly IWebHostEnvironment _env;

        public BannerController(IWebHostEnvironment env)
        {
            _bannerModel = new BannerModel();
            _env = env;
        }   

        // Acción: Index (listar banners)
        public IActionResult Index()
        {
            var listaBanners = _bannerModel.listarBanner();
            return View(listaBanners);
        }

        // Acción: Create (agregar nuevo banner)
        public IActionResult Create()
        {
            ViewBag.Estados = new SelectList(Enum.GetValues(typeof(EstadoBanner)));
            return View();
        }

        [HttpPost]
        public IActionResult Create(BannerBE bannerBE, IFormFile ImagenFile)
        {
            // Validación manual del archivo
            if (ImagenFile == null || ImagenFile.Length == 0)
            {
                ModelState.AddModelError("ImagenFile", "La imagen es obligatoria.");
            }
            else
            {
                // Validar extensión
                var extension = Path.GetExtension(ImagenFile.FileName).ToLower();
                var permitidos = new[] { ".jpg", ".jpeg", ".png" };
                if (!permitidos.Contains(extension))
                {
                    ModelState.AddModelError("ImagenFile", "Solo se permiten imágenes en formato JPG o PNG.");
                }

                // Validar tamaño (máx 10 MB)
                if (ImagenFile.Length > 10 * 1024 * 1024)
                {
                    ModelState.AddModelError("ImagenFile", "La imagen no debe superar los 10 MB.");
                }
            }

            if (ModelState.IsValid)
            {
                string carpeta = Path.Combine(_env.WebRootPath, "images", "banners");
                if (!Directory.Exists(carpeta))
                    Directory.CreateDirectory(carpeta);

                var extension = Path.GetExtension(ImagenFile?.FileName ?? "").ToLower();
                string nombreArchivo = Guid.NewGuid().ToString() + extension;
                string rutaCompleta = Path.Combine(carpeta, nombreArchivo);

                using (var stream = new FileStream(rutaCompleta, FileMode.Create))
                {
                    ImagenFile!.CopyTo(stream);
                }

                bannerBE.RutaImagen = "/images/banners/" + nombreArchivo;

                _bannerModel.insertarBanner(bannerBE);
                TempData["Success"] = "Banner registrado correctamente.";
                return RedirectToAction("Index");
            }

            ViewBag.Estados = new SelectList(Enum.GetValues(typeof(EstadoBanner)));
            return View(bannerBE);
        }

        // Acción: Edit (actualizar banner existente)
        public IActionResult Edit(int id)
        {
            var banner = _bannerModel.listarBanner().FirstOrDefault(b => b.IdBanner == id);
            if (banner == null)
            {
                return NotFound();
            }

            ViewBag.Estados = new SelectList(Enum.GetValues(typeof(EstadoBanner)));
            return View(banner);
        }

        [HttpPost]
        public IActionResult Edit(BannerBE bannerBE, IFormFile ImagenFile)
        {
            if (ImagenFile != null && ImagenFile.Length > 0)
            {
                // Validar extensión
                var extension = Path.GetExtension(ImagenFile.FileName).ToLower();
                var permitidos = new[] { ".jpg", ".jpeg", ".png" };
                if (!permitidos.Contains(extension))
                {
                    ModelState.AddModelError("ImagenFile", "Solo se permiten imágenes en formato JPG , PNG y JPEG.");
                }

                // Validar tamaño (máx 10 MB)
                if (ImagenFile.Length > 10 * 1024 * 1024)
                {
                    ModelState.AddModelError("ImagenFile", "La imagen no debe superar los 10 MB.");
                }
            }

            if (ModelState.IsValid)
            {
                if (ImagenFile != null && ImagenFile.Length > 0)
                {
                    string carpeta = Path.Combine(_env.WebRootPath, "images", "banners");
                    if (!Directory.Exists(carpeta))
                        Directory.CreateDirectory(carpeta);

                    string nombreArchivo = Guid.NewGuid().ToString() + Path.GetExtension(ImagenFile.FileName);
                    string rutaCompleta = Path.Combine(carpeta, nombreArchivo);

                    using (var stream = new FileStream(rutaCompleta, FileMode.Create))
                    {
                        ImagenFile.CopyTo(stream);
                    }

                    bannerBE.RutaImagen = "/images/banners/" + nombreArchivo;
                }

                _bannerModel.actualizarBanner(bannerBE);
                TempData["Success"] = "Banner actualizado correctamente.";
                return RedirectToAction("Index");
            }

            ViewBag.Estados = new SelectList(Enum.GetValues(typeof(EstadoBanner)), bannerBE.Estado);
            return View(bannerBE);

        }

        // Acción: Delete (eliminar banner)
        [HttpPost]
        public IActionResult Delete(int id)
        {
            try
            {
                _bannerModel.eliminarBanner(id);
                TempData["Success"] = "El banner fue eliminado correctamente.";
            }
            catch
            {
                TempData["Error"] = "Ocurrió un error al eliminar el banner.";
            }
            return RedirectToAction("Index");
        }

    }
}
