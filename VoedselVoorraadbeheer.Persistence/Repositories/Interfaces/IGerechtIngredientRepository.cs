using System;
using VoedselVoorraadbeheer.Persistence.Entities;
using VoedselVoorraadbeheer.Persistence.Repositories.DTOs;

namespace VoedselVoorraadbeheer.Persistence.Repositories.Interfaces;

public interface IGerechtIngredientRepository
{
        IEnumerable<IngredientDto> GetAllIngrediënten();
        IngredientDto? GetIngrediëntById(int id);
        GerechtIngredient AddIngrediënt(GerechtIngredient newIngrediënt);
        bool UpdateIngrediënt(GerechtIngredient updatedIngrediënt);
        bool DeleteIngrediënt(int id);
}
