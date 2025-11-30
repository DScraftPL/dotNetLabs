using LabyZDotNeta8.Data;
using LabyZDotNeta8.Models;
using LabyZDotNeta8.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LabyZDotNeta8.Controllers
{
    [Route("api/fox")]
    [ApiController]
    public class FoxController : ControllerBase
    {

        private readonly FoxService _foxService;

        public FoxController(FoxService foxService)
        {
            _foxService = foxService;
        }

        // GET: api/Fox
        // Zwraca listę wszystkich lisów
        [HttpGet]
        public IActionResult Get()
        {
            return _foxService.GetAll();
        }

        // GET: api/Fox/5
        // Zwraca określony obiekt po podanym identyfikatorze
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            return _foxService.Get(id);
        }

        // POST: api/Fox
        // Dodawanie nowego lisa
        [HttpPost]
        [Authorize]
        public IActionResult Post([FromBody] Fox fox)
        {
            return _foxService.Add(fox);
        }

        [HttpPut("love/{id}")]
        public IActionResult Love(int id)
        {
            return _foxService.Love(id);
        }

        [HttpPut("hate/{id}")]
        public IActionResult Hate(int id)
        {
            return _foxService.Hate(id);
        }
    }
}