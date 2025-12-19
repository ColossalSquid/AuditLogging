using RayAuditLog.Core.Models;
using RayAuditLog.Models;
using System;
using System.Collections.Generic;

namespace RayAuditLog
{
    public interface IRayAuditLog
    {
        void Log(AuditEvent auditEvent);

        // Convenience overload(s)
       
            
    }
}

