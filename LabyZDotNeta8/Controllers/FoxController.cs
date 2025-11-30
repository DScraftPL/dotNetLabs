using LabyZDotNeta8.Data;
using LabyZDotNeta8.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LabyZDotNeta8.Controllers
{
    [Route("api/fox")]
    [ApiController]
    public class FoxController : ControllerBase
    {
        private readonly IFoxesRepository _foxesRepository;

        // Konstruktor z wstrzykiwaniem zależności
        public FoxController(IFoxesRepository foxesRepository)
        {
            _foxesRepository = foxesRepository;
        }

        // GET: api/Fox
        // Zwraca listę wszystkich lisów
        [HttpGet]
        public IEnumerable<Fox> Get()
        {
            return _foxesRepository.GetAll();
        }

        // GET: api/Fox/5
        // Zwraca określony obiekt po podanym identyfikatorze
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var fox = _foxesRepository.Get(id);

            if (fox == null)
            {
                return NotFound();
            }

            return Ok(fox);
        }

        // POST: api/Fox
        // Dodawanie nowego lisa
        [HttpPost]
        public IActionResult Post([FromBody] Fox fox)
        {
            _foxesRepository.Add(fox);
            return CreatedAtAction(nameof(Get), new { id = fox.Id }, fox);
        }

        [HttpPut("love/{id}")]
        public IActionResult Love(int id)
        {
            var fox = _foxesRepository.Get(id);
            if (fox == null)
                return NotFound();
            fox.Loves++;
            _foxesRepository.Update(id, fox);
            return Ok(fox);
        }
    }
}