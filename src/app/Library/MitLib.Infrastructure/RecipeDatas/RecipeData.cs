using MitLib.Infrastructure.Data;

namespace MitLib.Infrastructure.RecipeDatas
{
    public class RecipeData : ViewModelBase
    {
        public SelectionStatus SelectionStatus
        {
            get { return GetValue(() => SelectionStatus); }
            set { SetValue(() => SelectionStatus, value); }
        }

        public int ID { get; set; }

        [Column(Name = "Recipe Name", IsPrimaryKey = true)]
        public string RecipeName
        {
            get { return GetValue(() => RecipeName); }
            set { SetValue(() => RecipeName, value); }
        }

        [Column(Name = "Package Name")]
        public string PackageName
        {
            get { return GetValue(() => PackageName); }
            set { SetValue(() => PackageName, value); }
        }

        [Column(Name = "Operation Mode")]
        public string OperationMode
        {
            get { return GetValue(() => OperationMode); }
            set { SetValue(() => OperationMode, value); }
        }

        [Column(Name = "Wafer Loading")]
        public string WaferLoading
        {
            get { return GetValue(() => WaferLoading); }
            set { SetValue(() => WaferLoading, value); }
        }

        [Column(Name = "Report Handler")]
        public string ReportHandler
        {
            get { return GetValue(() => ReportHandler); }
            set { SetValue(() => ReportHandler, value); }
        }

        [Column(Name = "Version")]
        public string RecipeVersion
        {
            get { return GetValue(() => RecipeVersion); }
            set { SetValue(() => RecipeVersion, value); }
        }

        [Column(Name = "Editor")]
        public string RecipeEditor
        {
            get { return GetValue(() => RecipeEditor); }
            set { SetValue(() => RecipeEditor, value); }
        }

        [Column(Name = "Inspection Type")]
        public string InspectionType
        {
            get { return GetValue(() => InspectionType); }
            set { SetValue(() => InspectionType, value); }
        }

        public RecipeData DeepCopy()
        {
            RecipeData TargetObj = new RecipeData();
            foreach (var prop in typeof(RecipeData).GetProperties())
            {
                var strValue = prop.GetValue(this, null);
                prop.SetValue(TargetObj, strValue, null);
            }

            return TargetObj;
        }
    }
}