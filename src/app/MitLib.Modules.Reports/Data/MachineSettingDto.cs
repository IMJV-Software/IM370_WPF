using MitLib.Infrastructure.Data;

namespace MitLib.Modules.Reports.Data
{
    [Table(Name = "MachineSetting")]
    public class MachineSettingDto
    {
        /// <summary>
        /// Gets or sets the ID.
        /// </summary>
        [Column(Name = "ID", IsPrimaryKey = true)]
        public long ID { get; set; }

        /// <summary>
        /// Gets or sets the Machine ID.
        /// </summary>
        [Column(Name = "Machine ID")]
        public string MachineID { get; set; }

        /// <summary>
        /// Gets or sets the Auto Delete Lot Enable.
        /// </summary>
        [Column(Name = "Auto Delete Lot Enable")]
        public bool AutoDeleteLotEnable { get; set; }

        /// <summary>
        /// Gets or sets the Keep Lot Period.
        /// </summary>
        [Column(Name = "Keep Lot Period")]
        public long KeepLotPeriod { get; set; }

        /// <summary>
        /// Gets or sets the Auto Print Lot Report Enable.
        /// </summary>
        [Column(Name = "Auto Print Lot Report Enable")]
        public bool AutoPrintLotReportEnable { get; set; }

        /// <summary>
        /// Gets or sets the Door Safety Enable.
        /// </summary>
        [Column(Name = "Door Safety Enable")]
        public bool DoorSafetyEnable { get; set; }

        /// <summary>
        /// Gets or sets the Pwd1.
        /// </summary>
        [Column(Name = "Pwd1")]
        public string PwdOne { get; set; }

        /// <summary>
        /// Gets or sets the Pwd2.
        /// </summary>
        [Column(Name = "Pwd2")]
        public string PwdTwo { get; set; }

        /// <summary>
        /// Gets or sets the Pwd3.
        /// </summary>
        [Column(Name = "Pwd3")]
        public string PwdThree { get; set; }

        /// <summary>
        /// Gets or sets the Pwd4.
        /// </summary>
        [Column(Name = "Pwd4")]
        public string PwdFour { get; set; }

        /// <summary>
        /// Gets or sets the EquipmentVenderName.
        /// </summary>
        [Column(Name = "EquipmentVenderName")]
        public string EquipmentVenderName { get; set; }

        /// <summary>
        /// Gets or sets the EquipmentName.
        /// </summary>
        [Column(Name = "EquipmentName")]
        public string EquipmentName { get; set; }
    }
}