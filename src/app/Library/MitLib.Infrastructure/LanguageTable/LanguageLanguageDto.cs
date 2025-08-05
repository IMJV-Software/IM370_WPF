//--------------------------------------------------------------------------------------------------------------------
//<copyright file="LanguageLanguageDto.cs" company= "MIT">
//
// </copyright>
// <summary>
//   The LanguageLanguageDto is used to transfer the information from the LanguageLanguageTable to the application.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Data
{
	/// <summary>
	///  The LanguageLanguageDto is used to transfer the information from the LanguageLanguageTable to the application.
	///[Total Column in Table = "4")]
	/// </summary>

	[Table(Name = "Language")]
    public class LanguageLanguageDto : ViewModelBase
	{
		#region Public Properties

		/// <summary>
		/// Gets or sets the ID.
		/// </summary>
		[Column(Name = "ID", IsPrimaryKey = true)]
		public long ID { get; set; }

		/// <summary>
		/// Gets or sets the Language.
		/// </summary>
		[Column(Name = "Language")]
		public string Language { get; set; }

		/// <summary>
		/// Gets or sets the Language ID.
		/// </summary>
		[Column(Name = "Language ID")]
		public long LanguageID { get; set; }

		/// <summary>
		/// Gets or sets the Enable.
		/// </summary>
		[Column(Name = "Enable")]
		public bool Enable { get; set; }


		#endregion Public Properties
	}
}
