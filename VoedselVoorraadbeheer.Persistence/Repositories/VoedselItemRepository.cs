using System;
using Microsoft.EntityFrameworkCore;
using VoedselVoorraadbeheer.Persistence.Data;
using VoedselVoorraadbeheer.Persistence.Entities;
using VoedselVoorraadbeheer.Persistence.Repositories.DTOs;
using VoedselVoorraadbeheer.Persistence.Repositories.Interfaces;

namespace VoedselVoorraadbeheer.Persistence.Repositories;

public class VoedselItemRepository : IVoedselItemRepository
{
     private readonly VoedselVoorraadbeheerContext _context;

        public VoedselItemRepository(VoedselVoorraadbeheerContext context)
        {
            _context = context;
        }

        public IEnumerable<VoedselItemDto> GetAll()
        {
            //oorspronkelijk return _context.VoedselItems.ToList();
            var vis = _context.VoedselItems
            .Include(v => v.Voedselgroep)
            .Include(v => v.GerechtIngredienten)
            .Include(v => v.VoedselVoorraad)
            .Select(v => new VoedselItemDto
            {
                Id = v.Id,
                VoedselItemNaam = v.VoedselItemNaam,
                VoedselItemPath = v.VoedselItemPath,
                Eenheid = v.Eenheid,
                FotoBestandsnaam = v.FotoBestandsnaam,
                Voedselgroep = new VoedselgroepDto
                {
                    VoedselgroepId = v.Id,
                    VoedselgroepNaam = v.VoedselItemNaam
                },
                VoedselVoorraad = v.VoedselVoorraad.Select(  v =>  new VoedselVoorraadDto{
                    VoedselId = v.Id,
                    VoedselNaam = v.VoedselItem.VoedselItemNaam,
                    VoedselItemPath = v.VoedselItem.VoedselItemPath,
                    VoedselEenheid = v.VoedselItem.Eenheid,
                    DatumInVoorraad = v.DatumInVoorraad,
                    Houdbaarheidsdatum = v.Houdbaarheidsdatum,
                    VoedselItemId = v.VoedselItem.Id,
                    VoedselgroepNaam = v.VoedselItem.Voedselgroep.VoedselgroepNaam,
                    isVerwijderd = v.IsVerwijderd

                }
                ).ToList(),
                GerechtIngrediënten = v.GerechtIngredienten.Select( v => new VoedselItemIngredientDto{

                    Id = v.Id,
                    Hoeveelheid = v.Hoeveelheid,
                    Eenheid = v.Eenheid,
                    IsVerwijderd = v.IsVerwijderd


                }).ToList()
                })
            .ToList();


            return vis;
        }

        public VoedselItemDto GetById(int id)
        {
           // oorspronkelijk return _context.VoedselItems.FirstOrDefault(v =>v.Id  == id);

            var vi = _context.VoedselItems
            .Include(v => v.Voedselgroep)
            .Include(v => v.GerechtIngredienten)
            .Include(v => v.VoedselVoorraad)
            .Select(v => new VoedselItemDto
            {
                Id = v.Id,
                VoedselItemNaam = v.VoedselItemNaam,
                VoedselItemPath = v.VoedselItemPath,
                Eenheid = v.Eenheid,
                FotoBestandsnaam = v.FotoBestandsnaam,
                Voedselgroep = new VoedselgroepDto
                {
                    VoedselgroepId = v.Id,
                    VoedselgroepNaam = v.VoedselItemNaam
                },
                VoedselVoorraad = v.VoedselVoorraad.Select(  v =>  new VoedselVoorraadDto{
                    VoedselId = v.Id,
                    VoedselNaam = v.VoedselItem.VoedselItemNaam,
                    VoedselItemPath = v.VoedselItem.VoedselItemPath,
                    VoedselEenheid = v.VoedselItem.Eenheid,
                    DatumInVoorraad = v.DatumInVoorraad,
                    Houdbaarheidsdatum = v.Houdbaarheidsdatum,
                    VoedselItemId = v.VoedselItem.Id,
                    VoedselgroepNaam = v.VoedselItem.Voedselgroep.VoedselgroepNaam,
                    isVerwijderd = v.IsVerwijderd

                }
                ).ToList(),
                GerechtIngrediënten = v.GerechtIngredienten.Select( v => new VoedselItemIngredientDto{

                    Id = v.Id,
                    Hoeveelheid = v.Hoeveelheid,
                    Eenheid = v.Eenheid,
                    IsVerwijderd = v.IsVerwijderd


                }).ToList()
                })
                .ToList()
            .FirstOrDefault(v => v.Id == id);

        
        return vi;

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


        public ResultDataModel<VoedselItem> AddVoedselItem(VoedselItem voedselItem)
        {
            var resultModel = new ResultDataModel<VoedselItem>();


            if (_context.VoedselItems.Any(v => v.VoedselItemNaam == voedselItem.VoedselItemNaam))
            {
                resultModel.Errors.Add($"We vondel al een voedselgroep met naam  {voedselItem.VoedselItemNaam}");
                return resultModel;
            }


            _context.VoedselItems.Add(voedselItem);
            try{
            _context.SaveChanges();
            }
                catch (Exception ex)
            {
                resultModel.Errors.Add($"Er deed zich een onverwachte fout voor {ex.Message}.");
                return resultModel;

            }
            resultModel = new ResultDataModel<VoedselItem> { Data = voedselItem };
            return resultModel;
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

    public IEnumerable<VoedselItemDto> GetVoedselitemByVoedselGroep(int id)
    {
        throw new NotImplementedException();
    }
}
