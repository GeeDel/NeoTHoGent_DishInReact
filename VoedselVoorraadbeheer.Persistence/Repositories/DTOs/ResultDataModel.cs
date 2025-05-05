using System;

namespace VoedselVoorraadbeheer.Persistence.Repositories.DTOs;

public class ResultDataModel<T> : ResultModel
{
        public T Data { get; set; }
}
