using Microsoft.Extensions.Logging;
using RayAuditLog.Core.Models;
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

			// Structured logging: each property becomes a field in the log entry
			_logger.LogInformation(
					AuditEventId,
					"Audit {@AuditEvent} {@Changes}",
					auditEvent,
					auditEvent.Changes);
		}
	}
}
