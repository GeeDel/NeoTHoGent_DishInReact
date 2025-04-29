using System;
using VoedselVoorraadbeheer.Persistence.Entities;

namespace VoedselVoorraadbeheer.Persistence.Repositories.Interfaces;

public interface IVoedselgroepRepository
{
        IEnumerable<Voedselgroep> GetAllVoedselgroepen();
        Voedselgroep GetVoedselgroepById(int id);
        bool AddVoedselgroep(Voedselgroep voedselgroep);
        bool UpdateVoedselgroep(int id, Voedselgroep voedselgroep);
        bool DeleteVoedselgroep(int id, out string errorMessage);
}
