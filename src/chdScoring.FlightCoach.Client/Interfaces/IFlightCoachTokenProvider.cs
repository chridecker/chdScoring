using chd.Api.Base.Contracts.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace chdScoring.FlightCoach.Client.Interfaces
{
    public interface IFlightCoachTokenProvider : ITokenProvider
    {
        string UserToken { get; }
        string UserSessionToken { get; }
        void SetUserSessionToken(string token); 
    }
}
