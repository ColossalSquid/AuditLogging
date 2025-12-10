using RayAuditLog.Models;
using System;
using System.Collections.Generic;

namespace RayAuditLog
{
    public interface IRayAuditLog
    {
        void Log(AuditEvent auditEvent);

        // Convenience overload(s)
        void LogEntityChange(
            AuditAction action,
            string entityType,
            string entityId,
            string userId,
            string userName,
            bool succeeded,
            string correlationId = null,
            string operationName = null,
            string errorMessage = null,
            IDictionary<string, object> metadata = null);
    }
}

