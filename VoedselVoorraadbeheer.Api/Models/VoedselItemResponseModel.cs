using System;

namespace VoedselVoorraadbeheer.Api.Models;

public class VoedselItemResponseModel : VoedselItemMultipartRequestModel
{
    public int Id { get; set; }
}
