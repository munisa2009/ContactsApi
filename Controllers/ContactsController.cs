using ContactsApi.Dtos;
using ContactsApi.Models;
using ContactsApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace ContactsApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContactsController : ControllerBase
    {
        private readonly IContactService _contactService;

        public ContactsController(IContactService contactService)
        {
            _contactService = contactService;
        }

        // GET /api/contacts?page=1&limit=10&query=someName
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ContactDto>>> GetAll(
            [FromQuery] int page = 1,
            [FromQuery] int limit = 10,
            [FromQuery] string? query = null)
        {
            var contacts = await _contactService.GetAllAsync(page, limit, query);
            return Ok(contacts);
        }

        // GET /api/contacts/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<ContactDto>> GetById(Guid id)
        {
            var contact = await _contactService.GetByIdAsync(id);
            return Ok(contact);
        }

        // POST /api/contacts
        [HttpPost]
        public async Task<ActionResult<ContactDto>> Create([FromBody] CreateContactDto dto)
        {
            var created = await _contactService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // PUT /api/contacts/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateContactDto dto)
        {
            await _contactService.UpdateAsync(id, dto);
            return NoContent();
        }

        // PATCH /api/contacts/{id}
        [HttpPatch("{id}")]
        public async Task<IActionResult> Patch(Guid id, [FromBody] PatchContactDto dto)
        {
            await _contactService.PatchAsync(id, dto);
            return NoContent();
        }

        // DELETE /api/contacts/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _contactService.DeleteAsync(id);
            return NoContent();
        }
    }
}
