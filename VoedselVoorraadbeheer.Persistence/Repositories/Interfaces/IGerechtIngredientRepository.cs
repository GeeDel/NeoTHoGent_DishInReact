using System;
using VoedselVoorraadbeheer.Persistence.Entities;

namespace VoedselVoorraadbeheer.Persistence.Repositories.Interfaces;

public interface IGerechtIngredientRepository
{
        IEnumerable<GerechtIngredient> GetAllIngrediënten();
        GerechtIngredient? GetIngrediëntById(int id);
        GerechtIngredient AddIngrediënt(GerechtIngredient newIngrediënt);
        bool UpdateIngrediënt(GerechtIngredient updatedIngrediënt);
        bool DeleteIngrediënt(int id);
}
