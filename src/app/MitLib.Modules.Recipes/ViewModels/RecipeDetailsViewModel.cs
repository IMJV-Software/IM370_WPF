using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.Composition;
using System.ComponentModel.DataAnnotations;

namespace MitLib.Modules.Recipes.ViewModels
{
    
    class RecipeDetailsViewModel
    {
        [Required(AllowEmptyStrings=true)]
        public string RecipeName { get; set; }

        [Required(AllowEmptyStrings = true)]
        public string PackageName { get; set; }

        [Required(AllowEmptyStrings = true)]
        public string OperationMode { get; set; }

        [Required(AllowEmptyStrings = true)]
        public string WaferLoading { get; set; }

        [Required(AllowEmptyStrings = true)]
        public string MapLocation { get; set; }

        [Required(AllowEmptyStrings = true)]
        public string MaterialFlow { get; set; }

        [Required(AllowEmptyStrings = true)]
        public string TapeAndReelOne { get; set; }

        [Required(AllowEmptyStrings = true)]
        public string TapeAndReelTwo { get; set; }

        [Required(AllowEmptyStrings = true)]
        public string WaferAlignmentMethod { get; set; }

        [Required(AllowEmptyStrings = true)]
        public string PickDirection { get; set; }

        [Required(AllowEmptyStrings = true)]
        public string SearchToPickDieMethod { get; set; }

        [Required(AllowEmptyStrings = true)]
        public string EjectorBackLightEnable { get; set; }

        [Required(AllowEmptyStrings = true)]
        public string EjectorPinInspectionEnable { get; set; }
    }
}
