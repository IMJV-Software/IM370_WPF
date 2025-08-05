using Microsoft.Practices.Prism.Events;

namespace MitLib.Modules.UserAccount.Events
{
    public class UserAccountLoginEvent : CompositePresentationEvent<string>
    {
    }

    public class UserAccountAutoLogoutEvent : CompositePresentationEvent<string>
    {
    }
}