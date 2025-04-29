using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VoedselVoorraadbeheer.Persistence.Entities;
using VoedselVoorraadbeheer.Persistence.Repositories.DTOs;
using VoedselVoorraadbeheer.Persistence.Repositories.Interfaces;

namespace VoedselVoorraadbeheer.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VoedselVoorraadController : ControllerBase
    {
        private readonly IVoedselVoorraadRepository _voedselVoorraadRepository;

        public VoedselVoorraadController(IVoedselVoorraadRepository repo)
        {
            _voedselVoorraadRepository = repo;
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<VoedselVoorraad>>> GetAllVoedselsAsync()
        {
            var voedsels = await _voedselVoorraadRepository.GetAllVoedselsAsync();
            return Ok(voedsels);
        }

        [HttpGet("Vervallijst")]
        public async Task<ActionResult<IEnumerable<VoedselVoorraad>>> GetTop5VoedselsBijnaVervalAsync()
        {
            var voedsels = await _voedselVoorraadRepository.GetTop5VoedselsBijnaVervalAsync();
            return Ok(voedsels);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<VoedselVoorraadDto>> GetVoedselById(int id)
        {
            var voedsel = await _voedselVoorraadRepository.GetVoedselByIdAsync(id);

            if (voedsel == null)
            {
                return NotFound($"Voedsel met ID {id} niet gevonden.");
            }

            return Ok(voedsel); 

        }

        [HttpGet("{id}/sum")]
        public async Task<ActionResult<VoedselVoorraadDto>> GetVoedselByVoedselItemIdAsync(int id)
        {
            var voedsels = await _voedselVoorraadRepository.GetVoedselByVoedselItemIdAsync(id);
            return Ok(voedsels);

        }


        [HttpPost]
        public ActionResult<VoedselVoorraad> AddVoedsel([FromBody] VoedselVoorraad voedsel)
        {
            if (voedsel.Hoeveelheid <= 0)
            {
                return BadRequest("De hoeveelheid moet een positief getal zijn.");
            }

            voedsel.DatumInVoorraad = DateTime.Now;

            var result = _voedselVoorraadRepository.AddVoedsel(voedsel);
            if (!result)
            {
                return BadRequest("Voedsel bestaat al of de gegevens zijn ongeldig.");
            }

            return CreatedAtAction(nameof(GetVoedselById), new { id = voedsel.Id }, voedsel);
        }

        [HttpPut("{id}")]
        public ActionResult UpdateVoedsel(int id, [FromBody] VoedselVoorraad voedsel)
        {
            if (voedsel.Hoeveelheid < 0)
            {
                return BadRequest("De hoeveelheid moet null of een positief getal zijn.");
            }

            var result = _voedselVoorraadRepository.UpdateVoedsel(id, voedsel);
            if (!result)
            {
                return NotFound($"Voedsel met ID {id} niet gevonden.");
            }

            return NoContent();
        }

        // DELETE: api/Voedsel/{id}
        [HttpDelete("{id}")]
        public ActionResult DeleteVoedsel(int id)
        {
            var result = _voedselVoorraadRepository.DeleteVoedsel(id);
            if (!result)
            {
                return NotFound($"Voedsel met ID {id} niet gevonden.");
            }

            return NoContent();
        }

        [HttpGet("GerechtenMetTop5Voedsels")]
        public async Task<ActionResult<IEnumerable<GerechtDto>>> GetGerechtenMetTop5VoedselsAsync()
        {

            var top5Voedsels = await _voedselVoorraadRepository.GetTop5VoedselsBijnaVervalAsync();

            if (top5Voedsels == null || !top5Voedsels.Any())
            {
                return NotFound("Geen bijna vervallen voedingsmiddelen gevonden.");
            }

 
            var gerechten = await _voedselVoorraadRepository.GetGerechtenMetTop5VoedselsAsync(top5Voedsels);

            if (gerechten == null || !gerechten.Any())
            {
                return NotFound("Geen gerechten gevonden met de top 5 voedingsmiddelen.");
            }

            return Ok(gerechten);
        }

        [HttpGet("GerechtenMetVoedselItem/{voedselItemId}")]
        public async Task<ActionResult<IEnumerable<GerechtDto>>> GetGerechtenMetVoedselItem(int voedselItemId)
        {
            var gerechten = await _voedselVoorraadRepository.GetGerechtenMetVoedselItemAsync(voedselItemId);

            if (gerechten == null || !gerechten.Any())
            {
                return NotFound($"Geen gerechten gevonden die het voedselitem met ID {voedselItemId} gebruiken.");
            }

            return Ok(gerechten);
        }
    }
}
