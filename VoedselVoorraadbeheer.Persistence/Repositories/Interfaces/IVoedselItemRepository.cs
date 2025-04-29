using System;
using VoedselVoorraadbeheer.Persistence.Entities;

namespace VoedselVoorraadbeheer.Persistence.Repositories.Interfaces;

public interface IVoedselItemRepository
{
        IEnumerable<VoedselItem> GetAll();
        IEnumerable<VoedselItem> GetVoedselitemByVoedselGroep(int id);
        VoedselItem GetById(int id);
        bool DeleteVoedselItem(int id, out string errorMessage);
        bool AddVoedselItem(VoedselItem voedselItem);
        Voedselgroep? GetVoedselgroepById(int id);
        bool UpdateVoedselItem(int id, VoedselItem voedselitem);
}
