using System;
using Microsoft.EntityFrameworkCore;
using VoedselVoorraadbeheer.Persistence.Data;
using VoedselVoorraadbeheer.Persistence.Entities;
using VoedselVoorraadbeheer.Persistence.Repositories.DTOs;
using VoedselVoorraadbeheer.Persistence.Repositories.Interfaces;

namespace VoedselVoorraadbeheer.Persistence.Repositories;

public class GerechtRepository : IGerechtRepository
{
    private readonly VoedselVoorraadbeheerContext _context;

    public GerechtRepository(VoedselVoorraadbeheerContext context, IGerechtIngredientRepository ingredientRepository)
    {
        _context = context;
    }
    public async Task<ResultDataModel<IEnumerable<GerechtDto>>> GetAllGerechtenAsync()
    {
        var resultModel = new ResultDataModel<IEnumerable<GerechtDto>>();

        try
        {
        var gerechten = await _context.Gerechten
            .Include(g => g.GerechtIngredienten)
             .ThenInclude(gi => gi.VoedselItem)
            .Select(g => new GerechtDto
            {
                Id = g.Id,
                GerechtNaam = g.GerechtNaam,
                GerechtPath = g.GerechtPath,
                FotoBestandsnaam = g.FotoBestandsnaam,
                IsVerwijderd = g.IsVerwijderd,
                GerechtIngredienten = g.GerechtIngredienten.Select(gi => new GerechtIngredientDto
                {
                    Id = gi.Id,
                    Eenheid = gi.Eenheid,
                    Hoeveelheid = gi.Hoeveelheid,
                    VoedselItem = gi.VoedselItem == null ? null : new VoedselItemDto
                    {
                        Id = gi.VoedselItem.Id,
                        VoedselItemNaam = gi.VoedselItem.VoedselItemNaam,
                        VoedselItemPath = gi.VoedselItem.VoedselItemPath,
                        Eenheid = gi.VoedselItem.Eenheid,
                        FotoBestandsnaam = gi.VoedselItem.FotoBestandsnaam,
                        Voedselgroep = gi.VoedselItem.Voedselgroep == null? null 
                            : new VoedselgroepDto{
                                 Id = gi.VoedselItem.Voedselgroep.Id,
                                 VoedselgroepNaam = gi.VoedselItem.Voedselgroep.VoedselgroepNaam
                             }
                    }
                }).ToList()
            }) 
            .ToListAsync();
            resultModel.Data =  gerechten;
        }
        catch (Exception ex)
        {
            resultModel.Errors.Add($"Er deed zich een onverwachte fout voor: {ex.Message}.");
            return resultModel; 
        }
        
        return resultModel;

    }

    public async Task<ResultDataModel<GerechtDto>> GetGerechtByIdAsync(int id)
    {
        var resultModel = new ResultDataModel<GerechtDto>();
        try
        {
        var gerecht =  await _context.Gerechten
        .Include(g => g.GerechtIngredienten)
        .ThenInclude(gi => gi.VoedselItem)
        .ThenInclude(vv => vv.VoedselVoorraad)
        .Select(g => new GerechtDto
            {
                Id = g.Id,
                GerechtNaam = g.GerechtNaam,
                GerechtPath = g.GerechtPath,
                FotoBestandsnaam = g.FotoBestandsnaam,
                IsVerwijderd = g.IsVerwijderd,
                GerechtIngredienten = g.GerechtIngredienten.Select(gi => new GerechtIngredientDto
                {
                    Id = gi.Id,
                    Eenheid = gi.Eenheid,
                    Hoeveelheid = gi.Hoeveelheid,
                    VoedselItem = gi.VoedselItem == null ? null : new VoedselItemDto
                    {
                        Id = gi.VoedselItem.Id,
                        VoedselItemNaam = gi.VoedselItem.VoedselItemNaam,
                        VoedselItemPath = gi.VoedselItem.VoedselItemPath,
                        Eenheid = gi.VoedselItem.Eenheid,
                        FotoBestandsnaam = gi.VoedselItem.FotoBestandsnaam,
                        Voedselgroep = gi.VoedselItem.Voedselgroep == null? null 
                            : new VoedselgroepDto{
                                 Id = gi.VoedselItem.Voedselgroep.Id,
                                 VoedselgroepNaam = gi.VoedselItem.Voedselgroep.VoedselgroepNaam
                             },
                       VoedselVoorraad = gi.VoedselItem.VoedselVoorraad
                        .Select(vv => new VoedselItemVoedselVoorraadDto{
                            DatumInVoorraad = vv.DatumInVoorraad,
                            Houdbaarheidsdatum = vv.Houdbaarheidsdatum,
                            Hoeveelheid = vv.Hoeveelheid,
                            isVerwijderd = vv.IsVerwijderd
                        })
                        .ToList()
                        
                    }
                }).ToList()
            })
        .FirstOrDefaultAsync(g => g.Id == id);
        resultModel.Data = gerecht;
        }
        catch (Exception ex)
        {
            resultModel.Errors.Add($"Er deed zich een onverwachte fout voor: {ex.Message}.");
            return resultModel; 
        }
        if (resultModel.Data == null)
        {
            resultModel.Errors.Add($"Het gerecht met Id {id} is niet gevonden.");
            return resultModel; 
       }
        return resultModel;
    }

