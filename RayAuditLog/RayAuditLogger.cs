using Microsoft.Extensions.Logging;
using RayAuditLog.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace RayAuditLog.Core
{
    public sealed class RayAuditLogger : IRayAuditLog
    {
        private static readonly EventId AuditEventId = new EventId(1000, "Audit");
        private readonly ILogger<RayAuditLogger> _logger;

        public RayAuditLogger(ILogger<RayAuditLogger> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public void Log(AuditEvent auditEvent)
        {
            if (auditEvent == null) throw new ArgumentNullException(nameof(auditEvent));

            // Structured logging: each property becomes a field in the log entry
            _logger.LogInformation(
                AuditEventId,
                "Audit {@AuditEvent}",
                auditEvent);
        }

        public void LogEntityChange(
            AuditAction action,
            string entityType,
            string entityId,
            string userId,
            string userName,
            bool succeeded,
            string correlationId = null,
            string operationName = null,
            string errorMessage = null,
            IDictionary<string, object> metadata = null)
        {
            var evt = new AuditEvent
            {
                Action = action,
                EntityType = entityType,
                EntityId = entityId,
                UserId = userId,
                UserName = userName,
                Succeeded = succeeded,
                CorrelationId = correlationId,
                OperationName = operationName,
                ErrorMessage = errorMessage,
                Metadata = metadata ?? new Dictionary<string, object>()
            };

            Log(evt);
        }
    }
}
