//--------------------------------------------------------------------------------------------------------------------
//<copyright file="MaintenanceLanguageDto.cs" company= "MIT">
//
// </copyright>
// <summary>
//   The MaintenanceLanguageDto is used to transfer the information from the MaintenanceLanguageTable to the application.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Data
{
	/// <summary>
	///  The MaintenanceLanguageDto is used to transfer the information from the MaintenanceLanguageTable to the application.
	///[Total Column in Table = "5")]
	/// </summary>

	[Table(Name = "Maintenance")]
    public class MaintenanceLanguageDto : ViewModelBase
	{
		#region Public Properties
        /// <summary>
        /// LanguageID
        /// </summary>
        public int LanguageID
        {
            get { return GetValue(() => LanguageID); }
            set
            {
                SetValue(() => LanguageID, value);
                if (LanguageID == 0)
                {
                    MenuName = Language_L0;
                }
                else if (LanguageID == 1)
                {
                    MenuName = Language_L1;
                }
                else
                {
                    MenuName = Language_L2;
                }
                if (MenuName == "")
                {
                    MenuName = Language_L0;
                }
            }
        }

		/// <summary>
		/// Gets or sets the ID.
		/// </summary>
		[Column(Name = "ID", IsPrimaryKey = true)]
		public long ID { get; set; }

		/// <summary>
		/// Gets or sets the Menu Name.
		/// </summary>
		[Column(Name = "Menu Name")]
		public string MenuName { get; set; }

		/// <summary>
		/// Gets or sets the Language_L0.
		/// </summary>
		[Column(Name = "Language_L0")]
		public string Language_L0 { get; set; }

		/// <summary>
		/// Gets or sets the Language_L1.
		/// </summary>
		[Column(Name = "Language_L1")]
		public string Language_L1 { get; set; }

		/// <summary>
		/// Gets or sets the Language_L2.
		/// </summary>
		[Column(Name = "Language_L2")]
		public string Language_L2 { get; set; }


		#endregion Public Properties
	}
}
