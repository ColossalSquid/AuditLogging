using System;
using System.Collections.Generic;
using System.Text;

namespace RayAuditLog.Core.Models
{
    public sealed class AuditPropertyChange
    {
        public string PropertyName { get; set; } 
        public object OldValue { get; set; }
        public object NewValue { get; set; }
    }
}
