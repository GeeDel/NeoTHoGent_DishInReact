using System;
using Microsoft.EntityFrameworkCore;
using VoedselVoorraadbeheer.Persistence.Data;
using VoedselVoorraadbeheer.Persistence.Entities;
using VoedselVoorraadbeheer.Persistence.Repositories.Interfaces;

namespace VoedselVoorraadbeheer.Persistence.Repositories;

public class VoedselgroepRepository :IVoedselgroepRepository
{
private readonly VoedselVoorraadbeheerContext _context;

    public VoedselgroepRepository(VoedselVoorraadbeheerContext context)
    {
        _context = context;
    }

    public IEnumerable<Voedselgroep> GetAllVoedselgroepen()
    {
        return _context.Voedselgroepen
                 .Include(vg => vg.VoedselItems)
                 .ToList();
    }

    public Voedselgroep GetVoedselgroepById(int id)
    {
        return _context.Voedselgroepen
                 .Include(vg => vg.VoedselItems)
                 .FirstOrDefault(vg => vg.Id == id);
    }

    public bool AddVoedselgroep(Voedselgroep voedselgroep)
    {
        if (_context.Voedselgroepen.Any(vg => vg.VoedselgroepNaam == voedselgroep.VoedselgroepNaam))
            return false;

        _context.Voedselgroepen.Add(voedselgroep);
        _context.SaveChanges();
        return true;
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
