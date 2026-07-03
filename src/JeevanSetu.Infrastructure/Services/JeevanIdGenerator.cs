using System;
using JeevanSetu.Application.Common;

namespace JeevanSetu.Infrastructure.Services
{
    public sealed class JeevanIdGenerator : IJeevanIdGenerator
    {
        public string Generate()
        {
            return $"JEVN-{Guid.NewGuid():N}";
        }
    }
}
