using System;
using VoedselVoorraadbeheer.Persistence.Entities;
using VoedselVoorraadbeheer.Persistence.Repositories.DTOs;

namespace VoedselVoorraadbeheer.Persistence.Repositories.Interfaces;

public interface IGerechtRepository
{
        Task<ResultDataModel<IEnumerable<GerechtDto>>> GetAllGerechtenAsync();
        Task<ResultDataModel<GerechtDto>> GetGerechtByIdAsync(int id);
        Task<ResultDataModel<Gerecht>> AddGerechtAsync(Gerecht gerecht);
        Task<ResultDataModel<Gerecht>> UpdateGerechtAsync(int id, Gerecht gerecht);
        Task<ResultDataModel<Gerecht>> DeleteGerecht(int id);
        IEnumerable<GerechtGerechtIngredientDTO> GetIngrediëntenPerGerecht(int gerechtId);
        Task<bool> BereidGerechtAsync(int gerechtId, int aantalPorties);
}
