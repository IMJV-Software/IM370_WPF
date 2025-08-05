namespace MitLib.Modules.PackagePage
{
    using Microsoft.Practices.Prism.Events;
    using Microsoft.Practices.Prism.Modularity;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.Initialization;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.PackageDatas;
    using MitLib.Infrastructure.PackageHandlers;
    using MitLib.Infrastructure.RaCPackageDatas;
    using MitLib.Infrastructure.RaCPackageHandlers;
    using MitLib.Infrastructure.Views;
    using MitLib.InfrastructureModules.Events;
    using MitLib.Modules.PackagePage.Views;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Linq;
    using System.Windows.Input;
    using MitLib.Infrastructure.Models;

    [CustomModuleExport(typeof(PackagePageModule), ModuleNameEnum.InfraModuleNames)]
    public class PackagePageModule : IModule
    {
        #region Private Field
        
        /// <summary>
        /// clusterwaferervice
        /// </summary>
        private readonly IMachineDataService<ClusterWaferDto> clusterwaferervice;

        /// <summary>
        /// Motor position service
        /// </summary>
        private readonly IMachineDataService<MotorPositionDto> posservice;

        /// <summary>
        /// Motor speed service
        /// </summary>
        private readonly IMachineDataService<MotorSpeedDto> speedservice;

        /// <summary>
        /// Package Handler
        /// </summary>
        private readonly IPackageHandler packageHandler;

        /// <summary>
        /// RaCPackage Handler
        /// </summary>
        private readonly IRaCPackageHandler racpackageHandler;

        /// <summary>
        ///     Gets or sets the event aggregator.
        /// </summary>
        private IEventAggregator eventAggregator { get; set; }

        #endregion Private Field

        #region Constructors and Destructors

        /// <summary>
        /// The package[e Page service
        /// </summary>
        /// <param name="eventAggregator"></param>
        /// <param name="?"></param>
        [ImportingConstructor]
        public PackagePageModule(IEventAggregator _eventAggregator, IMachineDataService<MotorPositionDto> _posservice, IMachineDataService<MotorSpeedDto> _speedservice
            , IPackageHandler _packageHandler, IRaCPackageHandler _racpackageHandler,IMachineDataService<ClusterWaferDto> _clusterwaferervice)
        {
            packageHandler = _packageHandler;
            racpackageHandler = _racpackageHandler;
            this.posservice = _posservice;
            this.speedservice = _speedservice;
            this.clusterwaferervice = _clusterwaferervice;

            this.eventAggregator = _eventAggregator;
            this.eventAggregator.GetEvent<PackageAddEvent>().Subscribe(this.OnPackageAdd, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<PackageCopyEvent>().Subscribe(this.OnPackageCopy, ThreadOption.UIThread);
        }

        #endregion Constructors and Destructors

        #region Public Methods and Operators

        public void Initialize()
        {
        }

        public void AddPackage(string PackageName, string sourcePackageName,bool bAddPackage = true)
        {
            string msg = "";

            if (PackageName == String.Empty)
            {
                msg = String.Format("Empty Package Name. Please kindly key in new package name!");
                MessageBoxView messagebox = new MessageBoxView(msg);
                messagebox.ShowDialog();
                return;
            }

            var packagecolumnname = ((ColumnAttribute)Attribute.GetCustomAttribute(typeof(PackageInfo).GetProperty("PackageName"), typeof(ColumnAttribute))).Name;

            var package = packageHandler.GetPackageWithPackageInfo(packagecolumnname, PackageName);
            if (package != null)
            {
                msg = string.Format("{0} has already existed. Please kindly key in new package name!", PackageName);
                MessageBoxView messagebox = new MessageBoxView(msg);
                messagebox.ShowDialog();
                return;
            }

            Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;

            // add new package
            PackageData packagedata = new PackageData();
            var sourcePackage = (PackageData)packageHandler.GetPackageWithPackageInfo(packagecolumnname, sourcePackageName);
            packagedata = sourcePackage;
            packagedata.PackageInfo.PackageName = PackageName;
            if (!packageHandler.AddPackage(packagedata))
            {
                msg = string.Format(" Fail to add new recipe {0}!", PackageName);
                MessageBoxView messagebox = new MessageBoxView(msg);
                messagebox.ShowDialog();
                Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
                return;
            }

            AddMotorPosition(PackageName, sourcePackageName);
            AddMotorSpeed(PackageName, sourcePackageName);
            AddClusterData(PackageName, sourcePackageName, bAddPackage);
           
            eventAggregator.GetEvent<PackageCollectionUpdateEvent>().Publish("");
            Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
        }

        public void AddClusterData(string newpackagename, string copypackagename, bool bAddPackage = true)
        {
            if (bAddPackage)
            {
                return;
            }
            if (!RunTimeData.IsClusterWaferEnable())
            {
                return;
            }
            if (String.IsNullOrEmpty(newpackagename))
            {
                return;
            }
            if (String.IsNullOrEmpty(copypackagename))
            {
                return;
            }
            string msg = "";
            IList<ClusterWaferDto> clusterwaferList = clusterwaferervice.FindSome("Package Name", copypackagename);
            foreach (ClusterWaferDto clusterwafer in clusterwaferList)
            {
                clusterwafer.PackageName = newpackagename;
                int ret = clusterwaferervice.AddItem(clusterwafer);
                if (ret == 0)
                {
                    msg = string.Format(" Fail to add  Cluster Wafer Data for new package {0}!", newpackagename);
                    MessageBoxView messagebox = new MessageBoxView(msg);
                    messagebox.ShowDialog();
                    return;
                }
            }
        }
        /// <summary>
        /// Get package name list from database
        /// </summary>
        /// <returns></returns>
        public List<string> GetPackageList()
        {
            List<string> pkglist = new List<string>();
            var packages = packageHandler.GetAllPackage();
            foreach (PackageData package in packages)
            {
                pkglist.Add(package.Name);
            }

            //IList<PackageInfoDto> pList = service.FindAll();
            //foreach (PackageInfoDto pgk in pList)
            //{
            //    pkglist.Add(pgk.PackageName);
            //}
            return pkglist;
        }

        /// <summary>
        /// Add motor position for new package
        /// </summary>
        /// <param name="newpackagename"></param>
        /// <param name="copypackagename"></param>
        public void AddMotorPosition(string newpackagename, string copypackagename)
        {
            string msg = "";
            if (String.IsNullOrEmpty(newpackagename)
                || String.IsNullOrEmpty(copypackagename))
            {
                return;
            }

            List<MotorPositionDto> newpositionlist = new List<MotorPositionDto>();
            IList<MotorPositionDto> pList = posservice.FindSome("Package Name", copypackagename);
            foreach (MotorPositionDto pos in pList)
            {
                pos.PackageName = newpackagename;
                int ret = posservice.AddItem(pos);
                if (ret == 0)
                {
                    msg = String.Format(" Fail to add position for new package {0}!", newpackagename);
                    MessageBoxView messagebox = new MessageBoxView(msg);
                    messagebox.ShowDialog();
                    return;
                }
            }
        }

        /// <summary>
        /// Add motor speed for nedd package
        /// </summary>
        /// <param name="newpackagename"></param>
        /// <param name="copypackagename"></param>
        public void AddMotorSpeed(string newpackagename, string copypackagename)
        {
            if (String.IsNullOrEmpty(newpackagename)
                || String.IsNullOrEmpty(copypackagename))
            {
                return;
            }

            string msg = "";
            List<MotorSpeedDto> newspeedlist = new List<MotorSpeedDto>();
            IList<MotorSpeedDto> sList = speedservice.FindSome("Package Name", copypackagename);
            foreach (MotorSpeedDto speed in sList)
            {
                speed.PackageName = newpackagename;
                int ret = speedservice.AddItem(speed);
                if (ret == 0)
                {
                    msg = String.Format(" Fail to add  motor speed for new package {0}!", newpackagename);
                    MessageBoxView messagebox = new MessageBoxView(msg);
                    messagebox.ShowDialog();
                    return;
                }
                //  speed.NormalSpeedLimitPercentage = 1;
                //  ret = speedservice.UpdateItem(speed, "Motor Name", "MotorName");
            }
        }

        public void OnPackageAdd(string package)
        {
            PackagePageView packagepage = new PackagePageView();
            if (packagepage.ShowDialog() == false)
            {
                return;
            }
            //
            AddPackage(packagepage.PackageName, "Default");
        }

        /// <summary>
        /// The Package Copy in
        /// </summary>
        /// <param name="recipe"></param>
        public void OnPackageCopy(string package)
        {
            string msg = "";

            CopyPackagePageView copypackagepage = new CopyPackagePageView();
            copypackagepage.PackageList = GetPackageList();
            copypackagepage.CopyPackageName = copypackagepage.PackageList[0];
            if (copypackagepage.ShowDialog() == false)
            {
                return;
            }

            if (copypackagepage.CopyPackageName == String.Empty)
            {
                // show error
                msg = String.Format("Empty copy Package Name. Please kindly select copy package name!");
                MessageBoxView messagebox = new MessageBoxView(msg);
                messagebox.ShowDialog();
                return;
            }
            //
            AddPackage(copypackagepage.PackageName, copypackagepage.CopyPackageName, false);
        }

        #endregion Public Methods and Operators
    }
}