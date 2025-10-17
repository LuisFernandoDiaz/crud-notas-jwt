using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProyectoCalendariBlockNote.Models.DTO;
using ProyectoCalendariBlockNote.Models;
using ProyectoCalendariBlockNote.Servicios;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Authorization;

namespace ProyectoCalendariBlockNote.Controllers
{
    [Route("api/[controller]")]
    [Authorize]// con esto solo entraran usuarios autorizados ...... "AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme" este codigo es solo si hay muchas autenticaciones
    [ApiController]
    public class NotasController : ControllerBase
    {


        private readonly INotaService _service;

        public NotasController(INotaService notaServicie)
        {
            _service = notaServicie;
        }



        //https:/ /localhost:7141/api/Notas
        [HttpGet]
        public async Task<IActionResult> ListarNotas()
        {

            var notas = await _service.ListarNotas();

            if (notas == null || !notas.Any())//verifica si hay algo o no (any)
            {
                return NotFound(new
                {
                    estado = 404,
                    nota = "no hay resultados",
                    fecha = DateOnly.FromDateTime(DateTime.Now)
                });
            }

            return Ok(new
            {
                estado = 200,
                nota = notas,
                fecha = DateOnly.FromDateTime(DateTime.Now)
            });




        }


        //https:/ /localhost:7141/api/Notas
        [HttpPost]
        public async Task<IActionResult> CrearNota([FromBody] CrearNotaDTO dto)
        {
            var nota = await _service.CrearNota(dto);

            var respuesta = new
            {
                estado = 0,
                mensaje = "",
                fecha = DateOnly.FromDateTime(DateTime.Now)
            };

            if (nota)
            {
                respuesta = new { estado = 200, mensaje = "Nota creada correctamente.", fecha = DateOnly.FromDateTime(DateTime.Now) };
                return Ok(respuesta);
            }
            else
            {
                respuesta = new { estado = 400, mensaje = "Error al crear.", fecha = DateOnly.FromDateTime(DateTime.Now) };
                return BadRequest(respuesta);
            }
        }



        [HttpGet("buscarFecha")]
        public async Task<IActionResult> BuscarNota([FromQuery] DateOnly fecha)
        {
            var resultados = await _service.BuscarNota(fecha);

            if (resultados == null || !resultados.Any())//verifica si hay algo o no (any)
            {
                return NotFound(new
                {
                    estado = 404,
                    nota = "no hay resultados",
                    fecha = DateOnly.FromDateTime(DateTime.Now)
                });
            }

            return Ok(new
            {
                estado = 200,
                nota = resultados,
                fecha = DateOnly.FromDateTime(DateTime.Now)
            });
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarNota(int id)
        {
            var eliminado = await _service.EliminarNota(id);

            if (!eliminado)
                return NotFound($"No se encontró la nota con id {id}");

            return Ok($"La nota con id {id} fue eliminada correctamente");
        }
    }
}
