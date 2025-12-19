using RayAuditLog.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace RayAuditLog.Models
{
    public sealed class AuditEvent
    {
        public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;

        public IReadOnlyList<AuditPropertyChange> Changes { get; set; }
        = Array.Empty<AuditPropertyChange>();

        // Who
        public string UserId { get; set; }
        public string UserName { get; set; }

        // What
        public string EntityType { get; set; }   // e.g. "Customer"
        public string EntityId { get; set; }     // e.g. "123"

        // Operation
        public AuditAction Action { get; set; }
        public string OperationName { get; set; } // e.g. "CreateCustomer"

        // Result
        public bool Succeeded { get; set; }
        public string ErrorMessage { get; set; }

        // Extra context
        public string CorrelationId { get; set; }
        public string SourceSystem { get; set; } // e.g. "Orders.API"
        public IDictionary<string, object> Metadata { get; set; }
            = new Dictionary<string, object>(); 

    }
}
