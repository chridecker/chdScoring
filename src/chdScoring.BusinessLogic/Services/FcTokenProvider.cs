using System;
using System.Collections.Generic;
using System.Text;
using chd.Api.Base.Contracts.Interfaces;
using chdScoring.FlightCoach.Client.Interfaces;

namespace chdScoring.BusinessLogic.Services
{
    public class FcTokenProvider : IFlightCoachTokenProvider
    {
        public string Token { get; }
        public string UserToken { get; }
        public string UserSessionToken { get; private set; }

        public void SetUserSessionToken(string token)
        {
            UserSessionToken = token;
        }
    }
}
