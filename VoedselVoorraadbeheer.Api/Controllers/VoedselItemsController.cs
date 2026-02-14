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
 //   [Authorize]
    [ApiController]
    public class VoedselItemsController : ControllerBase
    {
        private readonly IVoedselItemRepository _voedselItemRepository;
        private readonly IVoedselgroepRepository _voedselgroepRepository;
        private readonly IFileService _fileService;


        public VoedselItemsController(IVoedselItemRepository repo, IFileService fileService,
                 IVoedselgroepRepository voedselgroepRepository)
        {
            _voedselItemRepository = repo;
            _voedselgroepRepository= voedselgroepRepository;
            _fileService = fileService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<VoedselItem>>> Get()
        {
            var voedselitems = await _voedselItemRepository.GetAllAsync();
            if (!voedselitems.Success)
            {
                return NotFound(voedselitems.Errors);
            }
            var  host = Request.Host;
            var request = Request.Scheme;
            foreach(VoedselItemDto v in voedselitems.Data) {
                v.FotoBestandsnaam = $"{request}://{host}/Afbeeldingen/{v.FotoBestandsnaam}";

            }
            return Ok(voedselitems.Data);
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<VoedselItem>> GetByIdAsync(int id)
        {
            var voedselItem = await _voedselItemRepository.GetByIdAsync(id);
            if (!voedselItem.Success)
            {
                return NotFound(new { Message = voedselItem.Errors });
            }
            var  host = Request.Host;
            var request = Request.Scheme;
            voedselItem.Data.FotoBestandsnaam = $"{request}://{host}/Afbeeldingen/{voedselItem.Data.FotoBestandsnaam}";

            return Ok(voedselItem.Data);
        }
        
        [HttpGet("{id}/voedselgroep")]
        public IActionResult GetVoedselitemByVoedselGroep(int id)
        {
            var voedselitems = _voedselItemRepository.GetVoedselitemByVoedselGroep(id);
            return Ok(voedselitems);
        }
        

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var voedselItemResult = await _voedselItemRepository.GetByIdAsync(id);
            if (!voedselItemResult.Success)
            {
                return NotFound(new { Message = $"VoedselItem met ID {id} niet gevonden." });
            }

            var deleteResult = await _voedselItemRepository.DeleteVoedselItem(id);

            if (!deleteResult.Success){
                return BadRequest(deleteResult.Errors);
            }
            var deleteBericht = $"Item verwijderd: {id} - {voedselItemResult.Data.VoedselItemNaam}";

            if (voedselItemResult.Data.FotoBestandsnaam != null)
            {
               _fileService.Delete(voedselItemResult.Data.FotoBestandsnaam);
            }
            else
            {
               deleteBericht +=  " MAAR er is geen foto gevonden.";
            }
            return Ok(deleteBericht); 

 
        }

        [HttpPost]
        public async Task<ActionResult<VoedselItemResponseModel>> AddVoedselItemAsync([FromForm] VoedselItemMultipartRequestModel mpVoedselItem)
        {
            
            if (mpVoedselItem == null)
            {
                return BadRequest(new { Message = "Ongeldige invoer." });
            }
            var resultFiles = Request.ReadFormAsync();
            if (! resultFiles.IsCompletedSuccessfully)
            {
                return BadRequest("Ongeldige aanvraag");
            }
            // the data ======================================================================       
            // chech for files
            bool foutBestand =  mpVoedselItem.filesToUpload == null 
                        || mpVoedselItem.filesToUpload.Count() == 0 || mpVoedselItem.filesToUpload.Count() > 1 
                        || !mpVoedselItem.filesToUpload.Any(f => f.ContentType.Contains("image/"));
            if (foutBestand)
            {
                return BadRequest ("Je moet juist één fotobestand meegeven (jpeg/png/gif/svg/ ...).");
            }

            var  host = Request.Host;
            var request = Request.Scheme;
            
            var existingVoedselgroep = await _voedselgroepRepository.GetVoedselgroepById(mpVoedselItem.VoedselgroepId);
            if (!existingVoedselgroep.Success)
            {
                return BadRequest(new { Message = "Ongeldige voedselgroep (Id: {voedselItem.VoedselgroepId})." });
            }

            VoedselItem nieuwItem = new VoedselItem{
                VoedselItemNaam= mpVoedselItem.VoedselItemNaam,
                VoedselItemPath = mpVoedselItem.VoedselItemPath,
                Eenheid = mpVoedselItem.Eenheid,
                FotoBestandsnaam = mpVoedselItem.FotoBestandsnaam,
                IsVerwijderd = mpVoedselItem.IsVerwijderd,
                VoedselgroepId = mpVoedselItem.VoedselgroepId
            };

            // the files - here only the first of the list
            ResultDataModel<string> resultImage = new ResultDataModel<string>();
            const string AcceptedContetenttype = "image/";

            foreach (IFormFile file in mpVoedselItem.filesToUpload)
            {
                string fileContenttype = file.ContentType.Substring(0, 6);
                if (!String.IsNullOrEmpty(fileContenttype) && AcceptedContetenttype.Contains(fileContenttype))
                {
                    resultImage = await _fileService.AddOrUpdateImageAsync(file, file.FileName);
                    if (!resultImage.Success)
                    {
                        resultImage.Errors.Add($"Fout bij het wegschrijven van de afbeelding {nieuwItem.FotoBestandsnaam}.");
                    }
                    else
                    {                
                            nieuwItem.FotoBestandsnaam = resultImage.Data;
                    }

                }
                else
                {
                    resultImage.Errors.Add($"Het type bestand {file.FileName} wordt niet aanvaard.");
                }
                if(resultImage.Errors.Count > 0){
                    return BadRequest(resultImage.Errors);
                }
            }

            var result = await _voedselItemRepository.AddVoedselItemAsync(nieuwItem);
            if (!result.Success)
            {
                return BadRequest(result.Errors);
            }

            var createdItem = new VoedselItemResponseModel{
                Id =result.Data.Id,
                VoedselItemNaam= result.Data.VoedselItemNaam,
                VoedselItemPath = result.Data.VoedselItemPath,
                Eenheid = result.Data.Eenheid,
                FotoBestandsnaam = $"{request}://{host}/Afbeeldingen/{result.Data.FotoBestandsnaam}",
                IsVerwijderd = result.Data.IsVerwijderd,
                VoedselgroepId = result.Data.VoedselgroepId
            };
            
            return CreatedAtAction(nameof(GetByIdAsync), new { id = createdItem.Id }, createdItem);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateVoedselItemAsync(int id, [FromBody] VoedselItemMultipartRequestModel mpVoedselItem)
        {
            if (mpVoedselItem == null)
            {
                return BadRequest(new { Message = "Ongeldige invoer." });
            }

            // check for files
            bool foutBestand =  mpVoedselItem.filesToUpload == null || mpVoedselItem.filesToUpload.Count() == 0 || mpVoedselItem.filesToUpload.Count() > 1 
                         || !mpVoedselItem.filesToUpload.Any(f => f.ContentType.Contains("image/"));
            if (foutBestand)
            {
                return BadRequest ("Je moet juist één fotobestand meegeven (jpeg/png/gif/svg/ ...).");
            }

            var  host = Request.Host;
            var request = Request.Scheme;
            
            var resultSearch = await _voedselItemRepository.GetByIdAsync(id);
            if (!resultSearch.Success)
            {
                return NotFound($"VoedselItem met ID {id} niet gevonden.");
            }

            VoedselItem wijzigItem = new VoedselItem{
                Id = id,
                VoedselItemNaam= mpVoedselItem.VoedselItemNaam,
                VoedselItemPath = mpVoedselItem.VoedselItemPath,
                Eenheid = mpVoedselItem.Eenheid,
                FotoBestandsnaam = mpVoedselItem.FotoBestandsnaam,
                IsVerwijderd = mpVoedselItem.IsVerwijderd,
                VoedselgroepId = mpVoedselItem.VoedselgroepId
            };
            string vorigeFotoBestandsnaam = mpVoedselItem.FotoBestandsnaam;

            // the files - here only the first of the list
            ResultDataModel<string> resultImage = new ResultDataModel<string>();
            const string AcceptedContetenttype = "image/";

            foreach (IFormFile file in mpVoedselItem.filesToUpload)
            {
                string fileContenttype = file.ContentType.Substring(0, 6);
                if (!String.IsNullOrEmpty(fileContenttype) && AcceptedContetenttype.Contains(fileContenttype))
                {
                    resultImage = await _fileService.AddOrUpdateImageAsync(file, file.FileName);
                    if (!resultImage.Success)
                    {
                        resultImage.Errors.Add($"Fout bij het wegschrijven van de afbeelding {wijzigItem.FotoBestandsnaam}.");
                    }
                    else
                    {                
                            mpVoedselItem.FotoBestandsnaam = resultImage.Data;
                    }

                }
                else
                {
                    resultImage.Errors.Add($"Het type bestand {file.FileName} wordt niet aanvaard.");
                }
                if(resultImage.Errors.Count > 0){
                    return BadRequest(resultImage.Errors);
                }
            }

            var resultUpdate = await _voedselItemRepository.UpdateVoedselItemAsync(id, wijzigItem);

            if (resultUpdate.Success)
            {
                                var resultDelete = _fileService.Delete(vorigeFotoBestandsnaam);
                string bericht = $"Groep {resultUpdate.Data.Id} - {resultUpdate.Data.VoedselItemNaam} is aangepast";
                if (!resultDelete.Success){
                    bericht +=  $" MAAR {resultDelete.Errors}";
                }

                return Ok($"Item {resultUpdate.Data.Id} - {resultUpdate.Data.VoedselItemNaam} is aangepast");
            }
            return BadRequest(resultUpdate.Errors);
        }
    }
}
