using System;
using VoedselVoorraadbeheer.Persistence.Entities;
using VoedselVoorraadbeheer.Persistence.Repositories.DTOs;

namespace VoedselVoorraadbeheer.Persistence.Repositories.Interfaces;

public interface IVoedselVoorraadRepository
{
        Task<ResultDataModel<IEnumerable<VoedselVoorraadDto>>> GetAllVoorraadAsync();

        Task<ResultDataModel<VoedselVoorraadDto>> GetVoorraadByIdAsync(int id);
        Task<IEnumerable<VoedselVoorraadDto>> GetVoedselByVoedselItemIdAsync(int id);
        Task<ResultDataModel<VoedselVoorraad>> AddVoorraadAsync(VoedselVoorraad voedsel);
        Task<ResultDataModel<VoedselVoorraad>>  UpdateVoorraadAsync(int id, VoedselVoorraad voedsel);
        Task<ResultDataModel<VoedselVoorraad>>  DeleteVoorraad(int id);
        Task<ResultDataModel<IEnumerable<VoedselVoorraadDto>>> GetAllVervallijstAsync();
        Task<decimal> GetVoedselInVoorraadAsync(int voedselItemId);
        Task<IEnumerable<VoedselVoorraadDto>> GetTop5VoorraadBijnaVervalAsync();
        // oorspronkelijk Task<IEnumerable<MaakGerechtDto>> GetGerechtenMetTop5VoedselsAsync(IEnumerable<VoedselVoorraadDto> top5Voedsels);
         Task<IEnumerable<GerechtDto>> GetGerechtenMetTop5VoedselsAsync(IEnumerable<VoedselVoorraadDto> top5Voedsels);

        Task<IEnumerable<MaakGerechtDto>> GetGerechtenMetVoedselItemAsync(int voedselItemId);



}
