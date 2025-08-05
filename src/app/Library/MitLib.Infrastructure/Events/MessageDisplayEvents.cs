using Microsoft.Practices.Prism.Events;
using MitLib.Infrastructure.Data;
using System.Collections.Generic;

namespace MitLib.Infrastructure.Events
{
    public class MessageProcessEvent : CompositePresentationEvent<Queue<PostMessageDisplay>> { }

    public class ConfirmMessageDisplayEvent : CompositePresentationEvent<string> { }

    public class DataLogDisplayWaferMapPromptEvent : CompositePresentationEvent<bool>
    {
    }
}