using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VoedselVoorraadbeheer.Persistence.Entities;
using VoedselVoorraadbeheer.Persistence.Repositories.Interfaces;

namespace VoedselVoorraadbeheer.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VoedselgroepController : ControllerBase
    {
                private readonly IVoedselgroepRepository _voedselgroepRepository;

        public VoedselgroepController(IVoedselgroepRepository voedselgroepRepository)
        {
            _voedselgroepRepository = voedselgroepRepository;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Voedselgroep>> GetAllVoedselgroepen()
        {
            var voedselgroepen = _voedselgroepRepository.GetAllVoedselgroepen();
            return Ok(voedselgroepen); 
        }

        [HttpGet("{id}")]
        public ActionResult<Voedselgroep> GetVoedselgroepById(int id)
        {
            var voedselgroep = _voedselgroepRepository.GetVoedselgroepById(id);
            if (voedselgroep == null)
            {
                return NotFound($"Voedselgroep met ID {id} niet gevonden.");
            }

            return Ok(voedselgroep); 
        }

        [HttpPost]
        public ActionResult<Voedselgroep> AddVoedselgroep([FromBody] Voedselgroep voedselgroep)
        {
            var result = _voedselgroepRepository.AddVoedselgroep(voedselgroep);
            if (!result)
            {
                return BadRequest("Voedselgroep bestaat al.");
            }

            return CreatedAtAction(nameof(GetVoedselgroepById), new { id = voedselgroep.Id }, voedselgroep);
        }




        [HttpPut("{id}")]
        public ActionResult UpdateVoedselgroep(int id, [FromBody] Voedselgroep voedselgroep)
        {
            var result = _voedselgroepRepository.UpdateVoedselgroep(id, voedselgroep);
            if (!result)
            {
                return NotFound($"Voedselgroep met ID {id} niet gevonden.");
            }

            return NoContent();
        }


        [HttpDelete("{id}")]
        public ActionResult DeleteVoedselgroep(int id)
        {
            if (!_voedselgroepRepository.DeleteVoedselgroep(id, out string errorMessage))
            {
                if (!string.IsNullOrEmpty(errorMessage))
                {
                    return BadRequest(errorMessage);
                }

                return NotFound($"Voedselgroep met ID {id} niet gevonden.");
            }

            return NoContent();
        }
    }
}
