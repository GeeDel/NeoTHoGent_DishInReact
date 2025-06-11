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
        private VoedselVoorraadDto MapToVoedselDto(VoedselVoorraad voorraad)
        {
            return new VoedselVoorraadDto
            {
                Id = voorraad.Id,
                VoedselNaam = voorraad.VoedselItem.VoedselItemNaam,
                Hoeveelheid = voorraad.Hoeveelheid,
                Houdbaarheidsdatum = voorraad.Houdbaarheidsdatum,
                DatumInVoorraad = voorraad.DatumInVoorraad,
                VoedselItemId = voorraad.VoedselItemId,
                VoedselItemNaam = voorraad.VoedselItem.VoedselItemNaam,
                VoedselItemPath = voorraad.VoedselItem.VoedselItemPath,
                VoedselgroepNaam = voorraad.VoedselItem.Voedselgroep.VoedselgroepNaam,
                VoedselEenheid = voorraad.VoedselItem.Eenheid,
                FotoBestandsnaam = voorraad.VoedselItem.FotoBestandsnaam,
            };
        }


        public async Task<ResultDataModel<IEnumerable<VoedselVoorraadDto>>> GetAllVoorraadAsync()
        {
            ResultDataModel<IEnumerable<VoedselVoorraadDto>> resultDataModel= new ResultDataModel<IEnumerable<VoedselVoorraadDto>>();
            try
            {
                var voedsels = await _context.VoedselVoorraad
                .Include(v => v.VoedselItem)
                .ThenInclude(i => i.Voedselgroep)
                .ToListAsync();

                // .Where(v => v.Houdbaarheidsdatum > DateTime.Now )

                resultDataModel.Data  = voedsels.Select(v => MapToVoedselDto(v)).ToList();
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

        public async Task<ResultDataModel<VoedselVoorraadDto>> GetVoorraadByIdAsync(int id)
        {
            var resultModel = new ResultDataModel<VoedselVoorraadDto>();
            var voorraad = await _context.VoedselVoorraad
                .Include(v => v.VoedselItem)
                .ThenInclude(i => i.Voedselgroep)
                .Where(v => v.IsVerwijderd == 0 && v.Id == id)
                .FirstOrDefaultAsync();

            if (voorraad == null)
            {
                resultModel.Errors.Add($"De voedselgroep met Id {id} werd niet gevonden.");
                return resultModel;
            }
                resultModel.Data = MapToVoedselDto(voorraad);
                return resultModel; //MapToVoedselDto(voedsel);
        }

        private VoedselVoorraad GetVoorraadById(int id)
        {
            return _context.VoedselVoorraad.FirstOrDefault(v => v.Id == id);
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


        public async Task<ResultDataModel<VoedselVoorraad>> AddVoorraadAsync(VoedselVoorraad voorraad)
        {
            var resultModel = new ResultDataModel<VoedselVoorraad>();
            _context.VoedselVoorraad.Add(voorraad);
            try
            {
                await _context.SaveChangesAsync();
            }
                catch (Exception ex)
            {
                resultModel.Errors.Add($"Er deed zich een onverwachte fout voor {ex.Message}.");
                return resultModel;

            }
            resultModel.Data = voorraad;
            return resultModel;
        }

        public async Task<ResultDataModel<VoedselVoorraad>> UpdateVoorraadAsync(int id, VoedselVoorraad voorraad)
        {
            var resultModel = new ResultDataModel<VoedselVoorraad>();

            var existing = _context.VoedselVoorraad.FirstOrDefault(v => v.Id == id );
            if (!resultModel.Success)
            {
                resultModel.Errors.Add($"We vonden geen item in de voorraad met Id {id}");
                return resultModel;
            }

            existing.Hoeveelheid = voorraad.Hoeveelheid;
            existing.DatumInVoorraad = voorraad.DatumInVoorraad;
            existing.Houdbaarheidsdatum = voorraad.Houdbaarheidsdatum;
            existing.IsVerwijderd = voorraad.IsVerwijderd;
            existing.VoedselItemId = voorraad.VoedselItemId;
            try
            {
               await  _context.SaveChangesAsync();
            }
                catch (Exception ex)
            {
                resultModel.Errors.Add($"Er deed zich een onverwachte fout voor {ex.Message}.");
                return resultModel;

            }           
            resultModel = new ResultDataModel<VoedselVoorraad> { Data = voorraad };
            return resultModel;        }

        public async Task<ResultDataModel<VoedselVoorraad>> DeleteVoorraad(int id)
        {
            var resultModel = new ResultDataModel<VoedselVoorraad>();

            var voorraad = await _context.VoedselVoorraad.FirstOrDefaultAsync(v => v.Id == id);
            if (voorraad == null)
            {
                resultModel.Errors.Add($"De voedselgroep met Id {id} werd niet gevonden.");
                return resultModel;
            }

            _context.VoedselVoorraad.Remove(voorraad);
            try
            {
                await _context.SaveChangesAsync();

            }
            catch (Exception ex)
            {
                resultModel.Errors.Add($"Er deed zich een onverwachte fout voor {ex.Message}.");
                return resultModel;
            }
            resultModel.Data = voorraad;
             return resultModel;
        }


        public async Task<ResultDataModel<IEnumerable<VoedselVoorraadDto>>> GetAllVervallijstAsync()
        {
            var resultModel = new ResultDataModel<IEnumerable<VoedselVoorraadDto>>();
            try{
                var voorraad = await _context.VoedselVoorraad
                    .Include(v => v.VoedselItem)
                    .ThenInclude(i => i.Voedselgroep)
                    .Where(v => v.Houdbaarheidsdatum <= DateTime.Now)
                    .ToListAsync();

            var result = voorraad
                .Select(v => MapToVoedselDto(v))
                .OrderBy(dto => dto.Houdbaarheidsdatum)
                    .ToList()
                    ;

                resultModel.Data = result;

                return resultModel;

            } catch (Exception ex)
            {
                resultModel.Errors.Add($"Er deed zich een onverwachte fout voor {ex.Message}.");
                return null; //resultModel;

            }



        }

        public async Task<decimal> GetVoedselInVoorraadAsync(int voedselItemId)
        {

            var voorraad = await _context.VoedselVoorraad
                .Where(v => v.VoedselItemId == voedselItemId && v.Houdbaarheidsdatum > DateTime.Now)                
                .SumAsync(v => v.Hoeveelheid); 

                return voorraad;
        }
        public async Task<IEnumerable<VoedselVoorraadDto>> GetTop5VoorraadBijnaVervalAsync()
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

    //oorspronkelijk public async Task<IEnumerable<MaakGerechtDto>> GetGerechtenMetTop5VoedselsAsync(IEnumerable<VoedselVoorraadDto> top5Voedsels)
    public async Task<IEnumerable<GerechtDto>> GetGerechtenMetTop5VoedselsAsync(IEnumerable<VoedselVoorraadDto> top5Voedsels)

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


            // oorspronkelijk var result = new List<MaakGerechtDto>();
            var result = new List<GerechtDto>();

        foreach (var gerecht in gerechten)
        {
            int maxAantal = int.MaxValue;

            foreach (var ingredient in gerecht.GerechtIngredienten)
            {
                var voedselVanTop5Voedsels = samengevoegdeVoedsels
                    .FirstOrDefault(v => v.VoedselItemId == ingredient.VoedselItem.Id);

                if (voedselVanTop5Voedsels != null)
                {

                    var mogelijkAantal = (int)(voedselVanTop5Voedsels.Hoeveelheid / ingredient.Hoeveelheid);
                    maxAantal = Math.Min(maxAantal, mogelijkAantal);

                }
                else
                {
                    var voorraad = await GetVoedselInVoorraadAsync(ingredient.VoedselItem.Id);

                    if (voorraad <= 0)
                    {
                        maxAantal = 0;
                        break;
                    }

                    var mogelijkAantal = (int)(voorraad / ingredient.Hoeveelheid);
                    maxAantal = Math.Min(maxAantal, mogelijkAantal);

                }
            }

            /* Oorspronkelijk           result.Add(new MaakGerechtDto
            result.Add(new GerechtDto
            {
                Id = gerecht.Id,
                GerechtNaam = gerecht.GerechtNaam,
                MaxAantalTeMaken = maxAantal,
                GerechtPath = gerecht.GerechtPath,
            });
            */
            result.Add(gerecht);
            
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
                    GerechtPath = gerecht.GerechtPath,
                    FotoBestandsnaam = gerecht.FotoBestandsnaam
                });
            }


            return result.OrderByDescending(g => g.MaxAantalTeMaken).ToList();
        }


}
