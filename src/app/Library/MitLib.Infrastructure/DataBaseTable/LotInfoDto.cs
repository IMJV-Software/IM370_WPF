using System;
namespace MitLib.Infrastructure.Data
{
	[Table(Name = "Lot Info")]
    public class LotInfoDto : ViewModelBase
	{
        public bool IsSelected
        {
            get { return GetValue(() => IsSelected); }
            set { SetValue(() => IsSelected, value); System.Console.WriteLine(StartLotTime + value); }
        }

        [Column(Name = "Lot Number", IsPrimaryKey = true)]
        public string LotNumber { get; set; }

        [Column(Name = "Package Name")]
        public string PackageName { get; set; }

        [Column(Name = "Recipe Name")]
        public string RecipeName { get; set; }

        [Column(Name = "Operator")]
        public string Operator { get; set; }

        [Column(Name = "Product Number")]
        public string ProductNumber { get; set; }

        [Column(Name = "Mounter")]
        public string Mounter { get; set; }

        [Column(Name = "Post ReFlow")]
        public string PostReFlow { get; set; }

        [Column(Name = "Inspection Type")]
        public string InspectionType { get; set; }

        [Column(Name = "Report Generator")]
        public string ReportGenerator { get; set; }

        [Column(Name = "Start Lot Time")]
        public string StartLotTime { get; set; }

        public DateTime DateTimeStartLot
        {
            get
            {
                DateTime t = Convert.ToDateTime(StartLotTime);
                return t;
            }
        }

        [Column(Name = "End Lot Time")]
        public string EndLotTime { get; set; }

        public DateTime DateTimeEndLot
        {
            get
            {
                DateTime t = Convert.ToDateTime(EndLotTime);
                return t;
            }
        }

        [Column(Name = "Process Uph")]
        public int ProcessUph { get; set; }

        [Column(Name = "Sprint Uph / Cycle Time")]
        public int SprintUphCycleTime { get; set; }

        [Column(Name = "Processed Wafer Count")]
        public int ProcessedWaferCount { get; set; }
    }
}