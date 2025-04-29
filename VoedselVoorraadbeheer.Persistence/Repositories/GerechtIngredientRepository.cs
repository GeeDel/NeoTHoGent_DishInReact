using System;
using Microsoft.EntityFrameworkCore;
using VoedselVoorraadbeheer.Persistence.Data;
using VoedselVoorraadbeheer.Persistence.Entities;
using VoedselVoorraadbeheer.Persistence.Repositories.Interfaces;

namespace VoedselVoorraadbeheer.Persistence.Repositories;

public class GerechtIngredientRepository : IGerechtIngredientRepository
{
      private readonly VoedselVoorraadbeheerContext _context;

        public GerechtIngredientRepository(VoedselVoorraadbeheerContext context)
        {
            _context = context;
        }
        public IEnumerable<GerechtIngredient> GetAllIngrediënten()
        {
            return _context.GerechtIngredienten
                .Include(gi => gi.Gerecht)
                .Include(gi => gi.VoedselItem)
                .ToList();
        }

        public GerechtIngredient? GetIngrediëntById(int id)
        {
            return _context.GerechtIngredienten
                .Include(gi => gi.Gerecht)
                .Include(gi => gi.VoedselItem)
                .FirstOrDefault(gi => gi.Id == id);
        }

        public GerechtIngredient AddIngrediënt(GerechtIngredient newIngrediënt)
        {
            _context.GerechtIngredienten.Add(newIngrediënt);
            _context.SaveChanges();
            return newIngrediënt;
        }

        public bool UpdateIngrediënt(GerechtIngredient updatedIngrediënt)
        {
            var existingIngrediënt = _context.GerechtIngredienten.FirstOrDefault(x => x.Id == updatedIngrediënt.Id);
            if (existingIngrediënt == null)
            {
                return false;
            }

            existingIngrediënt.Hoeveelheid = updatedIngrediënt.Hoeveelheid;

            _context.SaveChanges();
            return true;
        }

        public bool DeleteIngrediënt(int id)
        {
            var ingrediënt = _context.GerechtIngredienten.FirstOrDefault(x => x.Id == id);
            if (ingrediënt == null)
            {
                return false;
            }

            _context.GerechtIngredienten.Remove(ingrediënt);
            _context.SaveChanges();
            return true;
        }

}
