using System;
using VoedselVoorraadbeheer.Persistence.Entities;
using VoedselVoorraadbeheer.Persistence.Repositories.DTOs;

namespace VoedselVoorraadbeheer.Persistence.Repositories.Interfaces;

public interface IVoedselItemRepository
{
        Task<ResultDataModel<IEnumerable<VoedselItemDto>>> GetAllAsync();
        Task<ResultDataModel<VoedselItemDto>> GetByIdAsync(int id);
        Task<ResultDataModel<VoedselItem>> DeleteVoedselItem(int id);
        Task<ResultDataModel<VoedselItem>> AddVoedselItemAsync(VoedselItem voedselItem);
        Task<ResultDataModel<VoedselItem>> UpdateVoedselItemAsync(int id, VoedselItem voedselitem);

  //      Voedselgroep? GetVoedselgroepById(int id);
        Task<IEnumerable<VoedselItemDto>> GetVoedselitemByVoedselGroep(int id);

}
