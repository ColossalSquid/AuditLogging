using RayAuditLog.Core.Models;
using RayAuditLog.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.Entity;
using System.Data.Entity.Infrastructure.Interception;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;

namespace RayAuditLog.EF.Data
{
    public class AuditInterceptor : IDbTransactionInterceptor
    {
        private readonly IRayAuditLog _logger;
        private readonly List<AuditPropertyChange> changes;
        public AuditInterceptor(IRayAuditLog logger)
        {
            _logger = logger;
            changes = new List<AuditPropertyChange>();
        }

        public void Committed(DbTransaction transaction, DbTransactionInterceptionContext interceptionContext)
        {
            foreach (var context in interceptionContext.DbContexts)
            {
                foreach (var entry in context.ChangeTracker.Entries())
                {
                    var state = entry.State;

                    if (entry.State == EntityState.Modified)
                    {
                        var originalValues = entry.OriginalValues;
                        var currentValues = entry.CurrentValues;

                        foreach (var propertyName in originalValues.PropertyNames)
                        {
                            if (!entry.Property(propertyName).IsModified)
                                continue;

                            var oldValue = originalValues[propertyName];
                            var newValue = currentValues[propertyName];

                            if (!Equals(oldValue, newValue))
                            {
                                changes.Add(new AuditPropertyChange
                                {
                                    PropertyName = propertyName,
                                    OldValue = oldValue,
                                    NewValue = newValue
                                });
                            }
                        }
                    }
                    _logger.Log(new AuditEvent
                    {
                        Action = FromEntityState(entry.State),
                        Changes = changes,
                        EntityType = entry.Entity.ToString(),
                        Succeeded = true
                    });
                }
            }
        }

        public void Committing(DbTransaction transaction, DbTransactionInterceptionContext interceptionContext)
        {

        }

        public void ConnectionGetting(DbTransaction transaction, DbTransactionInterceptionContext<DbConnection> interceptionContext)
        {

        }

        public void ConnectionGot(DbTransaction transaction, DbTransactionInterceptionContext<DbConnection> interceptionContext)
        {

        }

        public void Disposed(DbTransaction transaction, DbTransactionInterceptionContext interceptionContext)
        {

        }

        public void Disposing(DbTransaction transaction, DbTransactionInterceptionContext interceptionContext)
        {

        }

        public void IsolationLevelGetting(DbTransaction transaction, DbTransactionInterceptionContext<IsolationLevel> interceptionContext)
        {

        }

        public void IsolationLevelGot(DbTransaction transaction, DbTransactionInterceptionContext<IsolationLevel> interceptionContext)
        {

        }

        public void RolledBack(DbTransaction transaction, DbTransactionInterceptionContext interceptionContext)
        {

        }

        public void RollingBack(DbTransaction transaction, DbTransactionInterceptionContext interceptionContext)
        {

        }

        private static AuditAction FromEntityState(EntityState state)
        {
            switch (state)
            {
                case EntityState.Added:
                    return AuditAction.Create;

                case EntityState.Modified:
                    return AuditAction.Update;

                case EntityState.Deleted:
                    return AuditAction.Delete;

                default:
                    return AuditAction.Custom; // or throw if you want strictness
            }

        }
    }
}
