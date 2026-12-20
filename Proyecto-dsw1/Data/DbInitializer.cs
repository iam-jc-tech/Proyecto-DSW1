using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Proyecto_dsw1.Models;

namespace Proyecto_dsw1.Data
{
    public static class DbInitializer
    {
        public static async Task InicializarAsync(
            AppDbContext context,
            IConfiguration configuration)
        {
            // Datos de prueba (solo si las tablas están vacías)
            await DatosDePrueba.CargarCatalogoAsync(context);

            await CrearAdministradorAsync(context, configuration);

            await DatosDePrueba.CargarPedidosAsync(context);

            await DatosDePrueba.CargarChatAsync(context);
        }

        private static async Task CrearAdministradorAsync(
            AppDbContext context,
            IConfiguration configuration)
        {
            var correo = configuration["AdminInicial:Correo"];
            var clave = configuration["AdminInicial:Clave"];

            if (string.IsNullOrWhiteSpace(correo) ||
                string.IsNullOrWhiteSpace(clave))
            {
                return;
            }

            if (clave.Length < 12 || clave.Length > 128)
            {
                throw new InvalidOperationException(
                    "La contraseña administrativa debe tener entre 12 y 128 caracteres.");
            }

            correo = correo.Trim().ToLowerInvariant();

            bool existeAdmin = await context.Usuarios
                .AnyAsync(u => u.RolId == 1 && u.activo);

            if (existeAdmin)
                return;

            bool correoExiste = await context.Usuarios
                .AnyAsync(u => u.correo == correo);

            if (correoExiste)
            {
                throw new InvalidOperationException(
                    "El correo administrativo ya está registrado.");
            }

            bool dniExiste = await context.Usuarios
                .AnyAsync(u => u.documentoIdentidad == "00000001");

            if (dniExiste)
            {
                throw new InvalidOperationException(
                    "El DNI ficticio administrativo ya está registrado.");
            }

            var administrador = new Usuario
            {
                nombre = "Administrador",
                apellidos = "Principal",
                correo = correo,
                documentoIdentidad = "00000001",
                celular = "900000001",
                fechaNacimiento = new DateTime(2000, 1, 1),
                RolId = 1,
                activo = true,
                correoVerificado = false,
                ultimoAcceso = null,
                fechaRegistro = DateTime.UtcNow
            };

            var passwordHasher = new PasswordHasher<Usuario>();

            administrador.clave = passwordHasher.HashPassword(
                administrador,
                clave);

            context.Usuarios.Add(administrador);

            await context.SaveChangesAsync();
        }
    }
}