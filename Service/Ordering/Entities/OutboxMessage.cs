using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ordering.Entities
{
    public class OutboxMessage: EntityBase
    {
        public string Type { get; set; }
        public string Content { get; set; } 
        public string CorrelationId { get; set; }   
        public DateTime OccuredOn { get; set; } 
        public DateTime? ProcessedOn { get; set; }  
        public bool IsProcessed => ProcessedOn.HasValue;
        public string? Error { get; set; }
    }
}