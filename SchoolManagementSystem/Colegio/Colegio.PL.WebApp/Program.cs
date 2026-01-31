using Colegio.BL.BE;
using Colegio.BL.BC;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddSession(); // habilitar sesiones

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.UseSession(); // usar sesiones

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Index}/{id?}");

// -------------------INSERTAR ADMINISTRADOR SOLO SI NO EXISTE-----------------
using (var scope = app.Services.CreateScope())
{
    var administradorBC = new AdministradorBC();
    var emailAdmin = "juanperez@admin.com";

    // Comprobar si ya existe
    var existente = administradorBC.listarAdministradores()
                                  .FirstOrDefault(a => a.usuarioBE.email == emailAdmin);

    if (existente == null)
    {
        var adminBE = new AdministradorBE
        {
            usuarioBE = new UsuarioBE
            {
                nombres = "Juan",
                apellidos = "Perez",
                email = emailAdmin,
                password = "admin123", // se encriptará con SHA256 en el SP
                rol = Rol.Administrador,
                estado = EstadoUsuario.Activo
            },
            descripcion = "Administrador principal del sistema"
        };

        int nuevoId = administradorBC.insertarAdministrador(adminBE);
        Console.WriteLine($"Administrador insertado con ID: {nuevoId}");
    }
    else
    {
        Console.WriteLine("El administrador ya existe, no se insertó nada.");
    }
}
// ---------------------------------------------------------------------------

app.Run();
