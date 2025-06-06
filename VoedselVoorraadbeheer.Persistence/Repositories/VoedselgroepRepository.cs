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

    public async Task<ResultDataModel<IEnumerable<Voedselgroep>>> GetAllVoedselgroepen()
    {
        ResultDataModel<IEnumerable<Voedselgroep>> resultModel = new ResultDataModel<IEnumerable<Voedselgroep>>();
        try
        {

        
        resultModel.Data =  await  _context.Voedselgroepen
                 .Select(vg => new Voedselgroep{
                    Id = vg.Id,
                    VoedselgroepNaam = vg.VoedselgroepNaam,
                    IsVerwijderd = vg.IsVerwijderd
                 })
                 .ToListAsync();
        }
        catch (Exception ex)
        {
                resultModel.Errors.Add($"Er deed zich een onverwachte fout voor {ex.Message}.");
                return resultModel;
        }
        if (resultModel.Data == null){
                resultModel.Errors.Add($"Geen enkele voedselgroep gevonden.");
                return resultModel;
        }
        return resultModel;
    }


    public async Task<ResultDataModel<Voedselgroep>> GetVoedselgroepById(int id)
    {
        ResultDataModel<Voedselgroep> resultModel = new ResultDataModel<Voedselgroep>();
        try{
        resultModel.Data = await  _context.Voedselgroepen
                 .Select(vg => new Voedselgroep{
                    Id = vg.Id,
                    VoedselgroepNaam = vg.VoedselgroepNaam,
                    IsVerwijderd = vg.IsVerwijderd
                 })
                .FirstOrDefaultAsync(vg => vg.Id == id);
        }
        catch (Exception ex)
        {
                resultModel.Errors.Add($"Er deed zich een onverwachte fout voor {ex.Message}.");
                return resultModel;
        }
        if (resultModel.Data == null){
                resultModel.Errors.Add($"Voedselgroep met Id {id} is niet gevonden.");
                return resultModel;
        }
        return resultModel;
    }

    public async Task<ResultDataModel<Voedselgroep>> AddVoedselgroepAsync(VoedselgroepDto voedselgroep)
    {
        var resultModel = new ResultDataModel<Voedselgroep>();
        if (_context.Voedselgroepen.Any(vg => vg.VoedselgroepNaam == voedselgroep.VoedselgroepNaam)){
            resultModel.Errors.Add($"We vondel al een voedselgroep met naam  {voedselgroep.VoedselgroepNaam}");
            return resultModel;
        }
        var nieuweGroep = new Voedselgroep{
            VoedselgroepNaam = voedselgroep.VoedselgroepNaam,
            IsVerwijderd = voedselgroep.IsVerwijderd
        };   


        _context.Voedselgroepen.Add(nieuweGroep);
        try{
           await _context.SaveChangesAsync();
        }
            catch (Exception ex)
        {
            resultModel.Errors.Add($"Er deed zich een onverwachte fout voor {ex.Message}.");
            return resultModel;

        }
        resultModel = new ResultDataModel<Voedselgroep> { Data = nieuweGroep };
        return resultModel;

    }

    public async Task<ResultDataModel<Voedselgroep>> UpdateVoedselgroepAsync (int id, VoedselgroepDto voedselgroep)
    {
        var resultModel = new ResultDataModel<Voedselgroep>();

        Voedselgroep existing = await _context.Voedselgroepen.FirstOrDefaultAsync(vg => vg.Id == id);
        if (existing == null)
        {
            resultModel.Errors.Add($"We vonden geen voedselgroep met naam  {voedselgroep.Id}");
            return resultModel;
        }

        existing.VoedselgroepNaam = voedselgroep.VoedselgroepNaam; 
        existing.IsVerwijderd = voedselgroep.IsVerwijderd;
        try{
            await _context.SaveChangesAsync();
        }
            catch (Exception ex)
        {
            resultModel.Errors.Add($"Er deed zich een onverwachte fout voor {ex.Message}.");
            return resultModel;

        }
        resultModel = new ResultDataModel<Voedselgroep> { Data = existing };
        return resultModel;
    }

    public async Task<ResultDataModel<Voedselgroep>>  DeleteVoedselgroep(int id)
    {
        var resultModel = new ResultDataModel<Voedselgroep>();
        var voedselgroep = await _context.Voedselgroepen.FirstOrDefaultAsync(vg => vg.Id == id);
        if (voedselgroep == null)
        {
            resultModel.Errors.Add($"De voedselgroep met Id {id} werd niet gevonden.");
            return resultModel;
        }

        var gekoppeldeItems = await _context.VoedselItems.AnyAsync(vi => vi.VoedselgroepId == id);
        if (gekoppeldeItems)
        {
            resultModel.Errors.Add($"Kan {voedselgroep.VoedselgroepNaam} niet verwijderen: er is minstens één gekoppelde productbeschrijving in VoedselItems.");
            return resultModel;
        }

         _context.Voedselgroepen.Remove(voedselgroep);

        try
        {
            await _context.SaveChangesAsync();

        }
        catch (Exception ex)
        {
            resultModel.Errors.Add($"Er deed zich een onverwachte fout voor {ex.Message}.");
            return resultModel;

        }
    resultModel.Data = voedselgroep;
    return resultModel;
    }
}