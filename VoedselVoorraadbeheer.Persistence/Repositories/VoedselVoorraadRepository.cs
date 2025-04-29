using System;
using Microsoft.EntityFrameworkCore;
using VoedselVoorraadbeheer.Persistence.Data;
using VoedselVoorraadbeheer.Persistence.Entities;
using VoedselVoorraadbeheer.Persistence.Repositories.DTOs;
using VoedselVoorraadbeheer.Persistence.Repositories.Interfaces;

namespace VoedselVoorraadbeheer.Persistence.Repositories;

public class VoedselVoorraadRepository : IVoedselVoorraadRepository
{
     private readonly VoedselVoorraadbeheerContext _context;

        public VoedselVoorraadRepository(VoedselVoorraadbeheerContext context)
        {
            _context = context;
        }
        private VoedselVoorraadDto MapToVoedselDto(VoedselVoorraad voedsel)
        {
            return new VoedselVoorraadDto
            {
                VoedselId = voedsel.VoedselItemId,
                VoedselNaam = voedsel.VoedselItem.VoedselItemNaam,
                Hoeveelheid = voedsel.Hoeveelheid,
                Houdbaarheidsdatum = voedsel.Houdbaarheidsdatum,
                DatumInVoorraad = voedsel.DatumInVoorraad,
                VoedselItemId = voedsel.VoedselItemId,
                VoedselItemNaam = voedsel.VoedselItem.VoedselItemNaam,
                VoedselItemPath = voedsel.VoedselItem.VoedselItemPath,
                VoedselgroepNaam = voedsel.VoedselItem.Voedselgroep.VoedselgroepNaam,
                VoedselEenheid = voedsel.VoedselItem.Eenheid,
            };
        }


        public async Task<IEnumerable<VoedselVoorraadDto>> GetAllVoedselsAsync()
        {
            var voedsels = await _context.VoedselVoorraad
                .Include(v => v.VoedselItem)
                .ThenInclude(i => i.Voedselgroep)
                .Where(v => v.Houdbaarheidsdatum > DateTime.Now )
                .ToListAsync();

            var result = voedsels.Select(v => MapToVoedselDto(v)).ToList();

            return result;
        }

        public async Task<IEnumerable<VoedselVoorraadDto>> GetAllVervallijstAsync()
        {
            var voedsels = await _context.VoedselVoorraad
                .Include(v => v.VoedselItem)
                .ThenInclude(i => i.Voedselgroep)
                .Where(v => v.Houdbaarheidsdatum <= DateTime.Now)
                .ToListAsync();

            var result = voedsels
                .Select(v => MapToVoedselDto(v))
                .OrderBy(dto => dto.Houdbaarheidsdatum)
                .ToList();

            return result;
        }


        //public Voedsel GetVoedselById(int id)
        //{
        //    return _context.Voedsels.FirstOrDefault(v => v.VoedselId == id);
        //}

        public async Task<VoedselVoorraadDto> GetVoedselByIdAsync(int id)
        {
            var voedsel = await _context.VoedselVoorraad
                .Include(v => v.VoedselItem)
                .ThenInclude(i => i.Voedselgroep)
                .Where(v => v.IsVerwijderd == 0 && v.Id == id)
                .FirstOrDefaultAsync();

            if (voedsel == null)
            {
                return null;
            }

            return MapToVoedselDto(voedsel);
        }

        public async Task<IEnumerable<VoedselVoorraadDto>> GetVoedselByVoedselItemIdAsync(int id)
        {
            var voedsels = await _context.VoedselVoorraad
                .Include(v => v.VoedselItem)
                .ThenInclude(i => i.Voedselgroep)
                .Where(v => v.IsVerwijderd == 0 && v.VoedselItemId == id && v.Houdbaarheidsdatum > DateTime.Now)
                .ToListAsync();

            var result = voedsels
                .Select(v => MapToVoedselDto(v))
                .OrderBy(dto => dto.Houdbaarheidsdatum)
                .ToList();

            return result;
        }


        public bool AddVoedsel(VoedselVoorraad voedsel)
        {
            _context.VoedselVoorraad.Add(voedsel);
            _context.SaveChanges();
            return true;
        }

        public bool UpdateVoedsel(int id, VoedselVoorraad voedsel)
        {
            var existing = _context.VoedselVoorraad.FirstOrDefault(v => v.Id == id );
            if (existing == null)
                return false;

            existing.Hoeveelheid = voedsel.Hoeveelheid;

            _context.SaveChanges();
            return true;
        }

