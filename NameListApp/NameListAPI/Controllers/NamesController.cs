using Microsoft.AspNetCore.Mvc;
using NameListAPI.Data;
using NameListAPI.Models;

namespace NameListAPI.Controllers
{
    [ApiController]
    [Route("api/names")]
    public class NamesController : ControllerBase
    {
        private readonly INameRepository _repository;

        public NamesController(INameRepository repository)
        {
            _repository = repository;
        }

        [HttpGet("adddd")]
        public async Task<ActionResult<Name>> Addbyget()
        {
            var name = new Name
            {
                FirstName = "dfdf",
                LastName = "ggggg"
            };
            var created = await _repository.AddAsync(name);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Name>>> GetAll()
        {
            var names = await _repository.GetAllAsync();
            // var names = new List<Dictionary<string, string>>
            // {
            //     new() {
            //         {"Id", "Moshe"},
            //         {"FirstName", "dfdf"},
            //         {"LastName", "ggggg"}
            //     }
            // };
            return Ok(names);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Name>> GetById(int id)
        {
            var name = await _repository.GetByIdAsync(id);
            if (name == null)
                return NotFound();
            
            return Ok(name);
        }

        [HttpPost]
        public async Task<ActionResult<Name>> Create([FromBody] Name name)
        {
            if (string.IsNullOrWhiteSpace(name.FirstName) || string.IsNullOrWhiteSpace(name.LastName))
                return BadRequest("FirstName and LastName are required");
            var newName = new Name
            {
                FirstName = name.FirstName,
                LastName = name.LastName,
                Email = name.Email
            };
            var created = await _repository.AddAsync(newName);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Name>> Update(int id, [FromBody] Name name)
        {
            if (string.IsNullOrWhiteSpace(name.FirstName) || string.IsNullOrWhiteSpace(name.LastName))
                return BadRequest("FirstName and LastName are required");

            var updated = await _repository.UpdateAsync(id, name);
            if (updated == null)
                return NotFound();

            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repository.DeleteAsync(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
