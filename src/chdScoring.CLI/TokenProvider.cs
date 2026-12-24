using chd.Api.Base.Contracts.Interfaces;
using chdScoring.FlightCoach.Client.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace chdScoring.CLI
{
    public class TokenProvider : IFlightCoachTokenProvider
    {
        public string Token { get; }

        public string UserToken => "fcs_W2CGWbFlVoouwZwzSsQpR4C6NFh1buBTdp4n9VmI8CQ";

        public string UserSessionToken { get; private set; }

        public void SetUserSessionToken(string token)
        {
           UserSessionToken = token;
        }
    }
}