        public bool DeleteVoedsel(int id)
        {
            var voedsel = _context.VoedselVoorraad.FirstOrDefault(v => v.Id == id);
            if (voedsel == null)
                return false;

            _context.VoedselVoorraad.Remove(voedsel);
            _context.SaveChanges();
            return true;
        }
        public async Task<decimal> GetVoedselInVoorraadAsync(int voedselItemId)
        {

            var voorraad = await _context.VoedselVoorraad
                .Where(v => v.VoedselItemId == voedselItemId && v.Houdbaarheidsdatum > DateTime.Now)                
                .SumAsync(v => v.Hoeveelheid); 

                return voorraad;
        }
        public async Task<IEnumerable<VoedselVoorraadDto>> GetTop5VoedselsBijnaVervalAsync()
        {
            var voedsels = await _context.VoedselVoorraad
                .Include(v => v.VoedselItem)
                .ThenInclude(i => i.Voedselgroep)
                .Where(v => v.Houdbaarheidsdatum > DateTime.Now)
                .OrderBy(v => v.Houdbaarheidsdatum)
                .Take(5)
                .ToListAsync();

            var result = voedsels
                .Select(v => MapToVoedselDto(v))
                .ToList();

            return result;
        }

        public async Task<IEnumerable<MaakGerechtDto>> GetGerechtenMetTop5VoedselsAsync(IEnumerable<VoedselVoorraadDto> top5Voedsels)
        {
            var samengevoegdeVoedsels = top5Voedsels
                .GroupBy(v => v.VoedselItemId)
                .Select(g => new VoedselVoorraadDto
                {
                    VoedselItemId = g.Key,
                    Hoeveelheid = g.Sum(v => v.Hoeveelheid),
                })
                .ToList();


            var voedselIds = samengevoegdeVoedsels
                .Select(v => v.VoedselItemId)
                .ToList();

            var gerechten = await _context.Gerechten
                .Include(g => g.GerechtIngredienten)
                .ThenInclude(gi => gi.VoedselItem)
                .Where(g => g.GerechtIngredienten.Any(gi => voedselIds.Contains(gi.VoedselItemId)))
                .ToListAsync();


            var result = new List<MaakGerechtDto>();

            foreach (var gerecht in gerechten)
            {
                int maxAantal = int.MaxValue;

                foreach (var ingredient in gerecht.GerechtIngredienten)
                {
                    var voedselVanTop5Voedsels = samengevoegdeVoedsels
                        .FirstOrDefault(v => v.VoedselItemId == ingredient.VoedselItemId);

                    if (voedselVanTop5Voedsels != null)
                    {

                        var mogelijkAantal = (int)(voedselVanTop5Voedsels.Hoeveelheid / ingredient.Hoeveelheid);
                        maxAantal = Math.Min(maxAantal, mogelijkAantal);

                    }
                    else
                    {
                        var voorraad = await GetVoedselInVoorraadAsync(ingredient.VoedselItemId);

                        if (voorraad <= 0)
                        {
                            maxAantal = 0;
                            break;
                        }

                        var mogelijkAantal = (int)(voorraad / ingredient.Hoeveelheid);
                        maxAantal = Math.Min(maxAantal, mogelijkAantal);

                    }
                }

                result.Add(new MaakGerechtDto
                {
                    GerechtId = gerecht.Id,
                    Naam = gerecht.GerechtNaam,
                    MaxAantalTeMaken = maxAantal,
                    GerechtPath = gerecht.GerechtPath,
                });
            }

            return result;
        }

        public async Task<IEnumerable<MaakGerechtDto>> GetGerechtenMetVoedselItemAsync(int voedselItemId)
        {

            var gerechten = await _context.Gerechten
                .Include(g => g.GerechtIngredienten)
                .ThenInclude(gi => gi.VoedselItem)
                .Where(g => g.GerechtIngredienten.Any(gi => gi.VoedselItemId == voedselItemId))
                .ToListAsync();

            var result = new List<MaakGerechtDto>();

            foreach (var gerecht in gerechten)
            {
                int maxAantal = int.MaxValue;

                foreach (var ingredient in gerecht.GerechtIngredienten)
                {
                    var voorraad = await GetVoedselInVoorraadAsync(ingredient.VoedselItemId);

                    if (voorraad <= 0)
                    {
                        maxAantal = 0;
                        break; 
                    }

                    var mogelijkAantal = (int)(voorraad / ingredient.Hoeveelheid);
                    maxAantal = Math.Min(maxAantal, mogelijkAantal); 
                }

                result.Add(new MaakGerechtDto
                {
                    GerechtId = gerecht.Id,
                    Naam = gerecht.GerechtNaam,
                    MaxAantalTeMaken = maxAantal,
                    GerechtPath = gerecht.GerechtPath
                });
            }


            return result.OrderByDescending(g => g.MaxAantalTeMaken).ToList();
        }


}
