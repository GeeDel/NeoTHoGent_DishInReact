using System;
using VoedselVoorraadbeheer.Persistence.Entities;
using VoedselVoorraadbeheer.Persistence.Repositories.DTOs;

namespace VoedselVoorraadbeheer.Persistence.Repositories.Interfaces;

public interface IVoedselVoorraadRepository
{
        bool AddVoedsel(VoedselVoorraad voedsel);
        bool UpdateVoedsel(int id, VoedselVoorraad voedsel);
        bool DeleteVoedsel(int id);
        Task<IEnumerable<VoedselVoorraadDto>> GetAllVoedselsAsync();
        Task<IEnumerable<VoedselVoorraadDto>> GetTop5VoedselsBijnaVervalAsync();
        Task<VoedselVoorraadDto> GetVoedselByIdAsync(int id);
        Task<IEnumerable<VoedselVoorraadDto>> GetVoedselByVoedselItemIdAsync(int id);
        Task<IEnumerable<VoedselVoorraadDto>> GetAllVervallijstAsync();


        Task<IEnumerable<MaakGerechtDto>> GetGerechtenMetTop5VoedselsAsync(IEnumerable<VoedselVoorraadDto> top5Voedsels);
        Task<IEnumerable<MaakGerechtDto>> GetGerechtenMetVoedselItemAsync(int voedselItemId);
}
