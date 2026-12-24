using System;
using System.Collections.Generic;
using System.Text;
using chdScoring.FlightCoach.Client.Interfaces;
using chdScoring.FlightCoach.Client.Services;
using chd.Api.Base.Client.Extensions;
using chd.Api.Base.Contracts.Interfaces;
using chdScoring.FlightCoach.Client.Constants;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace chdScoring.FlightCoach.Client.Extensions
{
    public static class DIExtensions
    {
        public static IServiceCollection AddFlightCoachClient<TTokenProvider>(this IServiceCollection services,
            Func<IServiceProvider, Uri> uriFunc)
            where TTokenProvider : class, IFlightCoachTokenProvider
        {
            //services.AddKeyedTransient<ITokenProvider, TTokenProvider>(FlightCoachConstants.FCApiKeyHeaderName);
            services.AddKeyedTransient<IFlightCoachTokenProvider, TTokenProvider>(FlightCoachConstants.FCApiKeyHeaderName);
            services.AddSingleton<IFlightCoachClient, FlightCoachClient>();
            services.AddHttpClient<FlightCoachClient>(uriFunc);

            return services;
        }
    }
}
