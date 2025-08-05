// --------------------------------------------------------------------------------------------------------------------
// <copyright file="OutputStatus.cs" company="MIT">
//
// </copyright>
// <summary>

// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Data
{
    /// <summary>
    ///     OutputStatus is read from Share momery file.
    /// </summary>
    public class OutputStatus
    {
        #region Public Properties

        /// <summary>
        ///    Gets and Sets The output name
        /// </summary>
        public byte[] OutputName = new byte[100];

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        public byte Status { get; set; }

        /// <summary>
        /// Gets or sets the Request change state.
        /// </summary>
        public byte RequestChangeState { get; set; }

        /// <summary>
        /// Gets or sets the Request change state.
        /// </summary>
        public byte ChangeStateOn { get; set; }

        public string GetOutputName()
        {
            string response = string.Empty;

            foreach (byte b in OutputName)
            {
                if ((char)b == '\0')
                {
                    break;
                }
                response += (char)b;
            }

            return response;
        }

        #endregion Public Properties
    }
}