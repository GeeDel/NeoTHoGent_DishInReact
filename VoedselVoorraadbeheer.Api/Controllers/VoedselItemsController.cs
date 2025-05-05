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
    public class VoedselItemsController : ControllerBase
    {
        private readonly IVoedselItemRepository _voedselItemRepository;

        public VoedselItemsController(IVoedselItemRepository repo)
        {
            _voedselItemRepository = repo;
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
            var voedselItem = await _voedselItemRepository.GetByIdAsync(id);
            if (voedselItem == null)
            {
                return NotFound(new { Message = $"VoedselItem met ID {id} niet gevonden." });
            }
            var itemTeWissen = await _voedselItemRepository.DeleteVoedselItem(id);
            return Ok($"Item verwijderd: {id} - {itemTeWissen.Data.VoedselItemNaam}"); 

 
        }

        [HttpPost]
        public async Task<ActionResult<VoedselItemResponseModel>> AddVoedselItemAsync([FromBody] VoedselItemMultipartRequestModel voedselItem)
        {
            
            if (voedselItem == null)
            {
                return BadRequest(new { Message = "Ongeldige invoer." });
            }


            
            var existingVoedselgroep = await _voedselItemRepository.GetByIdAsync(voedselItem.VoedselgroepId);
            if (existingVoedselgroep == null)
            {
                return BadRequest(new { Message = "Ongeldige voedselgroep (Id: {voedselItem.VoedselgroepId})." });
            }

            VoedselItem nieuwItem = new VoedselItem{
                VoedselItemNaam= voedselItem.VoedselItemNaam,
                VoedselItemPath = voedselItem.VoedselItemPath,
                Eenheid = voedselItem.Eenheid,
                FotoBestandsnaam = voedselItem.FotoBestandsnaam,
                IsVerwijderd = voedselItem.IsVerwijderd,
                VoedselgroepId = voedselItem.VoedselgroepId
            };
            var result = await _voedselItemRepository.AddVoedselItemAsync(nieuwItem);
            if (!result.Success)
            {
                return BadRequest(new { Message = "VoedselItem bestaat al." });
            }
            var  host = Request.Host;
            var request = Request.Scheme;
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
        public async Task<ActionResult> UpdateVoedselItemAsync(int id, [FromBody] VoedselItemMultipartRequestModel voedselItem)
        {
            var resultSearch = await _voedselItemRepository.GetByIdAsync(id);
            if (!resultSearch.Success)
            {
                return NotFound($"VoedselItem met ID {id} niet gevonden.");
            }

            VoedselItem wijzigItem = new VoedselItem{
                Id = id,
                VoedselItemNaam= voedselItem.VoedselItemNaam,
                VoedselItemPath = voedselItem.VoedselItemPath,
                Eenheid = voedselItem.Eenheid,
                FotoBestandsnaam = voedselItem.FotoBestandsnaam,
                IsVerwijderd = voedselItem.IsVerwijderd,
                VoedselgroepId = voedselItem.VoedselgroepId
            };

            var resultUpdate = await _voedselItemRepository.UpdateVoedselItemAsync(id, wijzigItem);

            if (resultUpdate.Success)
            {

                return Ok($"Item {resultUpdate.Data.Id} - {resultUpdate.Data.VoedselItemNaam} is aangepast");
            }
            return BadRequest(resultUpdate.Errors);
        }
    }
}
