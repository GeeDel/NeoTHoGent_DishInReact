using System;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using VoedselVoorraadbeheer.Persistence.Repositories.DTOs;

namespace VoedselVoorraadbeheer.Api.Services;

public class FileService : IFileService
{
      private readonly IHostEnvironment _hostEnvironment;

        public FileService(IHostEnvironment hostEnvironment)
        {
            _hostEnvironment = hostEnvironment;
        }

        public async Task<ResultDataModel<string>> AddOrUpdateImageAsync
           (IFormFile image, string filename)
        {
            if (String.IsNullOrEmpty(filename))
            {
                filename = $"{Guid.NewGuid()}_{Path.GetExtension(image.FileName)}";
            }

            var pathOnDisk = Path.Combine(_hostEnvironment.ContentRootPath, "wwwroot",
                      "Afbeeldingen");

            if (!Directory.Exists(pathOnDisk))
            {
                Directory.CreateDirectory(pathOnDisk);
            }
            string serverFilename = $"{Guid.NewGuid}_{filename}";
            var completePathWithFilename = Path.Combine(pathOnDisk, serverFilename);


            using (FileStream fileStream = new(completePathWithFilename, FileMode.Create))
            {
                try
                {
                    await image.CopyToAsync(fileStream);
                    return new ResultDataModel<string>
                    {
                        Data = serverFilename,
                    };
                }
                catch (FileNotFoundException exception)
                {
                    return new ResultDataModel<string>
                    {
                        Errors = new List<string> { exception.Message }
                    };
                }
            }
        }

        public ResultDataModel<bool> Delete(string fileName)
        {
            ResultDataModel<bool> resultDelete = new();
            string pathToImage = Path.Combine(_hostEnvironment.ContentRootPath, "wwwroot",
                      "Afbeeldingen", fileName);
            try
            {
                System.IO.File.Delete(pathToImage);
            }
            catch (FileNotFoundException fileNotFoundException)
            {
                Console.WriteLine(fileNotFoundException.Message);
                resultDelete.Errors.Add($"{fileName} niet gevonden: kan niet verwijderen");
                return resultDelete;
            }
            resultDelete.Data = true;
            return resultDelete;
        }
}
