using Elek.Application.Services.Alumnos;
using Elek.Application.Services.Alumnos.DTO;
using Elek.Application.Services.Escuelas.DTO;
using Elek.Application.Services.Profesores;
using Elek.Application.Services.Profesores.DTO;
using Elek.Presentation.Api.Contracts.Alumnos;
using Elek.Presentation.Api.Contracts.Profesores;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Elek.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AlumnosController : Controller
    {
        private readonly IAlumnoService _alumnoService;
        public AlumnosController(IAlumnoService alumnoService)
        {
            _alumnoService = alumnoService;
        }
        // GET: api/<AlumnosController>
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            try
            {
                var alumno = await _alumnoService.ObtenAlumnos();
                List<AlumnoResponse> alumnoResponse = alumno.Select(p => (AlumnoResponse)p).ToList();
                return Ok(alumnoResponse);
            }
            catch (Exception)
            {
                // Log the exception (you can use a logging framework here)
                return StatusCode(500, "An error occurred while retrieving alumnos.");
            }
        }

        // GET api/<ProfesoresController>/5
        [HttpGet("{uuid}")]
        public async Task<IActionResult> Get(Guid uuid)
        {
            try
            {
                AlumnoResponse alumnoResponse = await _alumnoService.ObtenAlumno(uuid);
                return Ok(alumnoResponse);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception)
            {
                // Log the exception (you can use a logging framework here)
                return StatusCode(500, "An error occurred while retrieving schools.");
            }
        }

        // POST api/<ProfesoresController>
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] AlumnoRequest alumnoRequest)
        {
            try
            {
                AlumnoDTO alumnoDTO = alumnoRequest;
                AlumnoResponse alumnoResponse = await _alumnoService.CrearAlumno(alumnoDTO);
                return Created("", alumnoResponse);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    ex.Message
                });
            }
            catch (SqlException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    ex.Message
                });
            }
            catch (Exception)
            {
                // Log the exception (you can use a logging framework here)
                return StatusCode(500, "An error occurred while retrieving professors.");
            }
        }

        // PUT api/<ProfesoresController>/5
        [HttpPut("{uuid}")]
        public async Task<IActionResult> Put(Guid uuid, [FromBody] AlumnoRequest alumnoRequest)
        {
            try
            {
                if (uuid == Guid.Empty)
                {
                    return BadRequest("Invalid UUID provided.");
                }
                if (alumnoRequest == null)
                {
                    return BadRequest("Alumno data is required.");
                }
                AlumnoDTO alumnoDTO = alumnoRequest;
                alumnoDTO.Uuid = uuid; // Ensure the UUID is set from the route parameter
                AlumnoResponse alumnoResponse = await _alumnoService.ActualizaAlumno(alumnoDTO);
                return Ok(alumnoResponse);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    ex.Message
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (SqlException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    ex.Message
                });
            }
            catch (Exception)
            {
                // Log the exception (you can use a logging framework here)
                return StatusCode(500, "An error occurred while updating the school.");
            }
        }

        // PATCH api/<ProfesoresController>/5
        [HttpPatch("name/{uuid}")]
        public async Task<IActionResult> PatchName(Guid uuid, [FromBody] string nombre)
        {
            try
            {
                if (uuid == Guid.Empty)
                {
                    return BadRequest("Invalid UUID provided.");
                }
                if (nombre == null)
                {
                    return BadRequest("nombre is required.");
                }
                AlumnoDTO alumnoDTO = new AlumnoDTO
                {
                    Nombre = nombre,
                    Uuid = uuid
                };
                AlumnoResponse alumnoResponse = await _alumnoService.ActualizaNombreAlumno(alumnoDTO);
                return Ok(alumnoResponse);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    ex.Message
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (SqlException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    ex.Message
                });
            }
            catch (Exception)
            {
                // Log the exception (you can use a logging framework here)
                return StatusCode(500, "An error occurred while updating the school.");
            }
        }
        // PATCH api/<ProfesoresController>/5
        [HttpPatch("lastName/{uuid}")]
        public async Task<IActionResult> PatchApellido(Guid uuid, [FromBody] string apellido)
        {
            try
            {
                if (uuid == Guid.Empty)
                {
                    return BadRequest("Invalid UUID provided.");
                }
                if (apellido == null)
                {
                    return BadRequest("description is required.");
                }
                AlumnoDTO alumnoDTO = new AlumnoDTO
                {
                    Apellido = apellido,
                    Uuid = uuid
                };
                AlumnoResponse alumnoResponse = await _alumnoService.ActualizaApellidoAlumno(alumnoDTO);
                return Ok(alumnoResponse);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    ex.Message
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (SqlException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    ex.Message
                });
            }
            catch (Exception)
            {
                // Log the exception (you can use a logging framework here)
                return StatusCode(500, "An error occurred while updating the school.");
            }
        }
        // PATCH api/<ProfesoresController>/5
        [HttpPatch("fechaNacimiento/{uuid}")]
        public async Task<IActionResult> PatchFechaNacimiento(Guid uuid, [FromBody] DateTime fechaNacimiento)
        {
            try
            {
                if (uuid == Guid.Empty)
                {
                    return BadRequest("Invalid UUID provided.");
                }
                if (fechaNacimiento == default)
                {
                    return BadRequest("description is required.");
                }
                AlumnoDTO alumnoDTO = new AlumnoDTO
                {
                    FechaNacimiento = fechaNacimiento,
                    Uuid = uuid
                };
                AlumnoResponse alumnoResponse = await _alumnoService.ActualizaFechaNacimientoAlumno(alumnoDTO);
                return Ok(alumnoResponse);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    ex.Message
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (SqlException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    ex.Message
                });
            }
            catch (Exception)
            {
                // Log the exception (you can use a logging framework here)
                return StatusCode(500, "An error occurred while updating the school.");
            }
        }
        // PATCH api/<ProfesoresController>/5
        [HttpPatch("escuela/{uuid}")]
        public async Task<IActionResult> PatchEscuela(Guid uuid, [FromBody] Guid uuidEscuela)
        {
            try
            {
                if (uuid == Guid.Empty)
                {
                    return BadRequest("Invalid UUID provided.");
                }
                if (uuidEscuela == Guid.Empty)
                {
                    return BadRequest("description is required.");
                }
                AlumnoDTO alumnoDTO = new AlumnoDTO
                {
                    Uuid = uuid,
                    escuela = new EscuelaDTO { UUID = uuidEscuela }
                };

                AlumnoResponse alumnoResponse = await _alumnoService.ActualizaEscuelaAlumno(alumnoDTO);
                return Ok(alumnoResponse);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    ex.Message
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (SqlException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    ex.Message
                });
            }
            catch (Exception)
            {
                // Log the exception (you can use a logging framework here)
                return StatusCode(500, "An error occurred while updating the school.");
            }
        }

        // DELETE api/<ProfesoresController>/5
        [HttpDelete("{uuid}")]
        public async Task<IActionResult> Delete(Guid uuid)
        {
            try
            {
                if (uuid == Guid.Empty)
                {
                    return BadRequest("Invalid UUID provided.");
                }
                AlumnoResponse alumnoResponse = await _alumnoService.EliminaAlumno(uuid);
                return Ok(alumnoResponse);
            }
            catch (SqlException ex) when (ex.Number == 50003)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (SqlException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    ex.Message
                });
            }
            catch (Exception)
            {
                // Log the exception (you can use a logging framework here)
                return StatusCode(500, "An error occurred while deleting the profesor.");
            }
        }
    }
}
