using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoCalendariBlockNote.Custom;
using ProyectoCalendariBlockNote.Models;
using ProyectoCalendariBlockNote.Models.DTO;


namespace ProyectoCalendariBlockNote.Controllers
{
    [Route("api/[controller]")]
    [AllowAnonymous]
    [ApiController]
    public class AccesoController : ControllerBase
    {

        private readonly MiCalendarioDbContext _miCalendarioDbContext;
        private readonly Utilidades _utilidades;

        public AccesoController(MiCalendarioDbContext miCalendarioDbContext, Utilidades utilidades)
        {
            _miCalendarioDbContext = miCalendarioDbContext;
            _utilidades = utilidades;
        }




        // /*https:/ /localhost:7141/ api/Acceso/Registrarse  */
        [HttpPost]
        [Route("Registrarse")]
        public async Task<IActionResult> Registrarse(UsuarioDTO objeto)
        {
            var modeloUsuario = new Usuario
            {
                Nombres = objeto.Nombres,
                Correo = objeto.Correo,
                Clave = _utilidades.encriptarSHA256(objeto.Clave)
            };

            await _miCalendarioDbContext.Usuarios.AddAsync(modeloUsuario);
            await _miCalendarioDbContext.SaveChangesAsync();

            if (modeloUsuario.Id != 0)
                return StatusCode(StatusCodes.Status200OK, new { isSuccess = true });
            else
                return StatusCode(StatusCodes.Status200OK, new { isSuccess = false });
        }



        // /*https:/ /localhost:7141/api/Acceso/Login */
        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Login(LoginDTO objeto)
        {
            var usuarioEncontrado = await _miCalendarioDbContext.Usuarios
                                       .Where(u => u.Correo == objeto.Correo &&
                                       u.Clave == _utilidades.encriptarSHA256(objeto.Clave)
                                       ).FirstOrDefaultAsync();

            if (usuarioEncontrado == null)
                return StatusCode(StatusCodes.Status200OK, new { isSuccess = false, token = "" });
            else
                return StatusCode(StatusCodes.Status200OK, new { isSuccess = true, token = _utilidades.generarJWT(usuarioEncontrado), nombre = usuarioEncontrado.Nombres });
        }






    }
}
