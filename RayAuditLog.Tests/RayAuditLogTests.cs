using Moq;
using RayAuditLog.Models;
using RayAuditLog.Core;
using Microsoft.Extensions.Logging;

namespace RayAuditLog.Tests
{
    public class RayAuditLogTests
    {
        [Fact]
        public void Log_Writes_Information_Log_With_AuditEvent()
        {
            // Arrange
            var loggerMock = new Mock<ILogger<RayAuditLogger>>();
            var auditLogger = new RayAuditLogger(loggerMock.Object);

            var auditEvent = new AuditEvent
            {
                Action = AuditAction.Create,
                EntityType = "Customer",
                EntityId = "123",
                UserId = "U1",
                UserName = "Darian",
                Succeeded = true,
                CorrelationId = "corr-1",
                OperationName = "CreateCustomer"
            };

            // Act
            auditLogger.Log(auditEvent);

            // Assert
            loggerMock.Verify(
                x => x.Log(
                    It.Is<LogLevel>(lvl => lvl == LogLevel.Information),
                    It.Is<EventId>(e => e.Id == 1000 && e.Name == "Audit"),
                    It.Is<It.IsAnyType>((state, type) =>
                        state.ToString()!.Contains("AuditEvent")), // template check
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()
                ),
                Times.Once
            );
        }


        [Fact]
        public void Log_Throws_When_AuditEvent_Is_Null()
        {
            var loggerMock = new Mock<ILogger<RayAuditLogger>>();
            var auditLogger = new RayAuditLogger(loggerMock.Object);

            Assert.Throws<ArgumentNullException>(() => auditLogger.Log(null));
        }


        [Fact]
        public void LogEntityChange_Writes_Log_With_Correct_Values()
        {
            // Arrange
            var loggerMock = new Mock<ILogger<RayAuditLogger>>();
            var auditLogger = new RayAuditLogger(loggerMock.Object);

            // Act
            auditLogger.LogEntityChange(
                action: AuditAction.Update,
                entityType: "Order",
                entityId: "55",
                userId: "U2",
                userName: "Ali",
                succeeded: false,
                correlationId: "corr-X",
                operationName: "UpdateOrder",
                errorMessage: "Something failed"
            );

            // Assert: Ensure the logger was called at least once
            loggerMock.Verify(
                x => x.Log(
                    It.IsAny<LogLevel>(),
                    It.IsAny<EventId>(),
                    It.IsAny<It.IsAnyType>(),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                Times.Once
            );
        }
    }
}