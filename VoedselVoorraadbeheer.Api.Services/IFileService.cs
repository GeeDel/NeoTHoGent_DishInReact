using System;
using Microsoft.AspNetCore.Http;
using VoedselVoorraadbeheer.Persistence.Repositories.DTOs;


namespace VoedselVoorraadbeheer.Api.Services;

public interface IFileService
{
    Task<ResultDataModel<string>> AddOrUpdateImageAsync
           (IFormFile image, string filename);
    public bool Delete(string fileName);
}
