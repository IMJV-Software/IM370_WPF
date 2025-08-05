using MITUserAccounts;
using System;
using System.Collections.Generic;

namespace MitLib.Infrastructure.Events
{
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;

    public class UserAccountUserChangedEvent : CompositePresentationEvent<Tuple<User, List<SubSecurityLevelDto>, List<SecurityLevelDto>>>
    {
    }
}