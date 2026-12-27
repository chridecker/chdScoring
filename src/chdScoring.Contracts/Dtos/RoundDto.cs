using System;

namespace chdScoring.Contracts.Dtos
{
    public class RoundDto
    {
        public int Id { get; set; }
        public string Program { get; set; }
        public string Program_Name{ get; set; }
        public string Program_Organisation{ get; set; }
        public string Program_Rules{ get; set; }
        public TimeSpan Time { get; set; }
    }
}
