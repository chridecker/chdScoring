using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using chdScoring.FlightCoach.Client.Dtos;

namespace chdScoring.FlightCoach.Client.Constants
{
    public class FlightSiteConstants
    {
        public static readonly FlightSiteDto Fuegen = new(47.359442m, 11.857548m, 530.8m, -105.34797037998165m);
        public static readonly FlightSiteDto Brixen = new(46.757364m, 11.648856m, 530.8m, -54.80729102893313m);
    }
}
