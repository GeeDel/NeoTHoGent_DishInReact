using System;
using System.Net.Http.Headers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using VoedselVoorraadbeheer.Persistence.Data;
using VoedselVoorraadbeheer.Persistence.Entities;
using VoedselVoorraadbeheer.Persistence.Repositories.DTOs;
using VoedselVoorraadbeheer.Persistence.Repositories.Interfaces;

namespace VoedselVoorraadbeheer.Persistence.Repositories;

public class GerechtIngredientRepository : IGerechtIngredientRepository
{
      private readonly VoedselVoorraadbeheerContext _context;

        public GerechtIngredientRepository(VoedselVoorraadbeheerContext context)
        {
            _context = context;
        }
        public  async Task<ResultDataModel<IEnumerable<IngredientDto>>> GetAllIngrediëntenAsync()
        {
            ResultDataModel<IEnumerable<IngredientDto>> resultDataModel= new ResultDataModel<IEnumerable<IngredientDto>>();

            try
            {
                resultDataModel.Data = await _context.GerechtIngredienten
                    .Include(gi => gi.Gerecht)
                    .Include(gi => gi.VoedselItem)
                    .ThenInclude(gi => gi.VoedselVoorraad)
                    .Select(gi => new IngredientDto{
                        Id = gi.Id,
                        Hoeveelheid = gi.Hoeveelheid,
                        Eenheid = gi.Eenheid,
                        IsVerwijderd = gi.IsVerwijderd,
                        VoedselItem =  new VoedselItemDto{
                            Id = gi.VoedselItem.Id,
                            VoedselItemNaam = gi.VoedselItem.VoedselItemNaam,
                            VoedselItemPath = gi.VoedselItem.VoedselItemPath,
                            Eenheid = gi.VoedselItem.Eenheid,
                            FotoBestandsnaam = gi.VoedselItem.FotoBestandsnaam,
                            Voedselgroep = new VoedselgroepDto{
                                Id = gi.VoedselItem.Voedselgroep.Id,
                                VoedselgroepNaam = gi.VoedselItem.Voedselgroep.VoedselgroepNaam,
                                IsVerwijderd = gi.VoedselItem.Voedselgroep.IsVerwijderd      
                            },
                            GerechtIngrediënten = gi.VoedselItem.GerechtIngredienten.Select(vi => new VoedselItemIngredientDto{
                                Id  = vi.Id,
                                Hoeveelheid = vi.Hoeveelheid,
                                Eenheid = vi.Eenheid,
                                IsVerwijderd = vi.IsVerwijderd,
                            }).ToList(),
                            VoedselVoorraad = gi.VoedselItem.VoedselVoorraad.Select( vv => new VoedselItemVoedselVoorraadDto
                            {
                                VoedselId = vv.Id,
                                DatumInVoorraad = vv.DatumInVoorraad,
                                Houdbaarheidsdatum = vv.Houdbaarheidsdatum,
                                Hoeveelheid = vv.Hoeveelheid,
                                isVerwijderd = vv.IsVerwijderd
                            }).ToList()
                        }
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
                resultDataModel.Errors.Add($"Geen enkele ingrediënt gevonden.");
                return resultDataModel;
            }           
            return resultDataModel;

   }

        public async Task<ResultDataModel<IngredientDto>> GetIngrediëntByIdAsync(int id)
        {
            ResultDataModel<IngredientDto> resultDataModel= new ResultDataModel<IngredientDto>();

            try
            {
            resultDataModel.Data = await _context.GerechtIngredienten
                .Include(gi => gi.Gerecht)
                .Include(gi => gi.VoedselItem)
                .ThenInclude(gi => gi.VoedselVoorraad)
                .Select(gi => new IngredientDto{
                    Id = gi.Id,
                    Hoeveelheid = gi.Hoeveelheid,
                    Eenheid = gi.Eenheid,
                    IsVerwijderd = gi.IsVerwijderd,
                    VoedselItem =  new VoedselItemDto{
                        Id = gi.VoedselItem.Id,
                        VoedselItemNaam = gi.VoedselItem.VoedselItemNaam,
                        VoedselItemPath = gi.VoedselItem.VoedselItemPath,
                        Eenheid = gi.VoedselItem.Eenheid,
                        FotoBestandsnaam = gi.VoedselItem.FotoBestandsnaam,
                        Voedselgroep = new VoedselgroepDto{
                            Id = gi.VoedselItem.Voedselgroep.Id,
                            VoedselgroepNaam = gi.VoedselItem.Voedselgroep.VoedselgroepNaam,
                            IsVerwijderd = gi.VoedselItem.Voedselgroep.IsVerwijderd      
                        },
                        GerechtIngrediënten = gi.VoedselItem.GerechtIngredienten.Select(vi => new VoedselItemIngredientDto{
                            Id  = vi.Id,
                            Hoeveelheid = vi.Hoeveelheid,
                            Eenheid = vi.Eenheid,
                            IsVerwijderd = vi.IsVerwijderd,
                        }).ToList(),
                        VoedselVoorraad = gi.VoedselItem.VoedselVoorraad.Select( vv => new VoedselItemVoedselVoorraadDto
                        {
                            VoedselId = vv.Id,
                            DatumInVoorraad = vv.DatumInVoorraad,
                            Houdbaarheidsdatum = vv.Houdbaarheidsdatum,
                            Hoeveelheid = vv.Hoeveelheid,
                            isVerwijderd = vv.IsVerwijderd
                        }).ToList()
                    }
                })
                .FirstOrDefaultAsync(gi => gi.Id == id);
            }
            catch (Exception ex)
            {
                resultDataModel.Errors.Add($"Er deed zich een onverwachte fout voor {ex.Message}.");
                return resultDataModel;

            }
         if (resultDataModel.Data == null){
                resultDataModel.Errors.Add($"Ingrediënt met Id {id} is niet gevonden.");
                return resultDataModel;
        }           
            return resultDataModel;
        }

        public async Task<ResultDataModel<GerechtIngredient>> AddIngrediëntAsync(GerechtIngredient newIngrediënt)
        {
            ResultDataModel<GerechtIngredient> resultModel = new ResultDataModel<GerechtIngredient>();

            _context.GerechtIngredienten.Add(newIngrediënt);
            try{
               await _context.SaveChangesAsync();
            }
                catch (Exception ex)
            {
                resultModel.Errors.Add($"Er deed zich een onverwachte fout voor {ex.Message}.");
                return resultModel;

            }
            resultModel.Data  = newIngrediënt;
            return resultModel;
        }

        public async Task<ResultDataModel<GerechtIngredient>> UpdateIngrediëntAsync(GerechtIngredient updatedIngrediënt)
        {
            var resultModel = new ResultDataModel<GerechtIngredient>();

            var existingIngrediënt = await _context.GerechtIngredienten.FirstOrDefaultAsync(x => x.Id == updatedIngrediënt.Id);
            if (existingIngrediënt == null)
            {
                resultModel.Errors.Add($"Geen item gevonden met Id  {updatedIngrediënt.Id}");
                return resultModel;
            }
            existingIngrediënt.Eenheid = updatedIngrediënt.Eenheid;
            existingIngrediënt.Hoeveelheid = updatedIngrediënt.Hoeveelheid;
            existingIngrediënt.IsVerwijderd = updatedIngrediënt.IsVerwijderd;
            existingIngrediënt.VoedselItemId = updatedIngrediënt.VoedselItemId;
            existingIngrediënt.GerechtId = updatedIngrediënt.GerechtId;
            try
            {
                await _context.SaveChangesAsync();

            }
            catch (Exception ex)
            {
                resultModel.Errors.Add($"Er deed zich een onverwachte fout voor {ex.Message}.");
                return resultModel;
            }
            resultModel.Data = existingIngrediënt;
            return resultModel;
        }

        public  async Task<ResultDataModel<GerechtIngredient>> DeleteIngrediënt(int id)
        {
            var resultModel = new ResultDataModel<GerechtIngredient>();
            var ingrediënt = await  _context.GerechtIngredienten.FirstOrDefaultAsync(x => x.Id == id);
            if (ingrediënt == null)
            {
                resultModel.Errors.Add($"Geen ingrediënt gevonden met Id  {id}");
                return resultModel;
            }

            _context.GerechtIngredienten.Remove(ingrediënt);

            try
            {
                await _context.SaveChangesAsync();

            }
            catch (Exception ex)
            {
                resultModel.Errors.Add($"Er deed zich een onverwachte fout voor {ex.Message}.");
                return resultModel;

            }
                resultModel.Data = ingrediënt;
                return resultModel;
        }

}
