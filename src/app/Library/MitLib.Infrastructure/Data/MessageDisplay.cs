// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MessageDisplay.cs" company="MIT">
//
// </copyright>
// <summary>
//   Thedisplay message class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Data
{
    /// <summary>
    /// Display message classs
    /// </summary>
    public class MessageDisplay
    {
        public MessageDisplay()
        {
            ModuleName = "";
            MessageText = "";
            Reply = 0;
        }

        public string ModuleName;
        public string MessageText;
        public int Reply;// 1 for reply, 0 for no reply
    }

    public class PostMessageDisplay
    {
        public PostMessageDisplay()
        {
            MsgNo = 0;
            wp = 0;
            lp = 0;
        }

        public int MsgNo;
        public int wp;
        public int lp;
    }
}