    public async Task<ResultDataModel<Gerecht>> AddGerechtAsync(Gerecht gerecht)
    {
        var resultModel = new ResultDataModel<Gerecht>();

        var gezochtGerecht = await _context.Gerechten.AnyAsync(g => g.GerechtNaam == gerecht.GerechtNaam);
        if (gezochtGerecht)
        {
            resultModel.Errors.Add($"Er bestaat al een gerecht met naam {gerecht.GerechtNaam}");
            return resultModel;
        }

        _context.Gerechten.Add(gerecht);
        try
        {
            await _context.SaveChangesAsync();
        }
            catch (Exception ex)
        {
            resultModel.Errors.Add($"Er deed zich een onverwachte fout voor {ex.Message}.");
            return resultModel;

        }
        resultModel.Data = gerecht;
        return resultModel;
    }

    public async Task<ResultDataModel<Gerecht>> UpdateGerechtAsync(int id, Gerecht gerecht)
    {
        var resultModel = new ResultDataModel<Gerecht>();

        resultModel.Data = await _context.Gerechten.FirstOrDefaultAsync(g => g.Id == id);
        if (resultModel.Data == null)
        {
            resultModel.Errors.Add($"Het gerecht met Id {id} is niet gevonden");
            return resultModel;
        }


        resultModel.Data.GerechtNaam = gerecht.GerechtNaam;
        resultModel.Data.GerechtPath = gerecht.GerechtPath;
        resultModel.Data.FotoBestandsnaam = gerecht.FotoBestandsnaam ?? resultModel.Data.FotoBestandsnaam;
        resultModel.Data.IsVerwijderd = gerecht.IsVerwijderd;
        /*
        resultModel.Data.GerechtIngredienten = gerecht.GerechtIngredienten
                .Select(gi => new GerechtIngredient{
                    Id = gi.Id,
                    Hoeveelheid = gi.Hoeveelheid,
                    Eenheid = gi.Eenheid,
                    IsVerwijderd = gi.IsVerwijderd
                })
                .ToList();
        */
        
        try
        {
            await  _context.SaveChangesAsync();
        }
            catch (Exception ex)
        {
            resultModel.Errors.Add($"Er deed zich een onverwachte fout voor {ex.Message}.");
            return resultModel;

        }           
        return resultModel;
    }

