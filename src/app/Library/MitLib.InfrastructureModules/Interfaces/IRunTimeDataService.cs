using MitLib.Infrastructure.Data;
using MitLib.Infrastructure.PackageDatas;

namespace MitLib.InfrastructureModules.Interfaces
{
    /// <summary>
    /// The Jobs service Interface
    /// </summary>
    public interface IRunTimeDataService
    {
        /// <summary>
        /// write motor speed to runtime ini file.
        /// </summary>
        /// <param name="packagename"></param>
        void WriteMotorSpeedInfo(string packagename);

        /// <summary>
        /// Write Motor Speed Info For One Motor
        /// </summary>
        /// <param name="motorspeed"></param>
        void WriteMotorSpeedInfoForOneMotor(MotorSpeedDto motorspeed);

        /// <summary>
        /// write motor position to runtime ini file
        /// </summary>
        /// <param name="packagename"></param>
        void WriteMotorPositionInfo(string packagename);

        /// <summary>
        /// write recipe data to runtime ini file
        /// </summary>
        /// <param name="recipename"></param>
        void WriteRecipeInfo(string recipename);

        /// <summary>
        /// write package info data to runtime ini file
        /// </summary>
        /// <param name="packagename"></param>
        void WritePackageInfo(string packagename);

        /// <summary>
        /// WritePackageData
        /// </summary>
        /// <param name="sectionname"></param>
        /// <param name="data"></param>
        void WritePackageData(string sectionname, string data);

        /// <summary>
        /// write package data to runtime ini file
        /// </summary>
        ///
        void WriteMotorPosition(MotorPositionDto positiondata);

        void SaveCalculatedMotorPosition(string packagename, MitLib.Infrastructure.Data.ModdulesDotH.Modules Modules);
    }
}