using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClienteApi.Data;
using ClienteApi.Models;
using ClienteApi.DTOs;

namespace ClienteApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class ClientesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ClientesController> _logger;

        public ClientesController(ApplicationDbContext context, ILogger<ClientesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Obtiene todos los clientes
        /// </summary>
        /// <returns>Lista de clientes</returns>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ClienteResponseDto>), 200)]
        public async Task<ActionResult<IEnumerable<ClienteResponseDto>>> GetClientes()
        {
            try
            {
                var clientes = await _context.Clientes
                    .Select(c => new ClienteResponseDto
                    {
                        Id = c.Id,
                        Nombre = c.Nombre,
                        CorreoElectronico = c.CorreoElectronico,
                        Telefono = c.Telefono,
                        FechaCreacion = c.FechaCreacion,
                        FechaActualizacion = c.FechaActualizacion
                    })
                    .ToListAsync();

                return Ok(clientes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener la lista de clientes");
                return StatusCode(500, new { error = "Error interno del servidor" });
            }
        }

        /// <summary>
        /// Obtiene un cliente por ID
        /// </summary>
        /// <param name="id">ID del cliente</param>
        /// <returns>Cliente encontrado</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ClienteResponseDto), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<ClienteResponseDto>> GetCliente(int id)
        {
            try
            {
                var cliente = await _context.Clientes.FindAsync(id);

                if (cliente == null)
                {
                    return NotFound(new { error = "Cliente no encontrado" });
                }

                var clienteDto = new ClienteResponseDto
                {
                    Id = cliente.Id,
                    Nombre = cliente.Nombre,
                    CorreoElectronico = cliente.CorreoElectronico,
                    Telefono = cliente.Telefono,
                    FechaCreacion = cliente.FechaCreacion,
                    FechaActualizacion = cliente.FechaActualizacion
                };

                return Ok(clienteDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener el cliente con ID {ClienteId}", id);
                return StatusCode(500, new { error = "Error interno del servidor" });
            }
        }

        /// <summary>
        /// Crea un nuevo cliente
        /// </summary>
        /// <param name="clienteDto">Datos del cliente a crear</param>
        /// <returns>Cliente creado</returns>
        [HttpPost]
        [ProducesResponseType(typeof(ClienteResponseDto), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(409)]
        public async Task<ActionResult<ClienteResponseDto>> CreateCliente(ClienteCreateDto clienteDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Verificar si ya existe un cliente con el mismo correo
                var existeCliente = await _context.Clientes
                    .AnyAsync(c => c.CorreoElectronico == clienteDto.CorreoElectronico);

                if (existeCliente)
                {
                    return Conflict(new { error = "Ya existe un cliente con este correo electrónico" });
                }

                var cliente = new Cliente
                {
                    Nombre = clienteDto.Nombre,
                    CorreoElectronico = clienteDto.CorreoElectronico,
                    Telefono = clienteDto.Telefono,
                    FechaCreacion = DateTime.UtcNow
                };

                _context.Clientes.Add(cliente);
                await _context.SaveChangesAsync();

                var responseDto = new ClienteResponseDto
                {
                    Id = cliente.Id,
                    Nombre = cliente.Nombre,
                    CorreoElectronico = cliente.CorreoElectronico,
                    Telefono = cliente.Telefono,
                    FechaCreacion = cliente.FechaCreacion,
                    FechaActualizacion = cliente.FechaActualizacion
                };

                return CreatedAtAction(nameof(GetCliente), new { id = cliente.Id }, responseDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear el cliente");
                return StatusCode(500, new { error = "Error interno del servidor" });
            }
        }

        /// <summary>
        /// Actualiza completamente un cliente
        /// </summary>
        /// <param name="id">ID del cliente</param>
        /// <param name="clienteDto">Nuevos datos del cliente</param>
        /// <returns>Cliente actualizado</returns>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ClienteResponseDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(409)]
        public async Task<ActionResult<ClienteResponseDto>> UpdateCliente(int id, ClienteCreateDto clienteDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var cliente = await _context.Clientes.FindAsync(id);
                if (cliente == null)
                {
                    return NotFound(new { error = "Cliente no encontrado" });
                }

                // Verificar si el correo ya existe en otro cliente
                var existeOtroCliente = await _context.Clientes
                    .AnyAsync(c => c.CorreoElectronico == clienteDto.CorreoElectronico && c.Id != id);

                if (existeOtroCliente)
                {
                    return Conflict(new { error = "Ya existe otro cliente con este correo electrónico" });
                }

                cliente.Nombre = clienteDto.Nombre;
                cliente.CorreoElectronico = clienteDto.CorreoElectronico;
                cliente.Telefono = clienteDto.Telefono;
                cliente.FechaActualizacion = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                var responseDto = new ClienteResponseDto
                {
                    Id = cliente.Id,
                    Nombre = cliente.Nombre,
                    CorreoElectronico = cliente.CorreoElectronico,
                    Telefono = cliente.Telefono,
                    FechaCreacion = cliente.FechaCreacion,
                    FechaActualizacion = cliente.FechaActualizacion
                };

                return Ok(responseDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar el cliente con ID {ClienteId}", id);
                return StatusCode(500, new { error = "Error interno del servidor" });
            }
        }

        /// <summary>
        /// Actualiza parcialmente un cliente
        /// </summary>
        /// <param name="id">ID del cliente</param>
        /// <param name="clienteDto">Campos a actualizar</param>
        /// <returns>Cliente actualizado</returns>
        [HttpPatch("{id}")]
        [ProducesResponseType(typeof(ClienteResponseDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(409)]
        public async Task<ActionResult<ClienteResponseDto>> PatchCliente(int id, ClienteUpdateDto clienteDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var cliente = await _context.Clientes.FindAsync(id);
                if (cliente == null)
                {
                    return NotFound(new { error = "Cliente no encontrado" });
                }

                // Verificar si el correo ya existe en otro cliente (solo si se está actualizando)
                if (!string.IsNullOrEmpty(clienteDto.CorreoElectronico))
                {
                    var existeOtroCliente = await _context.Clientes
                        .AnyAsync(c => c.CorreoElectronico == clienteDto.CorreoElectronico && c.Id != id);

                    if (existeOtroCliente)
                    {
                        return Conflict(new { error = "Ya existe otro cliente con este correo electrónico" });
                    }
                }

                // Actualizar solo los campos proporcionados
                if (!string.IsNullOrEmpty(clienteDto.Nombre))
                    cliente.Nombre = clienteDto.Nombre;

                if (!string.IsNullOrEmpty(clienteDto.CorreoElectronico))
                    cliente.CorreoElectronico = clienteDto.CorreoElectronico;

                if (!string.IsNullOrEmpty(clienteDto.Telefono))
                    cliente.Telefono = clienteDto.Telefono;

                cliente.FechaActualizacion = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                var responseDto = new ClienteResponseDto
                {
                    Id = cliente.Id,
                    Nombre = cliente.Nombre,
                    CorreoElectronico = cliente.CorreoElectronico,
                    Telefono = cliente.Telefono,
                    FechaCreacion = cliente.FechaCreacion,
                    FechaActualizacion = cliente.FechaActualizacion
                };

                return Ok(responseDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar parcialmente el cliente con ID {ClienteId}", id);
                return StatusCode(500, new { error = "Error interno del servidor" });
            }
        }

        /// <summary>
        /// Elimina un cliente
        /// </summary>
        /// <param name="id">ID del cliente a eliminar</param>
        /// <returns>Confirmación de eliminación</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeleteCliente(int id)
        {
            try
            {
                var cliente = await _context.Clientes.FindAsync(id);
                if (cliente == null)
                {
                    return NotFound(new { error = "Cliente no encontrado" });
                }

                _context.Clientes.Remove(cliente);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar el cliente con ID {ClienteId}", id);
                return StatusCode(500, new { error = "Error interno del servidor" });
            }
        }
    }
}
