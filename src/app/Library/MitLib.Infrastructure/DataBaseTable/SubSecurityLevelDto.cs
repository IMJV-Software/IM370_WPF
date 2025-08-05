// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SubSecurityLevelDto.cs" company="MIT">
//
// </copyright>
// <summary>
//   The SubSecurityLevelDto is used to transfer the information from the SecurrityLevelTable to the application.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Data
{
    /// <summary>
    ///     The SubSecurityLevelDto is used to transfer the information from the SecurrityLevelTable to the application.
    /// </summary>
    ///

    [Table(Name = "SubSecurityLevel")]
    public class SubSecurityLevelDto : ViewModelBase
    {
        #region Fields

        /// <summary>
        /// The amber light.
        /// </summary>
        private SecurityLevelMode securitylevel;

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="SubSecurityLevelDto"/> class.
        /// </summary>
        public SubSecurityLevelDto()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SubSecurityLevelDto"/> class.
        /// </summary>
        /// <param name="copyFrom">
        /// The copy from.
        /// </param>
        public SubSecurityLevelDto(SubSecurityLevelDto copyFrom)
        {
            this.Id = copyFrom.Id;
            this.PageName = copyFrom.PageName;
            this.SubPageName = copyFrom.SubPageName;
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
        [Column(Name = "Sub Page Name")]
        public string SubPageName
        {
            get { return GetValue(() => SubPageName); }
            set { SetValue(() => SubPageName, value); }
        }

        /// <summary>
        /// Gets or sets the Page Iem.
        /// </summary>
        [Column(Name = "Security Level")]
        public SecurityLevelMode SecurityLevel
        {
            get { return GetValue(() => SecurityLevel); }
            set { SetValue(() => SecurityLevel, value); }
        }


        public SubSecurityLevelDto DeepCopy()
        {
            SubSecurityLevelDto TargetObj = new SubSecurityLevelDto();
            foreach (var prop in typeof(SubSecurityLevelDto).GetProperties())
            {
                var strValue = prop.GetValue(this, null);
                prop.SetValue(TargetObj, strValue, null);
            }

            return TargetObj;
        }
        #endregion Public Properties
    }
}