using System;
using VoedselVoorraadbeheer.Persistence.Entities;
using VoedselVoorraadbeheer.Persistence.Repositories.DTOs;

namespace VoedselVoorraadbeheer.Persistence.Repositories.Interfaces;

public interface IGerechtIngredientRepository
{
        Task<ResultDataModel<IEnumerable<IngredientDto>>> GetAllIngrediëntenAsync();
        Task<ResultDataModel<IngredientDto>> GetIngrediëntByIdAsync(int id);
        Task<ResultDataModel<GerechtIngredient>> AddIngrediëntAsync(GerechtIngredient newIngrediënt);
        Task<ResultDataModel<GerechtIngredient>> UpdateIngrediëntAsync(GerechtIngredient updatedIngrediënt);
        Task<ResultDataModel<GerechtIngredient>> DeleteIngrediënt(int id);
}
