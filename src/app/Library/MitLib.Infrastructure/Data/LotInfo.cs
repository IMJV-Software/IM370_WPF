namespace MitLib.Infrastructure.Data
{
    using System;
    using Utility;

    public class LotInfo
    {

        public LotInfo()
        {
            LotNumber = "";
            RecipeName = "";
            PackageName = "";
            OperatorName = "";
            ProductNumber = "";
            Mounter = "";
            PostReFlow = "";
            InspectionType = "";
            ReportGenerator = "";
            StartTime = "";
        }

        public string LotNumber { get; set; }
        public string RecipeName { get; set; }
        public string PackageName { get; set; }
        public string OperatorName { get; set; }
        public string ProductNumber { get; set; }
        public string Mounter { get; set; }
        public string PostReFlow { get; set; }
        public string InspectionType { get; set; }
        public string ReportGenerator { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        
        public string GetDateTimeStrInDMY()
        {
            if (StartTime == "")
            {
                return "";
            }
            DateTime dt = Convert.ToDateTime(StartTime);
            string dtDMY = dt.ToString(DateFormat.DMY_TIME_FORMAT);
            return dtDMY;
        }
    }
}