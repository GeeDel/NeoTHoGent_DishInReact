using System;
using VoedselVoorraadbeheer.Persistence.Entities;
using VoedselVoorraadbeheer.Persistence.Repositories.DTOs;

namespace VoedselVoorraadbeheer.Persistence.Repositories.Interfaces;

public interface IVoedselItemRepository
{
        IEnumerable<VoedselItemDto> GetAll();
        IEnumerable<VoedselItemDto> GetVoedselitemByVoedselGroep(int id);
        VoedselItemDto GetById(int id);
        bool DeleteVoedselItem(int id, out string errorMessage);
        public ResultDataModel<VoedselItem> AddVoedselItem(VoedselItem voedselItem);
        Voedselgroep? GetVoedselgroepById(int id);
        bool UpdateVoedselItem(int id, VoedselItem voedselitem);
}