    public async Task<ResultDataModel<Gerecht>> DeleteGerecht(int id)
    {
        var resultModel = new ResultDataModel<Gerecht>();

        var gerecht = await _context.Gerechten.FirstOrDefaultAsync(g => g.Id == id);
        if (gerecht == null)
        {
            resultModel.Errors.Add($"DHet gerecht met Id {id} werd niet gevonden.");
            return resultModel;
        }

        var gerechtIngredienten = _context.GerechtIngredienten
                                          .Where(gi => gi.Id == id)
                                          .ToList();

        if (gerechtIngredienten.Any())
        {
            _context.GerechtIngredienten.RemoveRange(gerechtIngredienten);
        }

        _context.Gerechten.Remove(gerecht);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            resultModel.Errors.Add($"Er deed zich een onverwachte fout voor {ex.Message}.");
            return resultModel;

        }
        resultModel.Data = gerecht;
         return resultModel;
    }

    private IEnumerable<GerechtGerechtIngredientDTO> GetIngrediëntenPerGerecht(int gerechtId)
    {
        var gerechtIngrediënten = _context.GerechtIngredienten
            .Where(gi => gi.Id == gerechtId && gi.IsVerwijderd == 0)
            .Join(_context.VoedselItems,
                gi => gi.VoedselItemId,
                vi => vi.Id,
                (gi, vi) => new { gi, vi })
            .Join(_context.Gerechten,
                g => g.gi.Id,
                g => g.Id,
                (g, gerecht) => new GerechtGerechtIngredientDTO
                {
                    GerechtIngredientId = g.gi.Id,
                    GerechtId = g.gi.Id,
                    GerechtNaam = gerecht.GerechtNaam,
                    VoedselItemId = g.vi.Id,
                    VoedselItemNaam = g.vi.VoedselItemNaam,
                    Hoeveelheid = g.gi.Hoeveelheid,
                    Eenheid = g.vi.Eenheid
                })
            .ToList();

        return gerechtIngrediënten;
    }

    public async Task<bool> BereidGerechtAsync(int gerechtId, int aantalPorties)
    {
        var gerecht = await _context.Gerechten.FirstOrDefaultAsync(g => g.Id == gerechtId);
        if (gerecht == null)
        {
            throw new ArgumentException($"Gerecht met ID {gerechtId} bestaat niet.");
        }
        if (aantalPorties == null || aantalPorties <= 0)
        {
            throw new ArgumentException($"Het aantal porties moet een positief geheel getal zijn.");
        }

        var ingrediënten = GetIngrediëntenPerGerecht(gerechtId);

        if (!ingrediënten.Any())
        {
            throw new ArgumentException($"Geen ingrediënten gevonden voor gerecht met ID {gerechtId}.");
        }


        foreach (GerechtGerechtIngredientDTO item in ingrediënten)
        {
            decimal benodigdeHoeveelheid = aantalPorties * item.Hoeveelheid;

            var voorraad = await _context.VoedselVoorraad
                .Where(v => v.VoedselItemId == item.VoedselItemId && v.IsVerwijderd == 0 && v.Houdbaarheidsdatum > DateTime.Now)
                .OrderBy(v => v.Houdbaarheidsdatum)
                .ToListAsync();

            decimal totaleBeschikbareHoeveelheid = voorraad.Sum(v => v.Hoeveelheid);

            if (totaleBeschikbareHoeveelheid < benodigdeHoeveelheid)
            {
                throw new InvalidOperationException(
                    $"Onvoldoende voorraad voor ingrediënt {item.VoedselItemNaam}. " +
                    $"Beschikbaar: {totaleBeschikbareHoeveelheid}, Nodig: {benodigdeHoeveelheid}.");
            }


            foreach (var voorraadItem in voorraad)
            {
                if (benodigdeHoeveelheid <= 0)
                    break;

                if (voorraadItem.Hoeveelheid <= benodigdeHoeveelheid)
                {
                    benodigdeHoeveelheid -= voorraadItem.Hoeveelheid;
                    _context.VoedselVoorraad.Remove(voorraadItem);
                }
                else
                {
                    voorraadItem.Hoeveelheid -= benodigdeHoeveelheid;
                    benodigdeHoeveelheid = 0;
                }
            }
        }

        try
        {
            await _context.SaveChangesAsync();

        }
        catch (Exception ex)
        {
            return false;

        }  
        return true;
    }

}
