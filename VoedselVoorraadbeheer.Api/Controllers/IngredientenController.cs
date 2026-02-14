using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VoedselVoorraadbeheer.Api.Models;
using VoedselVoorraadbeheer.Persistence.Entities;
using VoedselVoorraadbeheer.Persistence.Repositories.Interfaces;

namespace VoedselVoorraadbeheer.Api.Controllers
{
    [Route("api/[controller]")]
 //   [Authorize]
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
        public async Task<ActionResult<IEnumerable<GerechtIngredient>>> GetAll()
        {
            var ingredienten = await _ingredientenRepository.GetAllIngrediëntenAsync();
            if (!ingredienten.Success)
            {
                return NotFound(ingredienten.Errors);
            }
            return Ok(ingredienten.Data);
        }

        // GET: api/Ingrediënten/5
        [HttpGet("{id}")]
        public async Task<ActionResult<GerechtIngredient>> GetById(int id)
        {
            var ingrediënt = await _ingredientenRepository.GetIngrediëntByIdAsync(id);
            if (!ingrediënt.Success)
            {
                return NotFound(ingrediënt.Errors);
            }
            return Ok(ingrediënt.Data);
        }

        // POST: api/Ingrediënten
        [HttpPost]
        public async Task<ActionResult<GerechtIngredient>> Create([FromForm] GerechtIngredientRequestModel newIngrediëntRequest)
        {
            // Controleer of de waarde niet negatief is
            if (newIngrediëntRequest.Hoeveelheid <= 0)
            {
                return BadRequest(new { message = "De hoeveelheid van een ingrediënt mag niet null of negatief zijn." });
            }
            GerechtIngredient newIngredient = new GerechtIngredient{
                Hoeveelheid = newIngrediëntRequest.Hoeveelheid,
                Eenheid = newIngrediëntRequest.Eenheid,
                IsVerwijderd = newIngrediëntRequest.IsVerwijderd,
                GerechtId = newIngrediëntRequest.GerechtId,
                VoedselItemId = newIngrediëntRequest.VoedselItemId,
                
            };
            
            var createdIngrediënt = await _ingredientenRepository.AddIngrediëntAsync(newIngredient);


            return CreatedAtAction(nameof(GetById), new { id = createdIngrediënt.Data.Id }, createdIngrediënt.Data);
        }

        // PUT: api/Ingrediënten/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, GerechtIngredientRequestModel updatedIngrediëntRequest)
        {
            if (id != updatedIngrediëntRequest.Id)
            {
                return BadRequest(new { message = "Ongeldige gegevens. ID komt niet overeen." });
            }

            // Controleer of de waarde niet negatief is
            if (updatedIngrediëntRequest.Hoeveelheid <= 0)
            {
                return BadRequest(new { message = "De hoeveelheid van een ingrediënt mag niet null of negatief zijn." });
            }
            var gezochtIngredient = await _ingredientenRepository.GetIngrediëntByIdAsync(id);
            if (gezochtIngredient == null)
            {
                return BadRequest("Geen ingredient met Id {id}");
            }

            GerechtIngredient wijzigIngredient = new GerechtIngredient{
                Id = id,
                Hoeveelheid = updatedIngrediëntRequest.Hoeveelheid,
                Eenheid = updatedIngrediëntRequest.Eenheid,
                IsVerwijderd = updatedIngrediëntRequest.IsVerwijderd,
                GerechtId = updatedIngrediëntRequest.GerechtId,
                VoedselItemId = updatedIngrediëntRequest.VoedselItemId,
                
            };
            var resultUpdate = await _ingredientenRepository.UpdateIngrediëntAsync(wijzigIngredient);
            if (!resultUpdate.Success)
            {
                return NotFound();
            }

                return Ok($"Groep {resultUpdate.Data.Id} -  is aangepast naar {resultUpdate.Data.Hoeveelheid} {resultUpdate.Data.Eenheid}");
        }

        // DELETE: api/Ingrediënten/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _ingredientenRepository.GetIngrediëntByIdAsync(id);
            if (!result.Success)
            {
                return NotFound();
            }
            var resultWis =  await _ingredientenRepository.DeleteIngrediënt(id);


            return Ok($"Ingrediënt met Id {id} - {resultWis.Data.Hoeveelheid} {resultWis.Data.Eenheid} is verwijderd.");
        }
    }
}
