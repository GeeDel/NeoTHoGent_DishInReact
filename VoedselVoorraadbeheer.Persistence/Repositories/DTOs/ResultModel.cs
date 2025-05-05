using System;

namespace VoedselVoorraadbeheer.Persistence.Repositories.DTOs;

public abstract class ResultModel
{
        public bool Success => !Errors.Any();
        public List<string> Errors { get; set; } = new List<string>();
}
