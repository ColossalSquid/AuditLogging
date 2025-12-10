using System;
using System.Collections.Generic;
using System.Text;

namespace RayAuditLog.Models
{
    public enum AuditAction
    {
        Create,
        Update,
        Delete,
        Read,
        Login,
        Logout,
        Custom
    }
}
