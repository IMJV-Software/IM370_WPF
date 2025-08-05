// --------------------------------------------------------------------------------------------------------------------
// <copyright file="GUILogDat.cs" company="MIT">
//
// </copyright>
// <summary>
//   The GUILogDat
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Models
{
    using MitLib.Infrastructure.IniFile;
    using MitLib.Utility.IniFiles;
    using System;
    using MitLib.Infrastructure.Logging;
    using MitLib.Infrastructure.PackageDatas;
    using System.Reflection;
    using System.Collections.Generic;
    using MitLib.Infrastructure.RecipeDatas;
    using MitLib.Infrastructure.Data;

    /// <summary>
    /// GUILogData
    /// </summary>
    public class GUILogData
    {
        #region Private Field

        private string _title = "";
        private string _subtitle= "";

        #endregion Private Field

        #region Constructors and Destructor

        public GUILogData(string title,string subtitle)
        {
            _title = title;
            _subtitle = subtitle;
        }

        #endregion Constructors and Destructor
        /// <summary>
        /// LogData
        /// </summary>
        /// <param name="fieldname"></param>
        /// <param name="olddata"></param>
        /// <param name="newdata"></param>
        public object UpdateFieldData(string subtitlevalue,string fieldname, object olddata, object newdata)
        {
            Type t = olddata.GetType();
            bool bchanged = false;
            if (t.Equals(typeof(int))) bchanged = ((int)olddata != (int)newdata);
            else if (t.Equals(typeof(long))) bchanged = ((long)olddata != (long)newdata);
            else if (t.Equals(typeof(short))) bchanged = ((short)olddata != (short)newdata);
            else if (t.Equals(typeof(string))) bchanged = ((string)olddata != (string)newdata);
            else if (t.Equals(typeof(double))) bchanged = ((double)olddata != (double)newdata);

            if (bchanged)
            {
                string msg = String.Format("{0}: {1}: {2}, Field Name: {3}, Original Value: {4}, New Value: {5}.", _title, _subtitle, subtitlevalue, fieldname, olddata, newdata);

                this.Log().InfoFormat(msg);
                //this.Log().InfoFormat("Saving Process Parameters: Package Name: {0}, Field Name: {1}, Original Value: {2}, New Value: {3}", selectedPackage.PackageInfo.PackageName, fieldname, olddata, newdata);
            }
            olddata = newdata;
            return olddata;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="DataB4"></param>
        /// <param name="DataAfter"></param>
        public void LogDifferences(object DataB4, object DataAfter)
        {
            if ((DataB4 == null) || (DataAfter == null))
            {
                return;
            }
            string subtilevalue = "";

            Type t = DataB4.GetType();
            Type t1 = DataAfter.GetType();

            if (!t.Equals(t1))
            {
                return;
            }

            if (t.Equals(typeof(PackageInfo)))
            {
                var pkg = DataB4 as PackageInfo;
                subtilevalue = pkg.PackageName;
            }
            else if (t.Equals(typeof(RecipeData)))
            {
                var recipe = DataB4 as RecipeData;
                subtilevalue = recipe.RecipeName;
            }
            else if (t.Equals(typeof(ClusterWaferDto)))
            {
                var cluster = DataB4 as ClusterWaferDto;
                subtilevalue = cluster.PackageName;
            }
            else if (t.Equals(typeof(ToolLifeDto)))
            {
                var toollife = DataB4 as ToolLifeDto;
                subtilevalue = toollife.ModuleName;
            }
            else if (t.Equals(typeof(LightConfigDto)))
            {
                var lightcfg = DataB4 as LightConfigDto;
                subtilevalue = lightcfg.MachineStatus;
            }
            else if (t.Equals(typeof(SubSecurityLevelDto)))
            {
                var subsec= DataB4 as SubSecurityLevelDto;
                subtilevalue = subsec.SubPageName;
            }
            else if (t.Equals(typeof(SecurityLevelDto)))
            {
                var security = DataB4 as SecurityLevelDto;
                subtilevalue = security.PageName;
            }
            else
            {
                return;
            }
            foreach (PropertyInfo property in DataB4.GetType().GetProperties())
            {
                object value1 = property.GetValue(DataB4, null);
                object value2 = property.GetValue(DataAfter, null);
                if (!value1.Equals(value2))
                {
                    string msg = String.Format("{0}: {1}: {2}, Field Name: {3}, Original Value: {4}, New Value: {5}.", _title, _subtitle, subtilevalue, property.Name, value1, value2);

                    this.Log().InfoFormat(msg);
                }
            }

        }
    
        public void LogInfoData(string msg)
        {
            this.Log().InfoFormat(msg);
        }
    }
}