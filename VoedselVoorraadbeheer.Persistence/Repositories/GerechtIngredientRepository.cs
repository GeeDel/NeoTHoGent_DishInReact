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
        public IEnumerable<IngredientDto> GetAllIngrediënten()
        {

            var ingredienten = _context.GerechtIngredienten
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
                            VoedselgroepId = gi.VoedselItem.Voedselgroep.Id,
                            VoedselgroepNaam = gi.VoedselItem.Voedselgroep.VoedselgroepNaam,
                            IsVerwijderd = gi.VoedselItem.Voedselgroep.IsVerwijderd      
                        },
                        GerechtIngrediënten = gi.VoedselItem.GerechtIngredienten.Select(vi => new VoedselItemIngredientDto{
                            Id  = vi.Id,
                            Hoeveelheid = vi.Hoeveelheid,
                            Eenheid = vi.Eenheid,
                            IsVerwijderd = vi.IsVerwijderd,
                        }).ToList(),
                        VoedselVoorraad = gi.VoedselItem.VoedselVoorraad.Select( vv => new VoedselVoorraadDto
                        {
                            VoedselId = vv.Id,
                            DatumInVoorraad = vv.DatumInVoorraad,
                            Houdbaarheidsdatum = vv.Houdbaarheidsdatum,
                            Hoeveelheid = vv.Hoeveelheid,
                            isVerwijderd = vv.IsVerwijderd
                        }).ToList()
                    }
                })
                .ToList();

                return ingredienten;
        }

        public IngredientDto? GetIngrediëntById(int id)
        {
            return _context.GerechtIngredienten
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
                            VoedselgroepId = gi.VoedselItem.Voedselgroep.Id,
                            VoedselgroepNaam = gi.VoedselItem.Voedselgroep.VoedselgroepNaam,
                            IsVerwijderd = gi.VoedselItem.Voedselgroep.IsVerwijderd      
                        },
                        GerechtIngrediënten = gi.VoedselItem.GerechtIngredienten.Select(vi => new VoedselItemIngredientDto{
                            Id  = vi.Id,
                            Hoeveelheid = vi.Hoeveelheid,
                            Eenheid = vi.Eenheid,
                            IsVerwijderd = vi.IsVerwijderd,
                        }).ToList(),
                        VoedselVoorraad = gi.VoedselItem.VoedselVoorraad.Select( vv => new VoedselVoorraadDto
                        {
                            VoedselId = vv.Id,
                            DatumInVoorraad = vv.DatumInVoorraad,
                            Houdbaarheidsdatum = vv.Houdbaarheidsdatum,
                            Hoeveelheid = vv.Hoeveelheid,
                            isVerwijderd = vv.IsVerwijderd
                        }).ToList()
                    }
                })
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
