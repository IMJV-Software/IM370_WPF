// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SecurityLevelDto.cs" company="MIT">
//
// </copyright>
// <summary>
//   The SecurityLevelDto is used to transfer the information from the SecurrityLevelTable to the application.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Data
{
    /// <summary>
    ///     The SecurityLevelDto is used to transfer the information from the SecurrityLevelTable to the application.
    /// </summary>
    ///

    [Table(Name = "SecurityLevel")]
    public class SecurityLevelDto : ViewModelBase
    {
        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="SecurityLevelDto"/> class.
        /// </summary>
        public SecurityLevelDto()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SecurityLevelDto"/> class.
        /// </summary>
        /// <param name="copyFrom">
        /// The copy from.
        /// </param>
        public SecurityLevelDto(SecurityLevelDto copyFrom)
        {
            this.Id = copyFrom.Id;
            this.PageName = copyFrom.PageName;
            this.PageItem = copyFrom.PageItem;
            this.SecurityLevel = copyFrom.SecurityLevel;
        }

        #endregion Constructors and Destructors

        #region Public Properties

        /// <summary>
        /// Gets or sets the id.
        /// </summary>
        [Column(Name = "ID", IsPrimaryKey = true)]
        public long Id
        {
            get { return GetValue(() => Id); }
            set { SetValue(() => Id, value); }
        }

        /// <summary>
        /// Gets or sets the Page Name.
        /// </summary>
        [Column(Name = "Page Name")]
        public string PageName
        {
            get { return GetValue(() => PageName); }
            set { SetValue(() => PageName, value); }
        }

        /// <summary>
        /// Gets or sets the Page Iem.
        /// </summary>
        [Column(Name = "Page Item")]
        public string PageItem
        {
            get { return GetValue(() => PageItem); }
            set { SetValue(() => PageItem, value); }
        }

        /// <summary>
        /// Gets or sets the Security Level.
        /// </summary>
        [Column(Name = "Security Level")]
        public SecurityLevelMode SecurityLevel
        {
            get { return GetValue(() => SecurityLevel); }
            set { SetValue(() => SecurityLevel, value); }
        }

        public SecurityLevelDto DeepCopy()
        {
            SecurityLevelDto TargetObj = new SecurityLevelDto();
            foreach (var prop in typeof(SecurityLevelDto).GetProperties())
            {
                var strValue = prop.GetValue(this, null);
                prop.SetValue(TargetObj, strValue, null);
            }

            return TargetObj;
        }

        #endregion Public Properties
    }
}