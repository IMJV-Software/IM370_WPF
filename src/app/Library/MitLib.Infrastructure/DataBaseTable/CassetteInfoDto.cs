namespace MitLib.Infrastructure.Data
{
    [Table(Name = "CassetteInfo")]
    public class CassetteInfoDto
    {

        public IOStatus CassetteStatus { get; set; }

        [Column(Name = "Cassette Name", IsPrimaryKey = true)]
        public string CassetteName { get; set; }

        [Column(Name = "Loader Slot Pitch")]
        public double LoaderSlotPitch { get; set; }

        [Column(Name = "Num of Loader Slot")]
        public int NumLoaderSlot { get; set; }

        [Column(Name = "Loader Start From Top")]
        public string LoaderStartFromTop { get; set; }

        [Column(Name = "Unloader Slot Pitch")]
        public double UnloaderSlotPitch { get; set; }

        [Column(Name = "Num of Unloader Slot")]
        public int NumUnloaderSlot { get; set; }

        [Column(Name = "Unloader Start From Top")]
        public string UnloaderStartFromTop { get; set; }

        public CassetteInfoDto DeepCopy()
        {
            CassetteInfoDto TargetObj = new CassetteInfoDto();
            foreach (var prop in typeof(CassetteInfoDto).GetProperties())
            {
                var strValue = prop.GetValue(this, null);
                prop.SetValue(TargetObj, strValue, null);
            }

            return TargetObj;
        }
    }
}