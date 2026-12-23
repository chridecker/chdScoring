using System;
using System.Collections.Generic;
using System.Text;

namespace chdScoring.Contracts.Dtos
{
    public class ImportBinFileDto
    {
        public string FileName { get; set; }
        public string Program { get; set; }
        public int PilotId { get; set; }
        public int RoundId { get; set; }
        public byte[] Data { get; set; }
    }
}
