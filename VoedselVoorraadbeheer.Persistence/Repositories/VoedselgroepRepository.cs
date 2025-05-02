using System;
using Microsoft.EntityFrameworkCore;
using VoedselVoorraadbeheer.Persistence.Data;
using VoedselVoorraadbeheer.Persistence.Entities;
using VoedselVoorraadbeheer.Persistence.Repositories.DTOs;
using VoedselVoorraadbeheer.Persistence.Repositories.Interfaces;

namespace VoedselVoorraadbeheer.Persistence.Repositories;

public class VoedselgroepRepository :IVoedselgroepRepository
{
private readonly VoedselVoorraadbeheerContext _context;

    public VoedselgroepRepository(VoedselVoorraadbeheerContext context)
    {
        _context = context;
    }

    public IEnumerable<VoedselgroepDto> GetAllVoedselgroepen()
    {
        return _context.Voedselgroepen
                 .Include(vg => vg.VoedselItems)
                 .Select(vg => new VoedselgroepDto{
                    VoedselgroepId = vg.Id,
                    VoedselgroepNaam = vg.VoedselgroepNaam,
                    IsVerwijderd = vg.IsVerwijderd
                 })
                 .ToList();
    }

    public VoedselgroepDto GetVoedselgroepById(int id)
    {
        return _context.Voedselgroepen
                 .Include(vg => vg.VoedselItems)
                                  .Select(vg => new VoedselgroepDto{
                    VoedselgroepId = vg.Id,
                    VoedselgroepNaam = vg.VoedselgroepNaam,
                    IsVerwijderd = vg.IsVerwijderd
                 })
                 .FirstOrDefault(vg => vg.VoedselgroepId == id);
    }

    public ResultDataModel<Voedselgroep> AddVoedselgroep(Voedselgroep voedselgroep)
    {
        var resultModel = new ResultDataModel<Voedselgroep>();
        if (_context.Voedselgroepen.Any(vg => vg.VoedselgroepNaam == voedselgroep.VoedselgroepNaam)){
            resultModel.Errors.Add($"We vondel al een voedselgroep met naam  {voedselgroep.VoedselgroepNaam}");
            return resultModel;
        }
            


        _context.Voedselgroepen.Add(voedselgroep);
        try{
        _context.SaveChanges();
        }
            catch (Exception ex)
        {
            resultModel.Errors.Add($"Er deed zich een onverwachte fout voor {ex.Message}.");
            return resultModel;

        }
        resultModel = new ResultDataModel<Voedselgroep> { Data = voedselgroep };
        return resultModel;

    }

    public bool UpdateVoedselgroep(int id, Voedselgroep voedselgroep)
    {
        var existing = _context.Voedselgroepen.FirstOrDefault(vg => vg.Id == id);
        if (existing == null)
            return false;

        existing.VoedselgroepNaam = voedselgroep.VoedselgroepNaam; 
        _context.SaveChanges();
        return true;
    }

    public bool DeleteVoedselgroep(int id, out string errorMessage)
    {
        errorMessage = string.Empty;

        var voedselgroep = _context.Voedselgroepen.FirstOrDefault(vg => vg.Id == id);
        if (voedselgroep == null)
        {
            errorMessage = "De voedselgroep is niet gevonden.";
            return false;
        }

        var gekoppeldeItems = _context.VoedselItems.Any(vi => vi.VoedselgroepId == id);
        if (gekoppeldeItems)
        {
            errorMessage = "De voedselgroep kan niet worden verwijderd omdat er gekoppelde voedselitems bestaan.";
            return false;
        }

        _context.Voedselgroepen.Remove(voedselgroep);
        _context.SaveChanges();

        return true;
    }
}
