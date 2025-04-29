using System;
using Microsoft.EntityFrameworkCore;
using VoedselVoorraadbeheer.Persistence.Data;
using VoedselVoorraadbeheer.Persistence.Entities;
using VoedselVoorraadbeheer.Persistence.Repositories.Interfaces;

namespace VoedselVoorraadbeheer.Persistence.Repositories;

public class VoedselItemRepository : IVoedselItemRepository
{
     private readonly VoedselVoorraadbeheerContext _context;

        public VoedselItemRepository(VoedselVoorraadbeheerContext context)
        {
            _context = context;
        }

        public IEnumerable<VoedselItem> GetAll()
        {
            //oorspronkelijk return _context.VoedselItems.ToList();
            return _context.VoedselItems
            .Include(v => v.Voedselgroep)
            .Include(v => v.GerechtIngredienten)
            .Include(v => v.VoedselVoorraad)
            .ToList();
        }

                public VoedselItem GetById(int id)
        {
           // oorspronkelijk return _context.VoedselItems.FirstOrDefault(v =>v.Id  == id);
           return _context.VoedselItems
            .Include(v => v.Voedselgroep)
            .Include(v => v.GerechtIngredienten)
            .Include(v => v.VoedselVoorraad)
            .FirstOrDefault(v => v.Id == id);
        }

        public IEnumerable<VoedselItem> GetVoedselitemByVoedselGroep(int id)
        {
            return _context.VoedselItems.Where(v => v.IsVerwijderd == 0 && v.VoedselgroepId == id).ToList();

        }

        public bool DeleteVoedselItem(int id, out string errorMessage)
        {
            errorMessage = string.Empty;

            var voedselItem = _context.VoedselItems.Find(id);
            if (voedselItem == null)
            {
                errorMessage = "Het VoedselItem is niet gevonden.";
                return false;
            }

            bool heeftGekoppeldeVoedsel = _context.VoedselVoorraad.Any(v => v.VoedselItemId == id);
            if (heeftGekoppeldeVoedsel)
            {
                errorMessage = "Het VoedselItem kan niet worden verwijderd omdat het nog gekoppeld is aan Voedselrecords in de voorraad.";
                return false;
            }

            bool heeftGekoppeldeGerechtIngredient = _context.GerechtIngredienten.Any(gi => gi.VoedselItemId == id);
            if (heeftGekoppeldeGerechtIngredient)
            {
                errorMessage = "Het VoedselItem kan niet worden verwijderd omdat het nog gekoppeld is aan GerechtIngredient-records.";
                return false;
            }

            _context.VoedselItems.Remove(voedselItem);
            _context.SaveChanges();
            return true;
        }


        public bool AddVoedselItem(VoedselItem voedselItem)
        {

            if (_context.VoedselItems.Any(v => v.VoedselItemNaam == voedselItem.VoedselItemNaam))
            {
                return false;
            }


            _context.VoedselItems.Add(voedselItem);
            _context.SaveChanges();
            return true;
        }
        public Voedselgroep? GetVoedselgroepById(int id)
        {
            return _context.Voedselgroepen.Find(id);
        }

        public bool UpdateVoedselItem(int id, VoedselItem voedselitem)
        {
            var existing = _context.VoedselItems.FirstOrDefault(v => v.Id == id);
            if (existing == null)
                return false;

            existing.VoedselItemNaam = voedselitem.VoedselItemNaam;
            existing.Eenheid = voedselitem.Eenheid;
            _context.SaveChanges();
            return true;
        }


}
