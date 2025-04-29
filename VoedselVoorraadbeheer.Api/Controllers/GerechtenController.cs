using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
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

        public GerechtenController(IGerechtRepository gerechtenRepository)
        {
            _gerechtenRepository = gerechtenRepository;
        }

        // GET: api/gerechten
        [HttpGet]
        public ActionResult<IEnumerable<Gerecht>> GetAllGerechten()
        {
            var gerechten = _gerechtenRepository.GetAllGerechten();

            if (gerechten == null || !gerechten.Any())
            {
                return NotFound("Geen gerechten gevonden.");
            }

            return Ok(gerechten);
        }

        // GET: api/gerechten/{id}
        [HttpGet("{id:int}")]
        public ActionResult<Gerecht> GetGerechtById(int id)
        {
            var gerecht = _gerechtenRepository.GetGerechtById(id);

            if (gerecht == null)
            {
                return NotFound($"Gerecht met ID {id} niet gevonden.");
            }

            return Ok(gerecht);
        }

        // POST: api/gerechten
        [HttpPost]
        public ActionResult<Gerecht> AddGerecht([FromBody] Gerecht gerecht)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            gerecht.GerechtPath = gerecht.GerechtPath?.Replace(" ", "").ToLower();
            gerecht.GerechtNaam = gerecht.GerechtNaam.Trim();//.ToLower();


            var result = _gerechtenRepository.AddGerecht(gerecht);

            if (!result)
            {
                return BadRequest("Gerecht bestaat al.");
            }

            return CreatedAtAction(nameof(GetGerechtById), new { id = gerecht.Id }, gerecht);
        }

        // PUT: api/gerechten/{id}
        [HttpPut("{id:int}")]
        public ActionResult UpdateGerecht(int id, [FromBody] Gerecht gerecht)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = _gerechtenRepository.UpdateGerecht(id, gerecht);
            if (!result)
            {
                return NotFound($"Gerecht met ID {id} niet gevonden.");
            }

            return NoContent();
        }

        // DELETE: api/gerechten/{id}
        [HttpDelete("{id:int}")]
        public ActionResult DeleteGerecht(int id)
        {
            var result = _gerechtenRepository.DeleteGerecht(id);
            if (!result)
            {
                return NotFound($"Gerecht met ID {id} niet gevonden.");
            }

            return NoContent();
        }

        // GET: api/gerechten/{gerechtId}/ingredients
        [HttpGet("{gerechtId:int}/Kok")]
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
