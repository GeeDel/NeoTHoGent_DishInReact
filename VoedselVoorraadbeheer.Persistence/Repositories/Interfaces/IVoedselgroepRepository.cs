using System;
using VoedselVoorraadbeheer.Persistence.Entities;
using VoedselVoorraadbeheer.Persistence.Repositories.DTOs;

namespace VoedselVoorraadbeheer.Persistence.Repositories.Interfaces;

public interface IVoedselgroepRepository
{
        Task<ResultDataModel<IEnumerable<Voedselgroep>>> GetAllVoedselgroepen();
        Task<ResultDataModel<Voedselgroep>> GetVoedselgroepById(int id);
        Task<ResultDataModel<Voedselgroep>> AddVoedselgroepAsync(VoedselgroepDto voedselgroep);
        Task<ResultDataModel<Voedselgroep>> UpdateVoedselgroepAsync(int id, VoedselgroepDto voedselgroep);
        Task<ResultDataModel<Voedselgroep>>  DeleteVoedselgroep(int id);
}
