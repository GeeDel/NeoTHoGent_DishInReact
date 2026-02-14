using System.Security.Cryptography;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VoedselVoorraadbeheer.Api.Models;
using VoedselVoorraadbeheer.Persistence.Entities;
using VoedselVoorraadbeheer.Persistence.Repositories.DTOs;
using VoedselVoorraadbeheer.Persistence.Repositories.Interfaces;

namespace VoedselVoorraadbeheer.Api.Controllers
{
    [Route("api/[controller]")]
  //  [Authorize]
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
            var voorraad = await _voedselVoorraadRepository.GetAllVoorraadAsync();
            if(!voorraad.Success)
            {
                return NotFound(voorraad.Errors);

            }
            var  host = Request.Host;
            var request = Request.Scheme;
            foreach(VoedselVoorraadDto v in voorraad.Data) {
                v.FotoBestandsnaam = $"{request}://{host}/Afbeeldingen/{v.FotoBestandsnaam}";
            }
            return Ok(voorraad.Data);
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<VoedselVoorraadDto>> GetVoedselById(int id)
        {
            var voorraad = await _voedselVoorraadRepository.GetVoorraadByIdAsync(id);
            if(!voorraad.Success)
            {
                return NotFound(voorraad.Errors);

            }
            var  host = Request.Host;
            var request = Request.Scheme;
            voorraad.Data.FotoBestandsnaam = $"{request}://{host}/Afbeeldingen/{voorraad.Data.FotoBestandsnaam}";
                
            return Ok(voorraad.Data);

        }


        [HttpGet("Vervallijst")]
        public async Task<ActionResult<IEnumerable<VoedselVoorraadDto>>> GetTop5VoedselsBijnaVervalAsync()
        {
            var voorraad = await _voedselVoorraadRepository.GetTop5VoorraadBijnaVervalAsync();
            if (voorraad == null)
            {
                return NotFound();

            }
            var host = Request.Host;
            var request = Request.Scheme;
            foreach(VoedselVoorraadDto v in voorraad) {
                v.FotoBestandsnaam = $"{request}://{host}/Afbeeldingen/{v.FotoBestandsnaam}";
            }
            return Ok(voorraad);
        }

        [HttpGet("{id}/sum")]
        public async Task<ActionResult<VoedselVoorraadDto>> GetVoedselByVoedselItemIdAsync(int id)
        {
            var voedsels = await _voedselVoorraadRepository.GetVoedselByVoedselItemIdAsync(id);
            return Ok(voedsels);

        }


        [HttpPost]
        public async Task<ActionResult<VoedselVoorraad>> AddVoedselAsync([FromForm] VoorraadRequestModel voorraadRequest)
        {
            if (voorraadRequest.Hoeveelheid <= 0)
            {
                return BadRequest("De hoeveelheid moet een positief getal zijn.");
            }

            VoedselVoorraad newVoorraad = new VoedselVoorraad{
                Hoeveelheid = voorraadRequest.Hoeveelheid,
                DatumInVoorraad = DateTime.Now,
                Houdbaarheidsdatum = DateTime.Now.AddYears(10),
                IsVerwijderd = voorraadRequest.IsVerwijderd,
                VoedselItemId = voorraadRequest.VoedselItemId,
                FotoLink= "_"
            };

            var  result = await _voedselVoorraadRepository.AddVoorraadAsync(newVoorraad);
            if (!result.Success)
            {
                return BadRequest(result.Errors);
            }

            return CreatedAtAction(nameof(GetVoedselById), new { id = result.Data.Id }, result.Data);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateVoedsel(int id, [FromBody] VoorraadRequestModel voorraadRequest)
        {
            if (voorraadRequest.Hoeveelheid < 0)
            {
                return BadRequest("De hoeveelheid moet null of een positief getal zijn.");
            }
            VoedselVoorraad updVoorraad = new VoedselVoorraad{
                Id = id,
                Hoeveelheid = voorraadRequest.Hoeveelheid,
                DatumInVoorraad = DateTime.Now,
                Houdbaarheidsdatum = DateTime.Now.AddYears(10),
                IsVerwijderd = voorraadRequest.IsVerwijderd,
                VoedselItemId = voorraadRequest.VoedselItemId
            };
            var result = await _voedselVoorraadRepository.UpdateVoorraadAsync(id, updVoorraad);
            if (!result.Success)
            {
                return NotFound($"Voedsel met ID {id} niet gevonden.");
            }

            return Ok($"Voorraad gewijzigd {result.Data.Id} - {result.Data.Hoeveelheid} is aangepast");
        }

        // DELETE: api/Voedsel/{id}
        [HttpDelete("{id}")]
        public ActionResult DeleteVoedsel(int id)
        {
            var result = _voedselVoorraadRepository.DeleteVoorraad(id);
            if (result==null)
            {
                return NotFound($"Voedsel met ID {id} niet gevonden.");
            }

            return NoContent();
        }

        [HttpGet("GerechtenMetTop5Voedsels")]
        public async Task<ActionResult<IEnumerable<GerechtDto>>> GetGerechtenMetTop5VoedselsAsync()
        {

            var top5Voedsels = await _voedselVoorraadRepository.GetTop5VoorraadBijnaVervalAsync();

            if (top5Voedsels == null || !top5Voedsels.Any())
            {
                return NotFound("Geen bijna vervallen voedingsmiddelen gevonden.");
            }

 
            var gerechten = await _voedselVoorraadRepository.GetGerechtenMetTop5VoedselsAsync(top5Voedsels);

            if (gerechten == null || !gerechten.Any())
            {
                return NotFound("Geen gerechten gevonden met de top 5 voedingsmiddelen.");
            }
            var  host = Request.Host;
            var request = Request.Scheme;
           foreach(GerechtDto g in gerechten) {
            g.FotoBestandsnaam = $"{request}://{host}/Afbeeldingen/{g.FotoBestandsnaam}";
                foreach(GerechtIngredientDto  gi in g.GerechtIngredienten){
                    gi.VoedselItem.FotoBestandsnaam =  $"{request}://{host}/Afbeeldingen/{gi.VoedselItem.FotoBestandsnaam}";
                }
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
            var  host = Request.Host;
            var request = Request.Scheme;
            foreach (MaakGerechtDto g in gerechten) {
                g.FotoBestandsnaam = $"{request}://{host}/Afbeeldingen/{g.FotoBestandsnaam}";
            }
            return Ok(gerechten);
        }
    }
}
