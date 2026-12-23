using System;
using System.Collections.Generic;
using System.Text;

namespace chdScoring.DataAccess.Contracts.Domain
{
    public class Job
    {
        public string JobId { get; set; }
        public string Version { get; set; }
        public DateTime Created { get; set; }
        public DateTime? Finished { get; set; }
        public DateTime? Cancelled { get; set; }
        public string Data { get; set; }
    }
}
