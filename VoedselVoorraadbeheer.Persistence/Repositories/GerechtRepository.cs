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

    public GerechtRepository(VoedselVoorraadbeheerContext context)
    {
        _context = context;
    }
    public IEnumerable<GerechtDto> GetAllGerechten()
    {
        return _context.Gerechten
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
                                 VoedselgroepId = gi.VoedselItem.Voedselgroep.Id,
                                 VoedselgroepNaam = gi.VoedselItem.Voedselgroep.VoedselgroepNaam
                             }
                    }
                }).ToList()
            }) 
            .ToList();
    }

    public GerechtDto GetGerechtById(int id)
    {
        var x =   _context.Gerechten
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
                                 VoedselgroepId = gi.VoedselItem.Voedselgroep.Id,
                                 VoedselgroepNaam = gi.VoedselItem.Voedselgroep.VoedselgroepNaam
                             }
                    }
                }).ToList()
            })
        .FirstOrDefault(g => g.Id == id);

        return x;

    }

    public bool AddGerecht(Gerecht gerecht)
    {
        if (_context.Gerechten.Any(g => g.GerechtNaam == gerecht.GerechtNaam))
            return false;

        _context.Gerechten.Add(gerecht);
        _context.SaveChanges();
        return true;
    }

    public bool UpdateGerecht(int id, Gerecht gerecht)
    {
        var existing = _context.Gerechten.FirstOrDefault(g => g.Id == id);
        if (existing == null)
            return false;

        existing.GerechtNaam = gerecht.GerechtNaam;
        existing.GerechtPath = gerecht.GerechtPath;
        _context.SaveChanges();
        return true;
    }

    public bool DeleteGerecht(int id)
    {
        var gerecht = _context.Gerechten.FirstOrDefault(g => g.Id == id);
        if (gerecht == null)
            return false;

        var gerechtIngredienten = _context.GerechtIngredienten
                                          .Where(gi => gi.Id == id)
                                          .ToList();

        if (gerechtIngredienten.Any())
        {
            _context.GerechtIngredienten.RemoveRange(gerechtIngredienten);
        }

        _context.Gerechten.Remove(gerecht);

        _context.SaveChanges();

        return true;
    }

    public IEnumerable<GerechtGerechtIngredientDTO> GetIngrediëntenPerGerecht(int gerechtId)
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

        await _context.SaveChangesAsync();
        return true;
    }

}
