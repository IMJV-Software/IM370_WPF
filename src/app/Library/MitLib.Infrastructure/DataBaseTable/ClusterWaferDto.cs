//--------------------------------------------------------------------------------------------------------------------
//<copyright file="ClusterWaferDto.cs" company= "MIT">
//
// </copyright>
// <summary>
//   The ClusterWaferDto is used to transfer the information from the ClusterWaferTable to the application.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Data
{
    /// <summary>
    ///  The ClusterWaferDto is used to transfer the information from the ClusterWaferTable to the application.
    ///[Total Column in Table = "21")]
    /// </summary>

    [Table(Name = "ClusterWafer")]
    public class ClusterWaferDto
    {
        #region Public Properties

        /// <summary>
        /// Gets or sets the Package Name.
        /// </summary>
        [Column(Name = "Package Name", IsPrimaryKey = true)]
        public string PackageName { get; set; }

        /// <summary>
        /// Gets or sets the Map Origin Offset Col.
        /// </summary>
        [Column(Name = "Map Origin Offset Col")]
        public long MapOriginOffsetCol { get; set; }

        /// <summary>
        /// Gets or sets the Map Origin Offset Row.
        /// </summary>
        [Column(Name = "Map Origin Offset Row")]
        public long MapOriginOffsetRow { get; set; }

        /// <summary>
        /// Gets or sets the Imprint Offset X.
        /// </summary>
        [Column(Name = "Imprint Offset X")]
        public double ImprintOffsetX { get; set; }

        /// <summary>
        /// Gets or sets the Imprint Offset Y.
        /// </summary>
        [Column(Name = "Imprint Offset Y")]
        public double ImprintOffsetY { get; set; }

        /// <summary>
        /// Gets or sets the Cluster Col.
        /// </summary>
        [Column(Name = "Cluster Col")]
        public long ClusterCol { get; set; }

        /// <summary>
        /// Gets or sets the Cluster Row.
        /// </summary>
        [Column(Name = "Cluster Row")]
        public long ClusterRow { get; set; }

        /// <summary>
        /// Gets or sets the Cluster Gap X.
        /// </summary>
        [Column(Name = "Cluster Gap X")]
        public double ClusterGapX { get; set; }

        /// <summary>
        /// Gets or sets the Cluster Gap Y.
        /// </summary>
        [Column(Name = "Cluster Gap Y")]
        public double ClusterGapY { get; set; }

        /// <summary>
        /// Gets or sets the Num Of Group.
        /// </summary>
        [Column(Name = "Num Of Group")]
        public long NumOfGroup { get; set; }

        /// <summary>
        /// Gets or sets the Group Col.
        /// </summary>
        [Column(Name = "Group Col")]
        public long GroupCol { get; set; }

        /// <summary>
        /// Gets or sets the Group Row.
        /// </summary>
        [Column(Name = "Group Row")]
        public long GroupRow { get; set; }

        /// <summary>
        /// Gets or sets the Group Gap X.
        /// </summary>
        [Column(Name = "Group Gap X")]
        public double GroupGapX { get; set; }

        /// <summary>
        /// Gets or sets the Group Gap Y.
        /// </summary>
        [Column(Name = "Group Gap Y")]
        public double GroupGapY { get; set; }

        /// <summary>
        /// Gets or sets the Group Die X.
        /// </summary>
        [Column(Name = "Group Die X")]
        public double GroupDieX { get; set; }

        /// <summary>
        /// Gets or sets the Group Die Y.
        /// </summary>
        [Column(Name = "Group Die Y")]
        public double GroupDieY { get; set; }

        /// <summary>
        /// Gets or sets the Group Die Gap X.
        /// </summary>
        [Column(Name = "Group Die Gap X")]
        public double GroupDieGapX { get; set; }

        /// <summary>
        /// Gets or sets the Group Die Gap Y.
        /// </summary>
        [Column(Name = "Group Die Gap Y")]
        public double GroupDieGapY { get; set; }

        /// <summary>
        /// Gets or sets the Group Inspect Type.
        /// </summary>
        [Column(Name = "Group Inspect Type")]
        public long GroupInspectType { get; set; }

        /// <summary>
        /// Gets or sets the Group Start Col.
        /// </summary>
        [Column(Name = "Group Start Col")]
        public long GroupStartCol { get; set; }

        /// <summary>
        /// Gets or sets the Group Start Row.
        /// </summary>
        [Column(Name = "Group Start Row")]
        public long GroupStartRow { get; set; }

        #endregion Public Properties


        public ClusterWaferDto DeepCopy()
        {
            ClusterWaferDto TargetObj = new ClusterWaferDto();
            foreach (var prop in typeof(ClusterWaferDto).GetProperties())
            {
                var strValue = prop.GetValue(this, null);
                prop.SetValue(TargetObj, strValue, null);
            }

            return TargetObj;
        }
    }
}