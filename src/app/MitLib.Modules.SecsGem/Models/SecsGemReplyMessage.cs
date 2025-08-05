// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SecsGemReplyMessage.cs" company="">
//
// </copyright>
// <summary>
//   The secs gem reply message.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Modules.SecsGem.Models
{
    /// <summary>
    ///     The secs gem reply message.
    /// </summary>
    public class SecsGemReplyMessage
    {
        #region Constants

        /// <summary>
        ///     The failed.
        /// </summary>
        public const string FAILED = "FAILED";

        /// <summary>
        ///     The Time out.
        /// </summary>
        public const string TIMEOUT = "TIMEOUT";

        #endregion Constants

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="SecsGemReplyMessage"/> class.
        /// </summary>
        /// <param name="x">
        /// The x.
        /// </param>
        public SecsGemReplyMessage(SecsGemServerMessage x)
        {
            this.message = x.GetArg(0);
        }

        #endregion Constructors and Destructors

        #region Public Properties

        /// <summary>
        ///     Gets or sets the message.
        /// </summary>
        public string message { get; set; }

        #endregion Public Properties
    }
}