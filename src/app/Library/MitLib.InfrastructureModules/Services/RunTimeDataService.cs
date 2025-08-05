// --------------------------------------------------------------------------------------------------------------------
// <copyright file="JobsService.cs" company="MIT">
//
// </copyright>
// <summary>
//   The job service.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.InfrastructureModules.Services
{
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.Models;
    using MitLib.Infrastructure.PackageDatas;
    using MitLib.Infrastructure.PackageHandlers;
    using MitLib.Infrastructure.RaCPackageDatas;
    using MitLib.Infrastructure.RaCPackageHandlers;
    using MitLib.Infrastructure.RecipeDatas;
    using MitLib.Infrastructure.RecipeHandlers;
    using MitLib.InfrastructureModules.DataConstant;
    using MitLib.InfrastructureModules.Interfaces;
    using MitLib.Utility.IniFiles;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Linq;
    using Utility;

    /// <summary>
    /// The Job service
    /// </summary>
    [Export(typeof(IRunTimeDataService))]
    [PartCreationPolicy(CreationPolicy.Shared)]
    public class RunTimeDataService : IRunTimeDataService
    {
        #region Private Field

        private const double MECH_PRISM_MIN_DIST = 1.0; // MUST not be least than this
        private const double TNR_POCKET_JIG_REF = 12.0;
        private const string POSITIONNAME = "Position Name";
        private const string CALCULATEDVALUE = "Calculated Value";

        private Dictionary<int, double> _dictLoadWaferHeight;
        /// <summary>
        ///     Gets or sets the event aggregator.
        /// </summary>
        private IEventAggregator EventAggregator { get; set; }

        /// <summary>
        /// Recipe handler
        /// </summary>
        private readonly IRecipeHandler recipeHandler;

        /// <summary>
        /// Package handler
        /// </summary>
        private readonly IPackageHandler packageHandler;

        /// <summary>
        /// RaC Package handler
        /// </summary>
        private readonly IRaCPackageHandler racpackageHandler;

        /// <summary>
        /// Motor position service
        /// </summary>
        private readonly IMachineDataService<MotorPositionDto> posService;

        /// <summary>
        /// Motor speed service
        /// </summary>
        private readonly IMachineDataService<MotorSpeedDto> speedService;

        /// <summary>
        /// Sub position service
        /// </summary>
        private readonly IMachineDataService<MotorSubFieldDto> subPosService;

        /// <summary>
        /// Send command to Handler
        /// </summary>
        private readonly IMachineService machineService;

        private bool m_LotOpened = false;

        private IniFile runtimeIni = new IniFile(IniConstData.RUNTIME_INI);
        private IniFile MachineIni = new IniFile(IniConstData.MACHINE_INI);
        private IniFile ConfigIni = new IniFile(IniConstData.CONFIG_INI);

        #endregion Private Field

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="JobsService"/> class.
        /// </summary>
        /// <param name="eventAggregator">
        /// The event aggregator.
        /// </param>
        [ImportingConstructor]
        public RunTimeDataService(IEventAggregator eventAggregator
            , IMachineDataService<MotorSubFieldDto> _subPosService
            , IMachineService _machineService
            , IMachineDataService<MotorPositionDto> _posService
            , IMachineDataService<MotorSpeedDto> _speedService
            , IRecipeHandler _recipeHandler
            , IPackageHandler _packageHandler
            , IRaCPackageHandler _racpackageHandler)
        {
            this.EventAggregator = eventAggregator;
            this.subPosService = _subPosService;
            this.machineService = _machineService;
            this.posService = _posService;
            this.speedService = _speedService;
            recipeHandler = _recipeHandler;
            packageHandler = _packageHandler;
            racpackageHandler = _racpackageHandler;
            m_LotOpened = RunTimeData.IsLotOpened();
        }

        #endregion Constructors and Destructors



        #region Public Methods and Operators

        /// <summary>
        /// Write motor speed info to runn time ini file
        /// </summary>
        public void WriteMotorSpeedInfo(string packageName)
        {
            if (String.IsNullOrEmpty(packageName))
            {
                return;
            }

            var speedList = speedService.FindSome("Package Name", packageName);
            foreach (MotorSpeedDto speed in speedList)
            {
                //var stopwatch = System.Diagnostics.Stopwatch.StartNew();
                WriteMotorSpeedInfoForOneMotor(speed);
                //Console.WriteLine("One Speed {0}", stopwatch.ElapsedMilliseconds);
            }
        }

        /// <summary>
        /// Write motor speed info to runn time ini file
        /// </summary>
        public void WriteMotorSpeedInfoForOneMotor(MotorSpeedDto motorSpeed)
        {
            if (motorSpeed == null)
            {
                return;
            }
            //
            Dictionary<string, string> dictMotorSpeed = new Dictionary<string, string> {
                { "Home Acc Rate", motorSpeed.HomeAccRate.ToString() },
                { "Home Dec Rate", motorSpeed.HomeDecRate.ToString() },
                { "Home Start Speed", motorSpeed.HomeStartSpeed.ToString() },
                { "Home Max Speed", motorSpeed.HomeMaxSpeed.ToString() },
                { "Home Percentage", motorSpeed.HomePercentage.ToString() },
            //
                { "Slow Acc Rate", motorSpeed.SlowAccRate.ToString() },
                { "Slow Dec Rate", motorSpeed.SlowDecRate.ToString() },
                { "Slow Start Speed", motorSpeed.SlowStartSpeed.ToString() },
                { "Slow Max Speed", motorSpeed.SlowMaxSpeed.ToString() },
                { "Slow Percentage", motorSpeed.SlowPercentage.ToString() },
                { "Slow Over Velocity", motorSpeed.SlowOverVelocity.ToString() },

                { "Normal Acc Rate", motorSpeed.NormalAccRate.ToString() },
                { "Normal Dec Rate", motorSpeed.NormalDecRate.ToString() },
                { "Normal Start Speed", motorSpeed.NormalStartSpeed.ToString() },
                { "Normal Max Speed", motorSpeed.NormalMaxSpeed.ToString() },
                { "Normal Percentage", motorSpeed.NormalPercentage.ToString() },
                { "Normal Over Velocity", motorSpeed.NormalOverVelocity.ToString() },

                { "Slow Speed Limit Acc Rate", motorSpeed.SlowSpeedLimitAccRate.ToString() },
                { "Slow Speed Limit Dec Rate", motorSpeed.SlowSpeedLimitDecRate.ToString() },
                { "Slow Speed Limit Start Speed", motorSpeed.SlowSpeedLimitStartSpeed.ToString() },
                { "Slow Speed Limit Max Speed", motorSpeed.SlowSpeedLimitMaxSpeed.ToString() },
                { "Slow Speed Limit Percentage", motorSpeed.SlowSpeedLimitPercentage.ToString() },
                { "Slow Speed Limit Over Velocity", motorSpeed.SlowSpeedLimitOverVelocity.ToString() },

                { "Normal Speed Limit Acc Rate", motorSpeed.NormalSpeedLimitAccRate.ToString() },
                { "Normal Speed Limit Dec Rate", motorSpeed.NormalSpeedLimitDecRate.ToString() },
                { "Normal Speed Limit Start Speed", motorSpeed.NormalSpeedLimitStartSpeed.ToString() },
                { "Normal Speed Limit Max Speed", motorSpeed.NormalSpeedLimitMaxSpeed.ToString() },
                { "Normal Speed Limit Percentage", motorSpeed.NormalSpeedLimitPercentage.ToString() },
                { "Normal Speed Limit Over Velocity", motorSpeed.NormalSpeedLimitOverVelocity.ToString() },

                {  "Normal Speed Mode", motorSpeed.NormalSpeedMode ? "Yes" : "No" }
            };

            runtimeIni.IniWriteSection(motorSpeed.MotorName, dictMotorSpeed);
        }

        /// <summary>
        /// recalculated all motor position, and Write to runn time ini file
        /// </summary>
        public void WriteMotorPositionInfo(string packageName)
        {
            if (String.IsNullOrEmpty(packageName))
            {
                return;
            }

            // recalculate all motors position
            SaveCalculatedMotorPosition(packageName, MitLib.Infrastructure.Data.ModdulesDotH.Modules.MODULE_INVALID);
            var posList = posService.FindSome("Package Name", packageName);
            foreach (MotorPositionDto pos in posList)
            {
                WriteMotorPosition(pos);
            }
        }

        /// <summary>
        /// write poistion data for ONE motor to runtime inifile
        /// </summary>
        /// <param name="positionData"></param>
        public void WriteMotorPosition(MotorPositionDto positionData)
        {
            // var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            runtimeIni.IniWriteValue(IniConstData.MOTOR_POS_SECTION_NAME, positionData.PositionName + " Calculated Value", positionData.CalculatedValue.ToString());
            runtimeIni.IniWriteValue(IniConstData.MOTOR_POS_SECTION_NAME, positionData.PositionName + " Offset Value", positionData.OffsetValue.ToString());
            runtimeIni.IniWriteValue(IniConstData.MOTOR_POS_SECTION_NAME, positionData.PositionName + " Speed Cut Off Value", positionData.SpeedCutOffValue.ToString());
            //Console.WriteLine("Ini Write {0}", stopwatch.ElapsedMilliseconds);
        }

        /// <summary>
        /// Write Recipe info to runn time ini file
        /// </summary>
        public void WriteRecipeInfo(string recipeName)
        {
            if (String.IsNullOrEmpty(recipeName))
            {
                return;
            }

            var recipeColumnName = ((ColumnAttribute)Attribute.GetCustomAttribute(typeof(RecipeData).GetProperty("RecipeName"), typeof(ColumnAttribute))).Name;
            var recipe = (RecipeData)recipeHandler.GetRecipe(recipeColumnName, recipeName);

            foreach (var PI in typeof(RecipeData).GetProperties())
            {
                var columnAtt = (ColumnAttribute)Attribute.GetCustomAttribute(PI, typeof(ColumnAttribute));
                var value = PI.GetValue(recipe, null);
                if (columnAtt != null)
                {
                    if(value == null)
                    {
                        var name = PI.PropertyType.FullName;
                        if (name == "System.String")
                        {
                            value = "No";
                        }
                        else
                        {
                            value = 0;
                        }
                    }
                    runtimeIni.IniWriteValue(IniConstData.RECIPE_INFO_SECTION_NAME, columnAtt.Name, value.ToString());
                }
            }

        }

        /// <summary>
        /// Write Package info to runtime ini file
        /// </summary>
        public void WritePackageInfo(string packageName)
        {
            if (String.IsNullOrEmpty(packageName))
            {
                return;
            }

            var packageColumnName = ((ColumnAttribute)Attribute.GetCustomAttribute(typeof(PackageInfo).GetProperty("PackageName"), typeof(ColumnAttribute))).Name;
            var package = (PackageData)packageHandler.GetPackageWithPackageInfo(packageColumnName, packageName);
            var packgeInfo = package.PackageInfo;
            var props = packgeInfo.GetType().GetProperties(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
            var columnProps = props.Where(x => ((ColumnAttribute)Attribute.GetCustomAttribute(x, typeof(ColumnAttribute))) != null);
            foreach (var columnProp in columnProps)
            {
                var colAtt = (ColumnAttribute)Attribute.GetCustomAttribute(columnProp, typeof(ColumnAttribute));
                string colVal = "";
                var colValObj = columnProp.GetValue(packgeInfo, null);
                if (colValObj != null)
                    colVal = colValObj.ToString();

                runtimeIni.IniWriteValue(IniConstData.PKG_INFO_SECTION_NAME, colAtt.Name, colVal);
            }

        }

        /// <summary>
        /// Write Package Data
        /// </summary>
        /// <param name="sectionName"></param>
        /// <param name="data"></param>
        public void WritePackageData(string sectionName, string data)
        {
            runtimeIni.IniWriteValue(IniConstData.PKG_INFO_SECTION_NAME, sectionName, data);
        }

        public void SaveCalculatedMotorPosition(string packageName, MitLib.Infrastructure.Data.ModdulesDotH.Modules moduleId)
        {
            if (String.IsNullOrEmpty(packageName))
            {
                return;
            }

            var packageColumnName = ((ColumnAttribute)Attribute.GetCustomAttribute(typeof(PackageInfo).GetProperty("PackageName"), typeof(ColumnAttribute))).Name;
            var package = (PackageData)packageHandler.GetPackageWithPackageInfo(packageColumnName, packageName);
            if (package == null)
                return;

            List<MotorPositionDto> motorpositionlist = new List<MotorPositionDto>(this.posService.FindSome("Package Name", packageName));

            //benchmarking
            ResetPosToUpdate();

            if (moduleId == ModdulesDotH.Modules.MODULE_INVALID
               || moduleId == ModdulesDotH.Modules.MODULE_GANTRY_TABLE)
            {
                UpdateGantryTablePos(package.PackageInfo, motorpositionlist);
            }

            if (moduleId == ModdulesDotH.Modules.MODULE_INVALID
               || moduleId == ModdulesDotH.Modules.MODULE_CONVEYOR)
            {
                UpdateConveyorPos(package.PackageInfo, motorpositionlist);
            }

            if (moduleId == ModdulesDotH.Modules.MODULE_INVALID
                || moduleId == ModdulesDotH.Modules.MODULE_LOADER
                || moduleId == ModdulesDotH.Modules.MODULE_UNLOADER)
            {
                UpdateLoaderUnloaderSlotPos(package.PackageInfo, motorpositionlist);
            }


            WritePosToDb(packageName);
        }

        public double GetMotorPositionInDB(string csMotorPosition, string csPackageName)
        {
            if (String.IsNullOrEmpty(csPackageName))
            {
                return 0.0;
            }

            double dActualPos = 0.0;
            List<MotorPositionDto> motorPositionList = new List<MotorPositionDto>(this.posService.FindSome("Package Name", csPackageName));
            int index = motorPositionList.FindIndex(x => x.PositionName == csMotorPosition);
            if (index >= 0)
            {
                dActualPos = motorPositionList[index].CalculatedValue + motorPositionList[index].OffsetValue;
            }
            return dActualPos;
        }

        public void UpdateGantryTablePos(PackageInfo pkgInfo, List<MotorPositionDto> motorPositionList)
        {
            double dMechanical_Distance = 0.0;
            double dCalculatedPosition = 0.0;
            double dCenterXOffset = pkgInfo.GantryTableCenterXPosOffset;
            double dCenterYOffset = pkgInfo.GantryTableCenterYPosOffset;
            double dInspectZOffset = pkgInfo.GantryTableInspectZPosOffset;

            //X
            dMechanical_Distance = MachineIni.GetDouble(IniConstData.MECHANICAL_DISTANCE_SECTION_NAME, "Gantry Table Center X Pos", 0.0);
            dCalculatedPosition = dMechanical_Distance + dCenterXOffset;
            UpdatePositionToDatabaseByPackage(motorPositionList, "Gantry Table Center X Pos", dCalculatedPosition);

            //Y
            dMechanical_Distance = MachineIni.GetDouble(IniConstData.MECHANICAL_DISTANCE_SECTION_NAME, "Gantry Table Center Y Pos", 0.0);
            dCalculatedPosition = dMechanical_Distance + dCenterYOffset;
            UpdatePositionToDatabaseByPackage(motorPositionList, "Gantry Table Center Y Pos", dCalculatedPosition);

            //Z
            dMechanical_Distance = MachineIni.GetDouble(IniConstData.MECHANICAL_DISTANCE_SECTION_NAME, "Gantry Table Inspect Z Pos", 0.0);
            dCalculatedPosition = dMechanical_Distance + dInspectZOffset;
            UpdatePositionToDatabaseByPackage(motorPositionList, "Gantry Table Inspect Z Pos", dCalculatedPosition);
        }

        public void UpdateConveyorPos(PackageInfo pkgInfo, List<MotorPositionDto> motorPositionList)
        {
            double dMechanical_Distance = 0.0;
            double dCalculatedPosition  = 0.0;
            double dConveyorOffset = pkgInfo.ConveyorStandbyPosOffset;

            dMechanical_Distance = MachineIni.GetDouble(IniConstData.MECHANICAL_DISTANCE_SECTION_NAME, "Conveyor AWA Standby Pos", 0.0);
            dCalculatedPosition = dMechanical_Distance + dConveyorOffset;
            UpdatePositionToDatabaseByPackage(motorPositionList, "Conveyor AWA Standby Pos", dCalculatedPosition);

            dMechanical_Distance = MachineIni.GetDouble(IniConstData.MECHANICAL_DISTANCE_SECTION_NAME, "Conveyor Support Down Pos", 0.0);
            dCalculatedPosition = dMechanical_Distance + dConveyorOffset;
            UpdatePositionToDatabaseByPackage(motorPositionList, "Conveyor Support Down Pos", dCalculatedPosition);

            dMechanical_Distance = MachineIni.GetDouble(IniConstData.MECHANICAL_DISTANCE_SECTION_NAME, "Conveyor Support Up Pos", 0.0);
            dCalculatedPosition = dMechanical_Distance + dConveyorOffset;
            UpdatePositionToDatabaseByPackage(motorPositionList, "Conveyor Support Up Pos", dCalculatedPosition);
        }

        public void UpdateLoaderUnloaderSlotPos(PackageInfo pkgInfo, List<MotorPositionDto> motorPositionList)
        {
            double dMechanical_Distance = 0.0;
            double dCalculatedPosition = 0.0;
            double existingDbValue = 0.0;

            double dLoading1Offset = pkgInfo.LoaderLoading1Offset;
            double dLoading2Offset = pkgInfo.LoaderLoading2Offset;
            double dUnloadingOffset = pkgInfo.LoaderUnloadingOffset;
            double dULoading1Offset = pkgInfo.UnloaderLoading1Offset;
            double dULoading2Offset = pkgInfo.UnloaderLoading2Offset;
            double dUUnloadingOffset = pkgInfo.UnloaderUnloadingOffset;

            // Loader
            dCalculatedPosition = MachineIni.GetDouble(IniConstData.MECHANICAL_DISTANCE_SECTION_NAME, "Loader Y Front Pos", 0.0);
            UpdatePositionToDatabaseByPackage(motorPositionList, "Loader Y Front Pos", dCalculatedPosition);

            dCalculatedPosition = MachineIni.GetDouble(IniConstData.MECHANICAL_DISTANCE_SECTION_NAME, "Loader Y Back Pos", 0.0);
            UpdatePositionToDatabaseByPackage(motorPositionList, "Loader Y Back Pos", dCalculatedPosition);

            dCalculatedPosition = MachineIni.GetDouble(IniConstData.MECHANICAL_DISTANCE_SECTION_NAME, "Loader Y Standby Pos", 0.0);
            UpdatePositionToDatabaseByPackage(motorPositionList, "Loader Y Standby Pos", dCalculatedPosition);

            dMechanical_Distance = MachineIni.GetDouble(IniConstData.MECHANICAL_DISTANCE_SECTION_NAME, "Loader Z Loading Pos", 0.0);
            UpdatePositionToDatabaseByPackage(motorPositionList, "Loader Z Loading Pos", dMechanical_Distance);

            dCalculatedPosition = dMechanical_Distance + dLoading1Offset;
            existingDbValue = GetPositionFromDatabaseByPackage(motorPositionList, "Loader Z Loading Offset 1 Pos");
            if (existingDbValue == dCalculatedPosition || existingDbValue == 0.0)
            {
                UpdatePositionToDatabaseByPackage(motorPositionList, "Loader Z Loading Offset 1 Pos", dCalculatedPosition);
            }

            dCalculatedPosition = dMechanical_Distance + dLoading2Offset;
            existingDbValue = GetPositionFromDatabaseByPackage(motorPositionList, "Loader Z Loading Offset 2 Pos");
            if (existingDbValue == dCalculatedPosition || existingDbValue == 0.0)
            {
                UpdatePositionToDatabaseByPackage(motorPositionList, "Loader Z Loading Offset 2 Pos", dCalculatedPosition);
            }

            dCalculatedPosition = MachineIni.GetDouble(IniConstData.MECHANICAL_DISTANCE_SECTION_NAME, "Loader Slot Pos", 0.0);
            UpdatePositionToDatabaseByPackage(motorPositionList, "Loader Slot Pos", dCalculatedPosition);

            dMechanical_Distance = MachineIni.GetDouble(IniConstData.MECHANICAL_DISTANCE_SECTION_NAME, "Loader Z Unloading Pos", 0.0);
            UpdatePositionToDatabaseByPackage(motorPositionList, "Loader Z Unloading Pos", dMechanical_Distance);

            dCalculatedPosition = dMechanical_Distance + dUnloadingOffset;
            existingDbValue = GetPositionFromDatabaseByPackage(motorPositionList, "Loader Z Unloading Offset Pos");
            if (existingDbValue == dCalculatedPosition || existingDbValue == 0.0)
            {
                UpdatePositionToDatabaseByPackage(motorPositionList, "Loader Z Unloading Offset Pos", dCalculatedPosition);
            }

            dCalculatedPosition = MachineIni.GetDouble(IniConstData.MECHANICAL_DISTANCE_SECTION_NAME, "Loader Z Standby Pos", 0.0);
            UpdatePositionToDatabaseByPackage(motorPositionList, "Loader Z Standby Pos", dCalculatedPosition);

            // Unloader
            dCalculatedPosition = MachineIni.GetDouble(IniConstData.MECHANICAL_DISTANCE_SECTION_NAME, "Unloader Y Front Pos", 0.0);
            UpdatePositionToDatabaseByPackage(motorPositionList, "Unloader Y Front Pos", dCalculatedPosition);

            dCalculatedPosition = MachineIni.GetDouble(IniConstData.MECHANICAL_DISTANCE_SECTION_NAME, "Unloader Y Back Pos", 0.0);
            UpdatePositionToDatabaseByPackage(motorPositionList, "Unloader Y Back Pos", dCalculatedPosition);

            dCalculatedPosition = MachineIni.GetDouble(IniConstData.MECHANICAL_DISTANCE_SECTION_NAME, "Unloader Y Standby Pos", 0.0);
            UpdatePositionToDatabaseByPackage(motorPositionList, "Unloader Y Standby Pos", dCalculatedPosition);

            dMechanical_Distance = MachineIni.GetDouble(IniConstData.MECHANICAL_DISTANCE_SECTION_NAME, "Unloader Z Loading Pos", 0.0);
            UpdatePositionToDatabaseByPackage(motorPositionList, "Unloader Z Loading Pos", dMechanical_Distance);

            dCalculatedPosition = dMechanical_Distance + dULoading1Offset;
            existingDbValue = GetPositionFromDatabaseByPackage(motorPositionList, "Unloader Z Loading Offset 1 Pos");
            if (existingDbValue == dCalculatedPosition || existingDbValue == 0.0)
            {
                UpdatePositionToDatabaseByPackage(motorPositionList, "Unloader Z Loading Offset 1 Pos", dCalculatedPosition);
            }

            dCalculatedPosition = dMechanical_Distance + dULoading2Offset;
            existingDbValue = GetPositionFromDatabaseByPackage(motorPositionList, "Unloader Z Loading Offset 2 Pos");
            if (existingDbValue == dCalculatedPosition || existingDbValue == 0.0)
            {
                UpdatePositionToDatabaseByPackage(motorPositionList, "Unloader Z Loading Offset 2 Pos", dCalculatedPosition);
            }

            dCalculatedPosition = MachineIni.GetDouble(IniConstData.MECHANICAL_DISTANCE_SECTION_NAME, "Unloader Slot Pos", 0.0);
            UpdatePositionToDatabaseByPackage(motorPositionList, "Unloader Slot Pos", dCalculatedPosition);

            dMechanical_Distance = MachineIni.GetDouble(IniConstData.MECHANICAL_DISTANCE_SECTION_NAME, "Unloader Z Unloading Pos", 0.0);
            UpdatePositionToDatabaseByPackage(motorPositionList, "Unloader Z Unloading Pos", dMechanical_Distance);

            dCalculatedPosition = dMechanical_Distance + dUUnloadingOffset;
            existingDbValue = GetPositionFromDatabaseByPackage(motorPositionList, "Unloader Z Unloading Offset Pos");
            if (existingDbValue == dCalculatedPosition || existingDbValue == 0.0)
            {
                UpdatePositionToDatabaseByPackage(motorPositionList, "Unloader Z Unloading Offset Pos", dCalculatedPosition);
            }

            dCalculatedPosition = MachineIni.GetDouble(IniConstData.MECHANICAL_DISTANCE_SECTION_NAME, "Unloader Z Standby Pos", 0.0);
            UpdatePositionToDatabaseByPackage(motorPositionList, "Unloader Z Standby Pos", dCalculatedPosition);

            UpdateCassetteSlotPos(pkgInfo);
        }

        private double GetPositionFromDatabaseByPackage(List<MotorPositionDto> motorPositionList, string positionName)
        {
            foreach (MotorPositionDto motor in motorPositionList)
            {
                if (motor.PositionName == positionName)
                {
                    return motor.ActualValue;
                }
            }
            return 0.0;
        }


        public void UpdateCassetteSlotPos(PackageInfo pkgInfo)
        {
            double dLoaderElevatorSlotPos = MachineIni.GetDouble(IniConstData.MECHANICAL_DISTANCE_SECTION_NAME, "Loader Slot Pos", 0.0);
            double dUnloaderElevatorSlotPos = MachineIni.GetDouble(IniConstData.MECHANICAL_DISTANCE_SECTION_NAME, "Unloader Slot Pos", 0.0);

            List<MotorPositionDto> motorpositionlist = new List<MotorPositionDto>(this.posService.FindSome("Package Name", pkgInfo.PackageName));
            UpdatePositionToDatabaseByPackage(motorpositionlist, "Loader Slot Pos", dLoaderElevatorSlotPos);
            UpdatePositionToDatabaseByPackage(motorpositionlist, "Unloader Slot Pos", dUnloaderElevatorSlotPos);
        }

        public void UpdateCassetteSlotPosForAllPackage(PackageInfo pkgInfo)
        {
            var cassNameColumnName = ((ColumnAttribute)Attribute.GetCustomAttribute(typeof(PackageInfo)
                                            .GetProperty("CassetteName"), typeof(ColumnAttribute))).Name;
            var somePackages = packageHandler.GetSomePackage(cassNameColumnName, pkgInfo.CassetteName);

            // update all packages
            foreach (var item in somePackages)
            {
                var pkg = (PackageData)item;

                UpdateCassetteSlotPos(pkg.PackageInfo);
            }

        }

        #endregion Public Methods and Operators

        #region Private Method

        /// <summary>
        /// Update Position To Database
        /// </summary>
        /// <param name="iniPosName"></param>
        /// <param name="databasePosName"></param>
        private void UpdatePositionToDatabase(string iniPosName, string databasePosName, List<MotorPositionDto> posList)
        {
            double dMechanical_Distance = MachineIni.GetDouble(IniConstData.MECHANICAL_DISTANCE_SECTION_NAME, iniPosName, 0.0);
            //  posservice.UpdateData(POSITIONNAME, databaseposname, CALCULATEDVALUE, dMechanical_Distance);
            UpdatePositionToDatabaseByPackage(posList, databasePosName, dMechanical_Distance);
        }

        /// <summary>
        /// save motor position data to data base by package
        /// </summary>
        /// <param name="posList"></param>
        /// <param name="posName"></param>
        /// <param name="posData"></param>
        private void UpdatePositionToDatabaseByPackage(List<MotorPositionDto> posList, string posName, double posData)
        {
            //benchmarking
            AddPosToUpdate(posList, posName, posData);
            //
        }

        // to evaluate update all pos with single db connection
        private List<MotorPositionDto> m_posList2Update = new List<MotorPositionDto>();

        private void ResetPosToUpdate()
        {
            if (m_posList2Update != null)
            {
                m_posList2Update.Clear();
            }

        }

        private void AddPosToUpdate(List<MotorPositionDto> posList, string posName, double posData)
        {
            int index = posList.FindIndex(x => x.PositionName == posName);
            if (index >= 0)
            {
                // add to update list is pos exist in database
                posList[index].CalculatedValue = posData;
                m_posList2Update.Add(posList[index]);
            }
        }

       
        private void WritePosToDb(string packageName)
        {
            if (m_posList2Update.Count == 0)
            {
                return;
            }

            // update to db
            posService.UpdateItem(m_posList2Update, POSITIONNAME, "PositionName");
            //
            // publish to runtimeini
            WritePosToRuntimeIni();
        }

        private void WritePosToRuntimeIni()
        {
            // how to get current loaded pkg
            string loadedPkg = ((PackageData)packageHandler.GetPackageData()).Name;

            foreach (MotorPositionDto pos in m_posList2Update)
            {
                if (pos.PackageName == loadedPkg)
                {
                    // only write loaded package data
                    WriteMotorPosition(pos);
                }
                else
                {
                    //
                    int other;
                }
            }
        }

        #endregion Private Method
    }
}
