using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VoedselVoorraadbeheer.Persistence.Entities;
using VoedselVoorraadbeheer.Persistence.Repositories.Interfaces;

namespace VoedselVoorraadbeheer.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IngredientenController : ControllerBase
    {
                private readonly IGerechtIngredientRepository _ingredientenRepository;

        public IngredientenController(IGerechtIngredientRepository ingredientenRepository)
        {
            _ingredientenRepository = ingredientenRepository;
        }

        // GET: api/Ingrediënten
        [HttpGet]
        public ActionResult<IEnumerable<GerechtIngredient>> GetAll()
        {
            return Ok(_ingredientenRepository.GetAllIngrediënten());
        }

        // GET: api/Ingrediënten/5
        [HttpGet("{id}")]
        public ActionResult<GerechtIngredient> GetById(int id)
        {
            var ingrediënt = _ingredientenRepository.GetIngrediëntById(id);
            if (ingrediënt == null)
            {
                return NotFound();
            }
            return Ok(ingrediënt);
        }

        // POST: api/Ingrediënten
        [HttpPost]
        public ActionResult<GerechtIngredient> Create(GerechtIngredient newIngrediënt)
        {
            // Controleer of de waarde niet negatief is
            if (newIngrediënt.Hoeveelheid <= 0)
            {
                return BadRequest(new { message = "De hoeveelheid van een ingrediënt mag niet null of negatief zijn." });
            }

            var createdIngrediënt = _ingredientenRepository.AddIngrediënt(newIngrediënt);
            return CreatedAtAction(nameof(GetById), new { id = createdIngrediënt.Id }, createdIngrediënt);
        }

        // PUT: api/Ingrediënten/5
        [HttpPut("{id}")]
        public IActionResult Update(int id, GerechtIngredient updatedIngrediënt)
        {
            if (id != updatedIngrediënt.Id)
            {
                return BadRequest(new { message = "Ongeldige gegevens. ID komt niet overeen." });
            }

            // Controleer of de waarde niet negatief is
            if (updatedIngrediënt.Hoeveelheid <= 0)
            {
                return BadRequest(new { message = "De hoeveelheid van een ingrediënt mag niet null of negatief zijn." });
            }

            var result = _ingredientenRepository.UpdateIngrediënt(updatedIngrediënt);
            if (!result)
            {
                return NotFound();
            }

            return NoContent();
        }

        // DELETE: api/Ingrediënten/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var result = _ingredientenRepository.DeleteIngrediënt(id);
            if (!result)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
