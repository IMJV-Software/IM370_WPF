namespace MitLib.Infrastructure.Data
{
    [Table(Name = "RecipeManagement")]
    public class RecipeManagementDto
    {
        [Column(Name = "ID", IsPrimaryKey = false)]
        public int ID { get; set; }

        [Column(Name = "Recipe Name", IsPrimaryKey = true)]
        public string RecipeName { get; set; }

        [Column(Name = "Package Name")]
        public string PackageName { get; set; }

        [Column(Name = "Operation Mode")]
        public string OperationMode { get; set; }

        [Column(Name = "Wafer Loading")]
        public string WaferLoading { get; set; }

        [Column(Name = "Report Handler")]
        public string ReportHandler { get; set; }

        [Column(Name = "Version")]
        public string RecipeVersion { get; set; }

        [Column(Name = "Editor")]
        public string RecipeEditor { get; set; }

        [Column(Name = "Inspection Type")]
        public string InspectionType { get; set; }
    }
}