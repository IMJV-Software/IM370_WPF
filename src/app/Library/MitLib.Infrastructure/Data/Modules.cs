namespace MitLib.Infrastructure.Data
{
    /// <summary>
    /// modules dot h in C++ cleasse
    /// </summary>
    ///

    public class ModdulesDotH
    {
        public enum Modules
        {
            MODULE_INVALID = -1,
            MODULE_GANTRY_TABLE = 0,
            MODULE_CONVEYOR,
            MODULE_LOADER,
            MODULE_UNLOADER,
            MODULE_SYSTEM,              
            NUM_MODULE

        }

        public static readonly string[] RunTimeClasses =
       {
           "Gantry Table",
           "Conveyor",
           "Loader",
           "Unloader",
           "Machine System",
       };

    }
}