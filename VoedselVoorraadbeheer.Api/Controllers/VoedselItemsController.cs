using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VoedselVoorraadbeheer.Api.Models;
using VoedselVoorraadbeheer.Persistence.Entities;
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
        public IActionResult Get()
        {
            var voedselitems = _voedselItemRepository.GetAll();
            return Ok(voedselitems);
        }


        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var voedselItem = _voedselItemRepository.GetById(id);
            if (voedselItem == null)
            {
                return NotFound(new { Message = $"VoedselItem with ID {id} not found." });
            }

            return Ok(voedselItem);
        }
        
        [HttpGet("{id}/voedselgroep")]
        public IActionResult GetVoedselitemByVoedselGroep(int id)
        {
            var voedselitems = _voedselItemRepository.GetVoedselitemByVoedselGroep(id);
            return Ok(voedselitems);
        }
        

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var voedselItem = _voedselItemRepository.GetById(id);
            if (voedselItem == null)
            {
                return NotFound(new { Message = $"VoedselItem with ID {id} not found." });
            }

            if (!_voedselItemRepository.DeleteVoedselItem(id, out string errorMessage))
            {
                return BadRequest(new { Message = errorMessage });
            }

            return NoContent();
        }

        [HttpPost]
        public ActionResult<VoedselItemResponseModel> AddVoedselItem([FromBody] VoedselItemRequestModel voedselItem)
        {
            
            if (voedselItem == null)
            {
                return BadRequest(new { Message = "Ongeldige invoer." });
            }


            
            var existingVoedselgroep = _voedselItemRepository.GetVoedselgroepById(voedselItem.VoedselgroepId);
            if (existingVoedselgroep == null)
            {
                return BadRequest(new { Message = "Ongeldige voedselgroep (Id: {voedselItem.VoedselgroepId})." });
            }

            VoedselItem nieuwItem = new VoedselItem{
                VoedselItemNaam= "Tong", //voedselItem.VoedselItemNaam,
                VoedselItemPath = voedselItem.VoedselItemPath,
                Eenheid = voedselItem.Eenheid,
                FotoBestandsnaam = voedselItem.FotoBestandsnaam,
                IsVerwijderd = voedselItem.IsVerwijderd,
                VoedselgroepId = voedselItem.VoedselgroepId
            };
            var result = _voedselItemRepository.AddVoedselItem(nieuwItem);
            if (!result.Success)
            {
                return BadRequest(new { Message = "VoedselItem bestaat al." });
            }
            var createdItem = new VoedselItemResponseModel{
                Id =result.Data.Id,
                VoedselItemNaam= result.Data.VoedselItemNaam,
                VoedselItemPath = result.Data.VoedselItemPath,
                Eenheid = result.Data.Eenheid,
                FotoBestandsnaam = result.Data.FotoBestandsnaam,
                IsVerwijderd = result.Data.IsVerwijderd,
                VoedselgroepId = result.Data.VoedselgroepId
            };
            
            return CreatedAtAction(nameof(GetById), new { id = createdItem.Id }, createdItem);
        }

        [HttpPut("{id}")]
        public ActionResult UpdateVoedselItem(int id, [FromBody] VoedselItem voedselItem)
        {
            var result = _voedselItemRepository.UpdateVoedselItem(id, voedselItem);
            if (!result)
            {
                return NotFound($"VoedselItem met ID {id} niet gevonden.");
            }

            return NoContent();
        }
    }
}
