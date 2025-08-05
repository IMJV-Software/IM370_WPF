namespace MitLib.Infrastructure.Data
{
    public class InterProcessData
    {
        #region Constants

        ////////////////////////
        // interprocess path
        ////////////////////////
        public const string IPC_PATH = @"D:\machine\interprocess";

        // root path to store input fbm maps.
        public const string IPC_FBM_INPUT_PATH = @"D:\machine\interprocess\fbm_inmap";

        // store location of currently processing map path
        public const string IPC_FBM_INPUT_IN_PROCESS = @"D:\machine\interprocess\fbm_inmap\inprocess.txt";

        // store location of map for upload
        public const string IPC_FBM_INPUT_PROCESSED = @"D:\machine\interprocess\fbm_inmap\processed.txt";

        // store location of map converted by ui for new processing
        public const string IPC_FBM_INPUT_CONVERTED = @"D:\machine\interprocess\fbm_inmap\converted.txt";

        // root path to store reject fbm maps.
        public const string IPC_FBM_REJECT_PATH = @"D:\machine\interprocess\fbm_rejectmap";

        // store location of currently processing map path
        public const string IPC_FBM_REJECT_IN_PROCESS = @"D:\machine\interprocess\fbm_rejectmap\inprocess.txt";

        // store location of map for upload
        public const string IPC_FBM_REJECT_PROCESSED = @"D:\machine\interprocess\fbm_rejectmap\processed.txt";

        // store location of map converted by ui for new processing
        public const string IPC_FBM_REJECT_CONVERTED = @"D:\machine\interprocess\fbm_rejectmap\converted.txt";

        // root path to store output fbm maps.
        public const string IPC_FBM_OUTPUT_PATH = @"D:\machine\interprocess\fbm_outmap";

        // store location of currently processing map path
        public const string IPC_FBM_OUTPUT_IN_PROCESS = "D:\\machine\\interprocess\\fbm_outmap\\inprocess.txt";

        // store location of map for upload
        public const string IPC_FBM_OUTPUT_PROCESSED = "D:\\machine\\interprocess\\fbm_outmap\\processed.txt";

        // store location of map converted by ui for new processing
        public const string IPC_FBM_OUTPUT_CONVERTED = "D:\\machine\\interprocess\\fbm_outmap\\converted.txt";










        public const string IPC_CFG_PATH = "D:\\machine\\interprocess\\cfg";

        // cater for control to publish run id define in program. detail TBA
        public const string IPC_CFG_RUNS = "D:\\machine\\interprocess\\cfg\\runs.fbc";

        // for runtime data. eg: running package & recipe info. detail TBA
        public const string IPC_RT_PATH = "D:\\machine\\interprocess\\rt";

        // for runtime running recipe info
        public const string IPC_RECIPE = "D:\\machine\\interprocess\\rt\\recipe.fbi";

        // for runtime running package info
        public const string IPC_PACKAGE = "D:\\machine\\interprocess\\rt\\package.fbi";

        // cater for ui to store misc info if needed
        public const string IPC_UI_PATH = "D:\\machine\\interprocess\\ui";

        ////////////////////////
        // interprocess path
        ////////////////////////
        // root path to store input ult fbm maps.
        public const string IPC_FBM_ULT_INPUT_PATH = "D:\\machine\\interprocess\\fbm_ult_inmap";

        //
        // root path to store output ult fbm maps.
        public const string IPC_FBM_ULT_OUTPUT_PATH = "D:\\machine\\interprocess\\fbm_ult_outmap";

        #endregion Constants
    }
}