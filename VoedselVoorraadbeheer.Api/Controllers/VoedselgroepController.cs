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
    public class VoedselgroepController : ControllerBase
    {
                private readonly IVoedselgroepRepository _voedselgroepRepository;

        public VoedselgroepController(IVoedselgroepRepository voedselgroepRepository)
        {
            _voedselgroepRepository = voedselgroepRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Voedselgroep>>> GetAllVoedselgroepen()
        {
            var voedselgroepen = await _voedselgroepRepository.GetAllVoedselgroepen();
            if (!voedselgroepen.Success)
            {
                return NotFound(voedselgroepen.Errors);
            }
            return Ok(voedselgroepen.Data); 
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Voedselgroep>> GetVoedselgroepById(int id)
        {
            var voedselgroep = await _voedselgroepRepository.GetVoedselgroepById(id);
            if (!voedselgroep.Success)
           {
                return NotFound(voedselgroep.Errors);
            }
            

            return Ok(voedselgroep.Data); 
        }

        [HttpPost]
        public async Task<ActionResult<VoedselgroepResponseModel>> AddVoedselgroep([FromForm] VoedselgroepRequestModel voedselgroepRequest)
        {
            VoedselgroepDto nieuweVoedselgroep = new VoedselgroepDto{
             VoedselgroepNaam = voedselgroepRequest.VoedselgroepNaam,
             IsVerwijderd = voedselgroepRequest.IsVerwijderd
            };
            var result = await _voedselgroepRepository.AddVoedselgroepAsync(nieuweVoedselgroep);
            if (!result.Success)
            {
                return BadRequest("Voedselgroep bestaat al.");
            }
            var createdVoedselgroep = new VoedselgroepResponseModel{
                Id =  result.Data.Id,
                VoesdelgroepNaam = result.Data.VoedselgroepNaam,
                IsVerwijderd = result.Data.IsVerwijderd
            };
            return CreatedAtAction(nameof(GetVoedselgroepById), new { id = createdVoedselgroep.Id }, createdVoedselgroep);
        }




        [HttpPut("{id}")]
        public async Task<ActionResult<VoedselgroepResponseModel>> UpdateVoedselgroep(int id, [FromBody] VoedselgroepDto voedselgroep)
        {
            var resultSearch = await _voedselgroepRepository.GetVoedselgroepById(id);
            if (resultSearch == null)
            {
                return NotFound($"Voedselgroep met ID {id} niet gevonden.");
            }

            var resultUpdate = await _voedselgroepRepository.UpdateVoedselgroepAsync(id, voedselgroep);
            if (resultUpdate.Success)
            {
                return Ok($"Groep {resultUpdate.Data.Id} - {resultUpdate.Data.VoedselgroepNaam} is aangepast");
            }
            return BadRequest(resultUpdate.Errors);
        }


        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteVoedselgroep(int id)
        {
            var groepBestaatResult = await _voedselgroepRepository.GetVoedselgroepById(id);
            if (groepBestaatResult  == null)
            {
                return NotFound($"Voedselgroep met ID {id} niet gevonden.");
            }

            var groepTeWissen = await _voedselgroepRepository.DeleteVoedselgroep(id);

            if (!groepTeWissen.Success)
            {
                 return BadRequest(groepTeWissen.Errors);
            }

            return Ok($"groep verwijderd: {id} - {groepTeWissen.Data.VoedselgroepNaam}"); 
       }
    }
}
