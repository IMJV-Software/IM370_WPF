//--------------------------------------------------------------------------------------------------------------------
//<copyright file="MotorSpeedDto.cs" company= "MIT">
//
// </copyright>
// <summary>
//   The MotorSpeedDto is used to transfer the information from the MotorSpeedTable to the application.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Data
{
    /// <summary>
    ///  The MotorSpeedDto is used to transfer the information from the MotorSpeedTable to the application.
    ///[Total Column in Table = "33")]
    /// </summary>

    [Table(Name = "MotorSpeed")]
    public class MotorSpeedDto
    {
        #region Public Properties

        /// <summary>
        /// Gets or sets the ID.
        /// </summary>
        [Column(Name = "ID", IsPrimaryKey = false)]
        public long ID { get; set; }

        /// <summary>
        /// Gets or sets the Package Name.
        /// </summary>
        [Column(Name = "Package Name", IsPrimaryKey = true)]
        public string PackageName { get; set; }

        /// <summary>
        /// Gets or sets the Motor Name.
        /// </summary>
        [Column(Name = "Motor Name")]
        public string MotorName { get; set; }

        /// <summary>
        /// Gets or sets the Home Start Speed.
        /// </summary>
        [Column(Name = "Home Start Speed")]
        public double HomeStartSpeed { get; set; }

        /// <summary>
        /// Gets or sets the Home Max Speed.
        /// </summary>
        [Column(Name = "Home Max Speed")]
        public double HomeMaxSpeed { get; set; }

        /// <summary>
        /// Gets or sets the Home Acc Rate.
        /// </summary>
        [Column(Name = "Home Acc Rate")]
        public double HomeAccRate { get; set; }

        /// <summary>
        /// Gets or sets the Home Dec Rate.
        /// </summary>
        [Column(Name = "Home Dec Rate")]
        public double HomeDecRate { get; set; }

        /// <summary>
        /// Gets or sets the Home Percentage.
        /// </summary>
        [Column(Name = "Home Percentage")]
        public double HomePercentage { get; set; }

        /// <summary>
        /// Gets or sets the Slow Start Speed.
        /// </summary>
        [Column(Name = "Slow Start Speed")]
        public double SlowStartSpeed { get; set; }

        /// <summary>
        /// Gets or sets the Slow Max Speed.
        /// </summary>
        [Column(Name = "Slow Max Speed")]
        public double SlowMaxSpeed { get; set; }

        /// <summary>
        /// Gets or sets the Slow Acc Rate.
        /// </summary>
        [Column(Name = "Slow Acc Rate")]
        public double SlowAccRate { get; set; }

        /// <summary>
        /// Gets or sets the Slow Dec Rate.
        /// </summary>
        [Column(Name = "Slow Dec Rate")]
        public double SlowDecRate { get; set; }

        /// <summary>
        /// Gets or sets the Slow Over Velocity.
        /// </summary>
        [Column(Name = "Slow Over Velocity")]
        public double SlowOverVelocity { get; set; }

        /// <summary>
        /// Gets or sets the Slow Percentage.
        /// </summary>
        [Column(Name = "Slow Percentage")]
        public double SlowPercentage { get; set; }

        /// <summary>
        /// Gets or sets the Normal Start Speed.
        /// </summary>
        [Column(Name = "Normal Start Speed")]
        public double NormalStartSpeed { get; set; }

        /// <summary>
        /// Gets or sets the Normal Max Speed.
        /// </summary>
        [Column(Name = "Normal Max Speed")]
        public double NormalMaxSpeed { get; set; }

        /// <summary>
        /// Gets or sets the Normal Acc Rate.
        /// </summary>
        [Column(Name = "Normal Acc Rate")]
        public double NormalAccRate { get; set; }

        /// <summary>
        /// Gets or sets the Normal Dec Rate.
        /// </summary>
        [Column(Name = "Normal Dec Rate")]
        public double NormalDecRate { get; set; }

        /// <summary>
        /// Gets or sets the Normal Over Velocity.
        /// </summary>
        [Column(Name = "Normal Over Velocity")]
        public double NormalOverVelocity { get; set; }

        /// <summary>
        /// Gets or sets the Normal Percentage.
        /// </summary>
        [Column(Name = "Normal Percentage")]
        public double NormalPercentage { get; set; }

        /// <summary>
        /// Gets or sets the Slow Speed Limit Start Speed.
        /// </summary>
        [Column(Name = "Slow Speed Limit Start Speed")]
        public double SlowSpeedLimitStartSpeed { get; set; }

        /// <summary>
        /// Gets or sets the Slow Speed Limit Max Speed.
        /// </summary>
        [Column(Name = "Slow Speed Limit Max Speed")]
        public double SlowSpeedLimitMaxSpeed { get; set; }

        /// <summary>
        /// Gets or sets the Slow Speed Limit Acc Rate.
        /// </summary>
        [Column(Name = "Slow Speed Limit Acc Rate")]
        public double SlowSpeedLimitAccRate { get; set; }

        /// <summary>
        /// Gets or sets the Slow Speed Limit Dec Rate.
        /// </summary>
        [Column(Name = "Slow Speed Limit Dec Rate")]
        public double SlowSpeedLimitDecRate { get; set; }

        /// <summary>
        /// Gets or sets the Slow Speed Limit Over Velocity.
        /// </summary>
        [Column(Name = "Slow Speed Limit Over Velocity")]
        public double SlowSpeedLimitOverVelocity { get; set; }

        /// <summary>
        /// Gets or sets the Slow Speed Limit Percentage.
        /// </summary>
        [Column(Name = "Slow Speed Limit Percentage")]
        public double SlowSpeedLimitPercentage { get; set; }

        /// <summary>
        /// Gets or sets the Normal Speed Limit Start Speed.
        /// </summary>
        [Column(Name = "Normal Speed Limit Start Speed")]
        public double NormalSpeedLimitStartSpeed { get; set; }

        /// <summary>
        /// Gets or sets the Normal Speed Limit Max Speed.
        /// </summary>
        [Column(Name = "Normal Speed Limit Max Speed")]
        public double NormalSpeedLimitMaxSpeed { get; set; }

        /// <summary>
        /// Gets or sets the Normal Speed Limit Acc Rate.
        /// </summary>
        [Column(Name = "Normal Speed Limit Acc Rate")]
        public double NormalSpeedLimitAccRate { get; set; }

        /// <summary>
        /// Gets or sets the Normal Speed Limit Dec Rate.
        /// </summary>
        [Column(Name = "Normal Speed Limit Dec Rate")]
        public double NormalSpeedLimitDecRate { get; set; }

        /// <summary>
        /// Gets or sets the Normal Speed Limit Over Velocity.
        /// </summary>
        [Column(Name = "Normal Speed Limit Over Velocity")]
        public double NormalSpeedLimitOverVelocity { get; set; }

        /// <summary>
        /// Gets or sets the Normal Speed Limit Percentage.
        /// </summary>
        [Column(Name = "Normal Speed Limit Percentage")]
        public double NormalSpeedLimitPercentage { get; set; }

        /// <summary>
        /// Gets or sets the Normal Speed Mode.
        /// </summary>
        [Column(Name = "Normal Speed Mode")]
        public bool NormalSpeedMode { get; set; }

        #endregion Public Properties
    }
}