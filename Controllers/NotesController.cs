using Microsoft.AspNetCore.Mvc;
using uchebka1.Models;
using uchebka1.Repositories;
using uchebka1.Services;
using uchebka1.Models;
using uchebka1.Repositories;
using uchebka1.Services;

namespace uchebka1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotesController : ControllerBase
    {
        private readonly INoteService _service;
        private readonly INoteRepository _repository;

        public NotesController(INoteService service, INoteRepository repository)
        {
            _service = service;
            _repository = repository;
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_repository.GetAll());

        [HttpPost]
        public IActionResult Create(Note note)
        {
            _service.AddNote(note);
            return Ok(note);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(Guid id)
        {
            _repository.Remove(id);
            return NoContent();
        }
    }
}
