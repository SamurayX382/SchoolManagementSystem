using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Colegio.PL.WebApp.Filters
{
    public class RolAuthorizeAttribute : ActionFilterAttribute
    {
        private readonly string rolPermitido;

        public RolAuthorizeAttribute(string rol)
        {
            rolPermitido = rol;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var httpContext = context.HttpContext;
            var usuarioId = httpContext.Session.GetInt32("UsuarioID");
            var rolSesion = httpContext.Session.GetString("Rol");

            if (usuarioId == null || string.IsNullOrEmpty(rolSesion) ||
                !string.Equals(rolSesion, rolPermitido, StringComparison.OrdinalIgnoreCase))
            {
                context.Result = new RedirectToActionResult("Index", "Login", null);
            }
        }

    }
}
