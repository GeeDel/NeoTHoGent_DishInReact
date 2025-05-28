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

        public async Task<ResultDataModel<IEnumerable<VoedselItemDto>>> GetAllAsync()
        {
            ResultDataModel<IEnumerable<VoedselItemDto>> resultDataModel= new ResultDataModel<IEnumerable<VoedselItemDto>>();
            //oorspronkelijk return _context.VoedselItems.ToList();
            try{
                resultDataModel.Data =  await _context.VoedselItems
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
                        Id = v.Id,
                        VoedselgroepNaam = v.Voedselgroep.VoedselgroepNaam,
                        IsVerwijderd = v.IsVerwijderd,
                    },
                    VoedselVoorraad = v.VoedselVoorraad.Select(  v =>  new VoedselItemVoedselVoorraadDto{
                        Id = v.Id,
                        DatumInVoorraad = v.DatumInVoorraad,
                        Houdbaarheidsdatum = v.Houdbaarheidsdatum,
                        Hoeveelheid = v.Hoeveelheid,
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
                .ToListAsync();
            }
            catch (Exception ex)
            {
                resultDataModel.Errors.Add($"Er deed zich een onverwachte fout voor {ex.Message}.");
                return resultDataModel;

            }
            if (resultDataModel.Data == null)
            {
                resultDataModel.Errors.Add($"Geen enkele voedselgroep gevonden.");
                return resultDataModel;
            }
            return resultDataModel;


        }

        public async Task<ResultDataModel<VoedselItemDto>> GetByIdAsync(int id)
        {
           // oorspronkelijk return _context.VoedselItems.FirstOrDefault(v =>v.Id  == id);
            ResultDataModel<VoedselItemDto> resultDataModel= new ResultDataModel<VoedselItemDto>();

            try
            {
                resultDataModel.Data =  await _context.VoedselItems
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
                        Id = v.Id,
                        VoedselgroepNaam = v.Voedselgroep.VoedselgroepNaam,
                        IsVerwijderd = v.IsVerwijderd,
                    },
                    VoedselVoorraad = v.VoedselVoorraad.Select(  v =>  new VoedselItemVoedselVoorraadDto{
                        Id = v.Id,
                        DatumInVoorraad = v.DatumInVoorraad,
                        Houdbaarheidsdatum = v.Houdbaarheidsdatum,
                        Hoeveelheid = v.Hoeveelheid,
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
                    .FirstOrDefaultAsync(v => v.Id == id);
            }
            catch (Exception ex)
            {
                resultDataModel.Errors.Add($"Er deed zich een onverwachte fout voor {ex.Message}.");
                return resultDataModel;

            }
        if (resultDataModel.Data == null){
                resultDataModel.Errors.Add($"Voedselitem met Id {id} is niet gevonden.");
                return resultDataModel;
        }
        return resultDataModel;            
        }

    public async Task<ResultDataModel<VoedselItem>>  DeleteVoedselItem(int id)
        {
            var resultModel = new ResultDataModel<VoedselItem>();

            var voedselItem = await _context.VoedselItems.FindAsync(id);
            if (voedselItem == null)
            {
                 resultModel.Errors.Add($"De voedselgroep met Id {id} werd niet gevonden.");
                 return resultModel;
            }

            bool heeftGekoppeldeVoedsel = _context.VoedselVoorraad.Any(v => v.VoedselItemId == id);
            if (heeftGekoppeldeVoedsel)
            {
                resultModel.Errors.Add($"Het item met Id {id}  - {voedselItem.VoedselItemNaam} kan niet worden verwijderd: gekoppeld aan items voorraad.");
                return resultModel;
            }

            bool heeftGekoppeldeGerechtIngredient = _context.GerechtIngredienten.Any(gi => gi.VoedselItemId == id);
            if (heeftGekoppeldeGerechtIngredient)
            {
                resultModel.Errors.Add($"Het item met Id {id} kan niet worden verwijderd: gekoppeld aan items ingrediënt.");
                return resultModel;

            }
            _context.VoedselItems.Remove(voedselItem);


            try
            {
                await _context.SaveChangesAsync();

            }
            catch (Exception ex)
            {
                resultModel.Errors.Add($"Er deed zich een onverwachte fout voor {ex.Message}.");
                return resultModel;

            }
                resultModel.Data = voedselItem;
                return resultModel;
        }


        public async Task<ResultDataModel<VoedselItem>> AddVoedselItemAsync(VoedselItem voedselItem)
        {
            var resultModel = new ResultDataModel<VoedselItem>();


            if (_context.VoedselItems.Any(v => v.VoedselItemNaam == voedselItem.VoedselItemNaam))
            {
                resultModel.Errors.Add($"We vondel al een voedselgroep met naam  {voedselItem.VoedselItemNaam}");
                return resultModel;
            }
            _context.VoedselItems.Add(voedselItem);
            try{
                await _context.SaveChangesAsync();
            }
                catch (Exception ex)
            {
                resultModel.Errors.Add($"Er deed zich een onverwachte fout voor {ex.Message}.");
                return resultModel;

            }
            resultModel = new ResultDataModel<VoedselItem> { Data = voedselItem };
            return resultModel;
        }
        public async Task<ResultDataModel<Voedselgroep>> GetVoedselgroepById(int id)
        {
            var resultModel = new ResultDataModel<Voedselgroep>();

            var result = await _context.Voedselgroepen.FindAsync(id);
            if (!resultModel.Success)
            {
                resultModel.Errors.Add($"We vonden geen voedselgroep met Id  {id}");
                return resultModel;
            }
            resultModel.Data = result;
            return resultModel;
        }


        public async Task<ResultDataModel<VoedselItem>> UpdateVoedselItemAsync(int id, VoedselItem voedselItem)
        {
            var resultModel = new ResultDataModel<VoedselItem>();
            var existing = await _context.VoedselItems.FirstOrDefaultAsync(v => v.Id == id);


            if (existing == null)
            {
                resultModel.Errors.Add($"Geen item gevonden met Id  {voedselItem.Id}");
                return resultModel;
            }

            existing.VoedselItemNaam = voedselItem.VoedselItemNaam;
            existing.VoedselItemPath = voedselItem.VoedselItemPath;
            existing.Eenheid = voedselItem.Eenheid;
            existing.IsVerwijderd = voedselItem.IsVerwijderd;
            existing.FotoBestandsnaam = voedselItem.FotoBestandsnaam == null ? existing.FotoBestandsnaam : voedselItem.FotoBestandsnaam;
            existing.VoedselgroepId = voedselItem.Id;
            try
            {
                await _context.SaveChangesAsync();

            }
            catch (Exception ex)
            {
                resultModel.Errors.Add($"Er deed zich een onverwachte fout voor {ex.Message}.");
                return resultModel;

            }
            resultModel.Data = existing;
            return resultModel;
        }

    public Task<IEnumerable<VoedselItemDto>> GetVoedselitemByVoedselGroep(int id)
    {
        throw new NotImplementedException();
    }
}
