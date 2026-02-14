using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VoedselVoorraadbeheer.Api.Models;
using VoedselVoorraadbeheer.Api.Services;
using VoedselVoorraadbeheer.Persistence.Entities;
using VoedselVoorraadbeheer.Persistence.Repositories.DTOs;
using VoedselVoorraadbeheer.Persistence.Repositories.Interfaces;

namespace VoedselVoorraadbeheer.Api.Controllers
{
    [Route("api/[controller]")]
  //  [Authorize]
    [ApiController]
    public class GerechtenController : ControllerBase
    {
        private readonly IGerechtRepository _gerechtenRepository;
        private readonly IFileService _fileService;



        public GerechtenController(IGerechtRepository gerechtenRepository, IGerechtIngredientRepository ingredientRepository,
            IFileService fileService)
        {
            _gerechtenRepository = gerechtenRepository;
            _fileService = fileService;
        }

        // GET: api/gerechten
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Gerecht>>> GetAllGerechten()
        {


            var gerechten = await _gerechtenRepository.GetAllGerechtenAsync();

            if (!gerechten.Success)
            {
                return NotFound(gerechten.Errors);
            }
            var host = Request.Host;
            var request = Request.Scheme;
            foreach (GerechtDto g in gerechten.Data)
            {
                g.FotoBestandsnaam = $"{request}://{host}/Afbeeldingen/{g.FotoBestandsnaam}";
                foreach (GerechtIngredientDto gi in g.GerechtIngredienten)
                {
                    gi.VoedselItem.FotoBestandsnaam = $"{request}://{host}/Afbeeldingen/{gi.VoedselItem.FotoBestandsnaam}";
                }
            }
            return Ok(gerechten.Data);
        }

        // GET: api/gerechten/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Gerecht>> GetGerechtById(int id)
        {
            var gerecht = await _gerechtenRepository.GetGerechtByIdAsync(id);

            if (!gerecht.Success)
            {
                return NotFound(gerecht.Errors);
            }
            var host = Request.Host;
            var request = Request.Scheme;
            gerecht.Data.FotoBestandsnaam = $"{request}://{host}/Afbeeldingen/{gerecht.Data.FotoBestandsnaam}";
            foreach (GerechtIngredientDto gi in gerecht.Data.GerechtIngredienten)
            {
                gi.VoedselItem.FotoBestandsnaam = $"{request}://{host}/Afbeeldingen/{gi.VoedselItem.FotoBestandsnaam}";
            }
            return Ok(gerecht.Data);
        }

        [HttpPost("by-ids")]
        public async Task<ActionResult<IEnumerable<Gerecht>>> GetDishesByIds([FromBody] IdsRequest idsRequest)
        {
            if (idsRequest?.Ids == null || idsRequest.Ids.Length == 0)            {
                return BadRequest("Verkeerde input.");
            }

            var gerechten = await _gerechtenRepository.GetAllGerechtenAsync();
            var fiterGerechten = gerechten.Data
                                .Where(g => idsRequest.Ids.Contains(g.Id))
                                .ToList();
            var  host = Request.Host;
            var request = Request.Scheme;
            foreach(GerechtDto g in fiterGerechten) {
                g.FotoBestandsnaam = $"{request}://{host}/Afbeeldingen/{g.FotoBestandsnaam}";
                foreach(GerechtIngredientDto  gi in g.GerechtIngredienten){
                    gi.VoedselItem.FotoBestandsnaam =  $"{request}://{host}/Afbeeldingen/{gi.VoedselItem.FotoBestandsnaam}";
                }
            }

            return Ok(gerechten);
        }       

        // POST: api/gerechten
        [HttpPost]
        public async Task<ActionResult<Gerecht>> AddGerecht([FromForm] GerechtMultipartRequestModel mpGerecht)
        {
            if (mpGerecht == null)
            {
                return BadRequest("Geen input");
            }


            // chech for files
            bool foutBestand = mpGerecht == null || mpGerecht.filesToUpload == null
                    || mpGerecht.filesToUpload.Count() == 0 || mpGerecht.filesToUpload.Count() > 1
                    || !mpGerecht.filesToUpload.Any(f => f.ContentType.Contains("image/"));
            if (foutBestand)
            {
                return BadRequest("Je moet juist één fotobestand meegeven (jpeg/png/gif/svg ...).");
            }

            var host = Request.Host;
            var request = Request.Scheme;
            Gerecht nieuw = new Gerecht
            {
                GerechtNaam = mpGerecht.GerechtNaam,
                GerechtPath = mpGerecht.GerechtPath,
                IsVerwijderd = mpGerecht.IsVerwijderd,
                FotoBestandsnaam = mpGerecht.FotoBestandsnaam,
            };
            nieuw.GerechtPath = mpGerecht.GerechtPath?.Replace(" ", "").ToLower();
            nieuw.GerechtNaam = mpGerecht.GerechtNaam.Trim();//.ToLower();
            // the files - here just the first of the list
            ResultDataModel<string> resultImage = new ResultDataModel<string>();
            const string AcceptedContetenttype = "image/";

            foreach (IFormFile file in mpGerecht.filesToUpload)
            {
                string fileContenttype = file.ContentType.Substring(0, 6);
                if (!String.IsNullOrEmpty(fileContenttype) && AcceptedContetenttype.Contains(fileContenttype))
                {
                    resultImage = await _fileService.AddOrUpdateImageAsync(file, file.FileName);
                    if (!resultImage.Success)
                    {
                        resultImage.Errors.Add($"Fout bij het wegschrijven van de afbeelding {nieuw.FotoBestandsnaam}.");
                    }
                    else
                    {
                        nieuw.FotoBestandsnaam = resultImage.Data;
                    }

                }
                else
                {
                    resultImage.Errors.Add($"Het type bestand {file.FileName} wordt niet aanvaard.");
                }
                if (resultImage.Errors.Count > 0)
                {
                    return BadRequest(resultImage.Errors);
                }
            }


            var result = await _gerechtenRepository.AddGerechtAsync(nieuw);

            if (!result.Success)
            {
                return BadRequest(result.Errors);
            }
            mpGerecht.FotoBestandsnaam = $"{request}://{host}/Afbeeldingen/{result.Data.FotoBestandsnaam}";
            mpGerecht.filesToUpload = null;
            return CreatedAtAction(nameof(GetGerechtById), new { id = nieuw.Id }, nieuw);
        }

