using System;
using System.Collections.Generic;
using System.Text;

namespace chdScoring.Contracts.Dtos
{
    public class FcJobDto
    {
        public string Id { get; set; }
        public string Phase { get; set; }
        public string? Error { get; set; }
    }
}
