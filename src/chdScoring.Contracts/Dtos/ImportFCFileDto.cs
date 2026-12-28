using System;
using System.Collections.Generic;
using System.Text;

namespace chdScoring.Contracts.Dtos
{
    public class ImportFCFileDto
    {
        public int PilotId { get; set; }
        public int RoundId { get; set; }
        public string Organisation { get; set; }
        public string Rules { get; set; }
        public string Schedule { get; set; }
    }
}
