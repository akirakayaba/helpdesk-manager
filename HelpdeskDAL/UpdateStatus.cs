using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpdeskDAL
{
    // Enumeration representing possible outcomes of update operations
    public enum UpdateStatus
    {
        // Update completed successfully
        Ok = 1,

        // Update failed due to error
        Failed = -1,

        // Update failed due to stale data (concurrency conflict)
        Stale = -2
    }
}