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

        [HttpPost("add_dummy")]
        public async Task<ActionResult<Name>> AddDummy()
        {

            var names = new List<Name>
            {
                new Name { FirstName = "Yael", LastName = "Cohen", Email = "yael.cohen@example.com" },
                new Name { FirstName = "Eli", LastName = "Levi", Email = "eli.levi@example.com" },
                new Name { FirstName = "Tamar", LastName = "Ben-David", Email = "tamar.bendavid@example.com" },
                new Name { FirstName = "Noam", LastName = "Shalev", Email = "noam.shalev@example.com" },
                new Name { FirstName = "Roni", LastName = "Barak", Email = "roni.barak@example.com" },
                new Name { FirstName = "Lior", LastName = "Peretz", Email = "lior.peretz@example.com" },
                new Name { FirstName = "Michal", LastName = "Levi", Email = "michal.levi@example.com" },
                new Name { FirstName = "Itai", LastName = "Cohen", Email = "itai.cohen@example.com" },
                new Name { FirstName = "Shira", LastName = "Azoulay", Email = "shira.azoulay@example.com" },
                new Name { FirstName = "Yonatan", LastName = "Biton", Email = "yonatan.biton@example.com" }
            };

            var created = await _repository.AddRangeAsync(names);
            return CreatedAtAction(nameof(GetById), names.Select(n => n.Id).ToList(), new {});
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
