using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tipo_Datos.Data;
using Tipo_Datos.Models.Entidades;

namespace Tipo_Datos.Controllers.api
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientesApiController : ControllerBase
    {
        private readonly DatosDbContext _context;

        public ClientesApiController(DatosDbContext context)
        {
            _context = context;
        }

        // GET: api/ClientesApi
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ClientesModel>>> GetClientes()
        {
            return await _context.Clientes
        .Where(c => !c.isDelete) // Solo clientes no eliminados
        .ToListAsync();
        }

        // GET: api/ClientesApi/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ClientesModel>> GetClientesModel(int id)
        {
            var clientesModel = await _context.Clientes.FindAsync(id);

            if (clientesModel == null)
            {
                return NotFound();
            }

            return clientesModel;
        }

        // PUT: api/ClientesApi/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutClientesModel(int id, [FromBody] ClientesModel clientesModel)
        {
            try
            {
                // Validación básica
                if (id != clientesModel.Id)
                {
                    return BadRequest("ID no coincide");
                }

                // Obtener el cliente existente para preservar Create_At
                var clienteExistente = await _context.Clientes.FindAsync(id);
                if (clienteExistente == null)
                {
                    return NotFound();
                }

                // Preservar la fecha de creación original
                clientesModel.Create_At = clienteExistente.Create_At;

                // Actualizar solo la fecha de modificación
                clientesModel.Update_At = DateTime.Now;

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Copiar solo los campos editables (evita overposting)
                clienteExistente.Nombres = clientesModel.Nombres;
                clienteExistente.Email = clientesModel.Email;
                clienteExistente.Telefono = clientesModel.Telefono;
                clienteExistente.Direccion = clientesModel.Direccion;
                clienteExistente.Cedula_RUC = clientesModel.Cedula_RUC;
                clienteExistente.isDelete = clientesModel.isDelete;
                clienteExistente.Update_At = clientesModel.Update_At;

                // Marcar como modificado y guardar
                _context.Entry(clienteExistente).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                if (!ClientesModelExists(id))
                {
                    return NotFound();
                }
                else
                {
                    Console.WriteLine($"Error de concurrencia: {ex.Message}");
                    return StatusCode(500, new
                    {
                        Title = "Error de concurrencia",
                        Detail = "El registro fue modificado por otro usuario. Recargue los datos e intente nuevamente."
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar: {ex.Message}");
                return StatusCode(500, new
                {
                    Title = "Error interno al actualizar",
                    Detail = ex.Message
                });
            }
        }

        // POST: api/ClientesApi
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<ClientesModel>> PostClientesModel([FromBody] ClientesModel clientesModel)
        {
            try
            {
                // 1. Validación manual para campos requeridos
                if (string.IsNullOrEmpty(clientesModel.Nombres))
                    ModelState.AddModelError(nameof(clientesModel.Nombres), "El nombre es requerido");

                if (string.IsNullOrEmpty(clientesModel.Email))
                    ModelState.AddModelError(nameof(clientesModel.Email), "El email es requerido");

                if (string.IsNullOrEmpty(clientesModel.Telefono))
                    ModelState.AddModelError(nameof(clientesModel.Telefono), "El teléfono es requerido");

                if (string.IsNullOrEmpty(clientesModel.Cedula_RUC))
                    ModelState.AddModelError(nameof(clientesModel.Cedula_RUC), "El RUC es requerido");

                // 2. Validación del modelo completo
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // 3. Asignación de fechas automáticas
                clientesModel.Create_At = DateTime.Now;
                clientesModel.Update_At = DateTime.Now;
                clientesModel.isDelete = clientesModel.isDelete; // Valor por defecto

                // 4. Guardar en base de datos
                _context.Clientes.Add(clientesModel);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetClientesModel), new { id = clientesModel.Id }, clientesModel);
            }
            catch (Exception ex)
            {
                // Log del error
                Console.WriteLine($"Error al crear cliente: {ex.Message}");
                return StatusCode(500, new
                {
                    Title = "Error interno del servidor",
                    Detail = ex.Message
                });
            }
        }

        // DELETE: api/ClientesApi/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteClientesModel(int id)
        {
            var clientesModel = await _context.Clientes.FindAsync(id);
            if (clientesModel == null)
            {
                return NotFound();
            }

            _context.Clientes.Remove(clientesModel);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ClientesModelExists(int id)
        {
            return _context.Clientes.Any(e => e.Id == id);
        }

        // Nuevo endpoint para eliminación lógica
        [HttpPut("{id}/eliminar")]
        public async Task<IActionResult> EliminarLogicamente(int id)
        {
            try
            {
                var cliente = await _context.Clientes.FindAsync(id);
                if (cliente == null)
                {
                    return NotFound();
                }

                // Eliminación lógica
                if (!cliente.isDelete)
                {
                    return BadRequest("Este cliente no está marcado como eliminado");
                }

                _context.Clientes.Remove(cliente);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error eliminación lógica: {ex.Message}");
                return StatusCode(500, new
                {
                    Title = "Error al eliminar",
                    Detail = ex.Message
                });
            }
        }

        [HttpGet("todos")]
        public async Task<ActionResult<IEnumerable<ClientesModel>>> GetAllClientes()
        {
            return await _context.Clientes.ToListAsync(); // Incluye eliminados y no eliminados
        }

    }
}