        // PUT: api/gerechten/{id}
        [HttpPut("{id:int}")]
        public async Task<ActionResult<Gerecht>> UpdateGerecht(int id, [FromForm] GerechtUpdateMultipartRequestModel mpGerecht)
        {
            if (mpGerecht == null)
            {
                return BadRequest("Ongeldige aanvraag");
            }

            // chech for files
            bool foutBestand = mpGerecht.filesToUpload == null
                || mpGerecht.filesToUpload.Count() == 0 || mpGerecht.filesToUpload.Count() > 1
                || !mpGerecht.filesToUpload.Any(f => f.ContentType.Contains("image/"));
            if (foutBestand)
            {
                return BadRequest("Je moet juist één fotobestand meegeven (jpeg/png/gif/svg ...).");
            }


            var gezochtGerecht = await _gerechtenRepository.GetGerechtByIdAsync(id);
            if (gezochtGerecht == null)
            {
                return BadRequest("Geen gerecht met Id {id}");
            }

            Gerecht wijzig = new Gerecht
            {
                Id = id,
                GerechtNaam = mpGerecht.GerechtNaam,
                GerechtPath = mpGerecht.GerechtPath,
                IsVerwijderd = mpGerecht.IsVerwijderd
            };
            wijzig.GerechtPath = mpGerecht.GerechtPath?.Replace(" ", "").ToLower();
            wijzig.GerechtNaam = mpGerecht.GerechtNaam.Trim();//.ToLower();
            string vorigeFotoBestandsnaam = mpGerecht.FotoBestandsnaam;
            // the files - here only the first of the list
            ResultDataModel<string> resultImage = new ResultDataModel<string>();
            const string AcceptedContetenttype = "image/";

            foreach (IFormFile file in mpGerecht.filesToUpload)
            {
                string fileContenttype = file.ContentType.Substring(0, 6);
                if (!String.IsNullOrEmpty(fileContenttype) && AcceptedContetenttype.Contains(fileContenttype))
                {
                    resultImage = await _fileService.AddOrUpdateImageAsync(file, file.FileName);
                    if (!resultImage.Success)
                    {
                        resultImage.Errors.Add($"Fout bij het wegschrijven van de afbeelding {wijzig.FotoBestandsnaam}.");
                    }
                    else
                    {
                        mpGerecht.FotoBestandsnaam = resultImage.Data;
                    }

                }
                else
                {
                    resultImage.Errors.Add($"Het type bestand {file.FileName} wordt niet aanvaard.");
                }
                if (resultImage.Errors.Count > 0)
                {
                    return BadRequest(resultImage.Errors);
                }
            }

            var resultUpdate = await _gerechtenRepository.UpdateGerechtAsync(id, wijzig);

            if (resultUpdate.Success)
            {
                var resultDelete = _fileService.Delete(vorigeFotoBestandsnaam);
                string bericht = $"Groep {resultUpdate.Data.Id} - {resultUpdate.Data.GerechtNaam} is aangepast";
                if (!resultDelete.Success)
                {
                    bericht += $" MAAR {resultDelete.Errors}";
                }
                return Ok($"Groep {resultUpdate.Data.Id} - {resultUpdate.Data.GerechtNaam} is aangepast");
            }
            return BadRequest(resultUpdate.Errors);
        }

        // DELETE: api/gerechten/{id}
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<Gerecht>> DeleteGerecht(int id)
        {
            var gerechtResult = await _gerechtenRepository.GetGerechtByIdAsync(id);
            if (!gerechtResult.Success)
            {
                return NotFound($"Gerecht met ID {id} niet gevonden.");
            }

            var deleteResult = await _gerechtenRepository.DeleteGerecht(id);

            if (!deleteResult.Success)
            {
                return BadRequest(deleteResult.Errors);
            }
            var deleteBericht = $"Gerecht verwijderd: {id} - {gerechtResult.Data.GerechtNaam}";

            if (gerechtResult.Data.FotoBestandsnaam != null)
            {
                _fileService.Delete(gerechtResult.Data.FotoBestandsnaam);
            }
            else
            {
                deleteBericht += " MAAR er is geen foto gevonden.";
            }

            return Ok(deleteBericht);
        }

        // GET: api/gerechten/{gerechtId}/ingredients
        [HttpGet("{gerechtId:int}/ingredients")]
        public ActionResult<IEnumerable<GerechtGerechtIngredientDTO>> GetIngrediëntenPerGerecht(int gerechtId)
        {
            IEnumerable<GerechtGerechtIngredientDTO> gerechtIngrediënten = null; // = _gerechtenRepository.GetIngrediëntenPerGerecht(gerechtId);

            if (gerechtIngrediënten == null || !gerechtIngrediënten.Any())
            {
                return NotFound($"Geen ingrediënten gevonden voor gerecht met ID {gerechtId}");
            }

            return Ok(gerechtIngrediënten);
        }
        ///////////////////////////////
        ///
        [HttpPost("{gerechtId}/Bereid")]
        public async Task<IActionResult> BereidGerecht(int gerechtId, [FromForm] int aantalPorties)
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
