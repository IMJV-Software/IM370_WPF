// --------------------------------------------------------------------------------------------------------------------
// <copyright file="AlarmDto.cs" company="">
//
// </copyright>
// <summary>
//   The AlarmDto is used to transfer the information from the JamTable to the application.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Data
{
    /// <summary>
    ///     The AlarmDto is used to transfer the information from the JamTable to the application.
    ///     Remarks: properties allowed UI side changing should implement ViewModeBase methods.
    /// </summary>
    [Table(Name = "JamTable")]
    public class AlarmDto : ViewModelBase
    {
        #region Public Properties

        /// <summary>
        /// Gets or sets the alarm category.
        /// </summary>
        [Column(Name = "JamCategory", Default = "0")]
        public int AlarmCategory
        {
            get { return GetValue(() => AlarmCategory); }
            set { SetValue(() => AlarmCategory, value); }
        }

        /// <summary>
        /// Gets or sets the alarm type.
        /// </summary>
        [Column(Name = "Type", MapEnum = true)]
        public AlarmType AlarmType { get; set; }

        /// <summary>
        /// Gets or sets the id.
        /// </summary>
        [Column(Name = "JamNo", IsPrimaryKey = true)]
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the message.
        /// </summary>
        [Column(Name = "JamMsg")]
        public string Message
        {
            get { return GetValue(() => Message); }
            set { SetValue(() => Message, value); }
        }

        /// <summary>
        /// Gets or sets the message id.
        /// </summary>
        [Column(Name = "JamMsgID")]
        public string MessageId { get; set; }

        /// <summary>
        /// Gets or sets the module name.
        /// </summary>
        [Column(Name = "Module Name")]
        public string ModuleName { get; set; }

        /// <summary>
        /// Gets or sets the remedy 1.
        /// </summary>
        [Column(Name = "Remedy1")]
        public string Remedy1
        {
            get { return GetValue(() => Remedy1); }
            set { SetValue(() => Remedy1, value); }
        }

        /// <summary>
        /// Gets or sets the remedy 2.
        /// </summary>
        [Column(Name = "Remedy2")]
        public string Remedy2 { get; set; }

        /// <summary>
        /// Gets or sets the remedy 3.
        /// </summary>
        [Column(Name = "Remedy3")]
        public string Remedy3 { get; set; }

        /// <summary>
        /// Gets and Sets SWF files name
        /// </summary>
        [Column(Name = "Bitmap1")]
        public string SWFName { get; set; }

        #endregion Public Properties
    }
}