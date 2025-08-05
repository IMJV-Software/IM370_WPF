namespace MitLib.Infrastructure.Data
{
    [Table(Name = "ToolLife")]
    public class ToolLifeDto
    {
        [Column(Name = "ID", IsPrimaryKey = true)]
        public long ID { get; set; }

        [Column(Name = "Module Name", IsPrimaryKey = false)]
        public string ModuleName { get; set; }

        [Column(Name = "Limit Check Based")]
        public long LimitCheckBased { get; set; }

        [Column(Name = "Hour Limit")]
        public long HourLimit { get; set; }

        [Column(Name = "Life Limit")]
        public long LifeLimit { get; set; }

        [Column(Name = "Warning Hour Limit")]
        public long WarningHourLimit { get; set; }

        [Column(Name = "Warning Life Limit")]
        public long WarningLifeLimit { get; set; }

        public long CurrentLifeHour { get; set; }

        public long CurrentLifeCount { get; set; }

        [Column(Name = "Time Installed")]
        public string TimeInstalled { get; set; }

        public ToolLifeDto DeepCopy()
        {
            ToolLifeDto TargetObj = new ToolLifeDto();
            foreach (var prop in typeof(ToolLifeDto).GetProperties())
            {
                var strValue = prop.GetValue(this, null);
                prop.SetValue(TargetObj, strValue, null);
            }

            return TargetObj;
        }
    }
}