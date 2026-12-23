using System;
using System.Collections.Generic;
using System.Text;
using chd.Api.Base.Contracts.Interfaces;

namespace chdScoring.CLI
{
    public class TokenProvider : ITokenProvider
    {
        public string Token { get; }
    }
}
