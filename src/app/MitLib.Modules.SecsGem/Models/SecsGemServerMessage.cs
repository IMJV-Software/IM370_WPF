// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SecsGemServerMessage.cs" company="">
//
// </copyright>
// <summary>
//   The secs gem server message.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Modules.SecsGem.Models
{
    using System;

    /// <summary>
    ///     The secs gem server message.
    /// </summary>
    public class SecsGemServerMessage
    {
        #region Fields

        /// <summary>
        ///     The split message.
        /// </summary>
        private readonly string[] splitMessage;

        /// <summary>
        ///     The message.
        /// </summary>
        private string message;

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="SecsGemServerMessage"/> class.
        /// </summary>
        /// <param name="message">
        /// The message.
        /// </param>
        public SecsGemServerMessage(string message)
        {
            if (message == null)
            {
                throw new ArgumentNullException("message");
            }
            this.message = message;
            this.splitMessage = message.Split(',');
            this.Command = this.splitMessage[0];
            this.ArgCount = this.splitMessage.Length - 1;
        }

        #endregion Constructors and Destructors

        #region Public Properties

        /// <summary>
        ///     Gets or sets the arg count.
        /// </summary>
        public int ArgCount { get; set; }

        /// <summary>
        ///     Gets or sets the command.
        /// </summary>
        public string Command { get; set; }

        #endregion Public Properties

        #region Public Methods and Operators

        /// <summary>
        /// The get arg.
        /// </summary>
        /// <param name="p">
        /// The p.
        /// </param>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        public string GetArg(int p)
        {
            if (p >= 0 && this.splitMessage.Length > (p + 1))
            {
                return this.splitMessage[p + 1];
            }

            return null;
        }

        /// <summary>
        ///     The get arg list.
        /// </summary>
        /// <returns>
        ///     The <see cref="string[]" />.
        /// </returns>
        public string[] GetArgList()
        {
            if ((this.splitMessage.Length - 1) <= 0)
            {
                return null;
            }

            var arglist = new string[this.splitMessage.Length - 1];
            for (int i = 1; i < this.splitMessage.Length; i++)
            {
                arglist[i - 1] = this.splitMessage[i];
            }

            return arglist;
        }

        #endregion Public Methods and Operators
    }
}