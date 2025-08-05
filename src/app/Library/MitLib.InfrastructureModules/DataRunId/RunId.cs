using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MitLib.InfrastructureModules.Data;
using MitLib.Utility.IniFiles;
using MitLib.Infrastructure.IniFile;
using MitLib.Infrastructure.Logging;

namespace MitLib.InfrastructureModules.DataRunId
{
    public class RunId
    {
        private IniFile runtimeIni = new IniFile(IniConstData.RUNTIME_INI);

        /// <summary>
        ///     The log.
        /// </summary>
        private readonly ILogger log = LogManager.GetLogger<RunId>();

        Dictionary<RunClasses, int> dictRunId = new Dictionary<RunClasses, int>();

        public RunId()
        {
            //Init();
        }

        public void Init()
        {
            dictRunId.Clear();

            for (int i = 0; i < (int)RunClasses.NUM_RUN; i++)
            {
                RunClasses eRun = (RunClasses)i;

                dictRunId.Add(eRun, runtimeIni.GetInteger("Run Id", eRun.ToString(), -1));
            }
        }

        public int Id(RunClasses eRun)
        {
            if (dictRunId.Count == 0)
            {
                // old design
                return (int)eRun;
            }

            int runId;
            if (dictRunId.TryGetValue(eRun, out runId)
                && runId != -1)
            {
                return runId;
            }

            log.Info("Using C# RunId Enum");
            //
            return (int)eRun;
        }

    }
}
