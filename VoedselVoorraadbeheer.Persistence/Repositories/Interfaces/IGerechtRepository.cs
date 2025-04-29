using System;
using VoedselVoorraadbeheer.Persistence.Entities;
using VoedselVoorraadbeheer.Persistence.Repositories.DTOs;

namespace VoedselVoorraadbeheer.Persistence.Repositories.Interfaces;

public interface IGerechtRepository
{
        IEnumerable<GerechtDto> GetAllGerechten();
        GerechtDto GetGerechtById(int id);
        bool AddGerecht(Gerecht gerecht);
        bool UpdateGerecht(int id, Gerecht gerecht);
        bool DeleteGerecht(int id);
        IEnumerable<GerechtGerechtIngredientDTO> GetIngrediëntenPerGerecht(int gerechtId);
        Task<bool> BereidGerechtAsync(int gerechtId, int aantalPorties);
}
