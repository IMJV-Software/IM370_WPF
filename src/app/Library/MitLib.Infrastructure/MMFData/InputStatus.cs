// --------------------------------------------------------------------------------------------------------------------
// <copyright file="InputStatus.cs" company="MIT">
//
// </copyright>
// <summary>

// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System.Runtime.InteropServices;

namespace MitLib.Infrastructure.Data
{
    /// <summary>
    ///     InputStatus is read from Share momery file.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public class InputStatus
    {
        #region Public Properties

        /// <summary>
        ///    Gets and Sets The input name
        /// </summary>
        //  public string InputName { get; set; }
        public byte[] InputName = new byte[100];

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        public byte Status { get; set; }

        public string GetInputName()
        {
            string response = string.Empty;

            foreach (byte b in InputName)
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