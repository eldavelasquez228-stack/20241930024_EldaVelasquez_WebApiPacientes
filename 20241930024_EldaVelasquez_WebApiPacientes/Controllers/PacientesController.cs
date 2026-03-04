using Microsoft.AspNetCore.Mvc;
using _20241930024_EldaVelasquez_WebApiPacientes.Models;
using _20241930024_EldaVelasquez_WebApiPacientes.Services;

namespace _20241930024_EldaVelasquez_WebApiPacientes.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PacientesController : ControllerBase
    {
        private readonly IPacienteAppService _appService;

        public PacientesController(IPacienteAppService appService)
        {
            _appService = appService;
        }

        [HttpGet]
        public ActionResult<List<Paciente>> GetAll() => Ok(_appService.ListarPacientes());

        [HttpGet("{id}")]
        public ActionResult<Paciente> GetById(int id)
        {
            var paciente = _appService.ObtenerPorId(id);
            return paciente == null ? NotFound("Paciente no encontrado") : Ok(paciente);
        }

        [HttpPost]
        public ActionResult Create([FromBody] Paciente paciente)
        {
            try
            {
                _appService.Agregar(paciente);
                return Ok("Paciente registrado exitosamente.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        public ActionResult Update([FromBody] Paciente paciente)
        {
            try
            {
                _appService.Modificar(paciente);
                return Ok("Paciente actualizado.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            _appService.Eliminar(id);
            return Ok("Paciente eliminado.");
        }
    }
}