using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VoedselVoorraadbeheer.Api.Models;
using VoedselVoorraadbeheer.Persistence.Entities;
using VoedselVoorraadbeheer.Persistence.Repositories.DTOs;
using VoedselVoorraadbeheer.Persistence.Repositories.Interfaces;

namespace VoedselVoorraadbeheer.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GerechtenController : ControllerBase
    {
        private readonly IGerechtRepository _gerechtenRepository;
        private readonly IGerechtIngredientRepository _ingredientRepository;

        public GerechtenController(IGerechtRepository gerechtenRepository, IGerechtIngredientRepository ingredientRepository)
        {
            _gerechtenRepository = gerechtenRepository;
            _ingredientRepository = ingredientRepository;
        }

        // GET: api/gerechten
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Gerecht>>> GetAllGerechten()
        {
            var gerechten = await _gerechtenRepository.GetAllGerechtenAsync();

            if (gerechten == null)
            {
                return NotFound("Geen gerechten gevonden.");
            }
            return Ok(gerechten);
        }

        // GET: api/gerechten/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Gerecht>> GetGerechtById(int id)
        {
            var gerecht = await _gerechtenRepository.GetGerechtByIdAsync(id);

            if (gerecht == null)
            {
                return NotFound($"Gerecht met ID {id} niet gevonden.");
            }

            return Ok(gerecht);
        }

        // POST: api/gerechten
        [HttpPost]
        public async Task<ActionResult<Gerecht>> AddGerecht([FromBody] GerechtMultipartRequestModel gerecht)
        {
            if (gerecht == null)
            {
                return BadRequest("Geen input");
            }

   /*         var ingredienten =  _ingredientRepository.GetAllIngrediënten()
                  .Where(g => gerecht.IngredientenIds.Contains(g.Id)).ToList();
                  var x = ingredienten.FirstOrDefault();

    */
            Gerecht nieuw = new Gerecht{
                GerechtNaam = gerecht.GerechtNaam,
                GerechtPath = gerecht.GerechtPath,
                IsVerwijderd = gerecht.IsVerwijderd,
                FotoBestandsnaam = gerecht.FotoBestandsnaam
            };
            nieuw.GerechtPath = gerecht.GerechtPath?.Replace(" ", "").ToLower();
            nieuw.GerechtNaam = gerecht.GerechtNaam.Trim();//.ToLower();


            var result = await _gerechtenRepository.AddGerechtAsync(nieuw);

            if (!result.Success)
            {
                return BadRequest("Gerecht bestaat al.");
            }

            return CreatedAtAction(nameof(GetGerechtById), new { id = nieuw.Id }, gerecht);
        }

        // PUT: api/gerechten/{id}
        [HttpPut("{id:int}")]
        public async Task<ActionResult<Gerecht>> UpdateGerecht(int id, [FromBody] GerechtUpdateMultipartRequestModel gerecht)
        {
            var gezochtGerecht = await _gerechtenRepository.GetGerechtByIdAsync(id);
            if (gezochtGerecht == null)
            {
                return BadRequest("Geen gerecht met Id {id}");
            }
             Gerecht wijzig = new Gerecht{
                Id = id,
                GerechtNaam = gerecht.GerechtNaam,
                GerechtPath = gerecht.GerechtPath,
                IsVerwijderd = gerecht.IsVerwijderd
            };
            wijzig.GerechtPath = gerecht.GerechtPath?.Replace(" ", "").ToLower();
            wijzig.GerechtNaam = gerecht.GerechtNaam.Trim();//.ToLower();

            var resultUpdate = await _gerechtenRepository.UpdateGerechtAsync(id, wijzig);
          if (resultUpdate.Success)
            {
                return Ok($"Groep {resultUpdate.Data.Id} - {resultUpdate.Data.GerechtNaam} is aangepast");
            }
            return BadRequest(resultUpdate.Errors);
        }

        // DELETE: api/gerechten/{id}
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<Gerecht>> DeleteGerecht(int id)
        {
            var gerechtResult = await _gerechtenRepository.DeleteGerecht(id);
            if (!gerechtResult.Success)
            {
                return NotFound($"Gerecht met ID {id} niet gevonden.");
            }
            var wis = await _gerechtenRepository.DeleteGerecht(id);
            return Ok($"Gerecht verwijderd: {id} - {gerechtResult.Data.GerechtNaam}"); 
        }

        // GET: api/gerechten/{gerechtId}/ingredients
        [HttpGet("{gerechtId:int}/ingredients")]
        public ActionResult<IEnumerable<GerechtGerechtIngredientDTO>> GetIngrediëntenPerGerecht(int gerechtId)
        {
            var gerechtIngrediënten = _gerechtenRepository.GetIngrediëntenPerGerecht(gerechtId);

            if (gerechtIngrediënten == null || !gerechtIngrediënten.Any())
            {
                return NotFound($"Geen ingrediënten gevonden voor gerecht met ID {gerechtId}");
            }

            return Ok(gerechtIngrediënten);
        }
        ///////////////////////////////
        ///

        [HttpPost("upload-file")]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Geen bestand geselecteerd");

            try
            {
    
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Afbeeldingen");

                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var sanitizedFileName = file.FileName.Replace(" ", "");

                var filePath = Path.Combine(uploadsFolder, sanitizedFileName.ToLower());

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                return Ok(new { Message = "Bestand succesvol geüpload", Path = filePath });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Fout bij uploaden", Error = ex.Message });
            }
        }

        [HttpPost("{gerechtId:int}/Bereid")]
        public async Task<IActionResult> BereidGerecht(int gerechtId, [FromBody] int aantalPorties)
        {
            try
            {
                bool succes = await _gerechtenRepository.BereidGerechtAsync(gerechtId, aantalPorties);
                if (succes)
                {
                    return Ok($"Het gerecht is succesvol bereid in {aantalPorties} porties.");
                }
                else
                {
                    return BadRequest("Onverwachte fout bij het bereiden van het gerecht.");
                }
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Interne fout: {ex.Message}");
            }
        }
    }
}
