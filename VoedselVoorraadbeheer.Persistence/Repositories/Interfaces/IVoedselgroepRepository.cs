using System;
using VoedselVoorraadbeheer.Persistence.Entities;
using VoedselVoorraadbeheer.Persistence.Repositories.DTOs;

namespace VoedselVoorraadbeheer.Persistence.Repositories.Interfaces;

public interface IVoedselgroepRepository
{
        IEnumerable<VoedselgroepDto> GetAllVoedselgroepen();
        VoedselgroepDto GetVoedselgroepById(int id);
        ResultDataModel<Voedselgroep> AddVoedselgroep(Voedselgroep voedselgroep);
        bool UpdateVoedselgroep(int id, Voedselgroep voedselgroep);
        bool DeleteVoedselgroep(int id, out string errorMessage);
}
