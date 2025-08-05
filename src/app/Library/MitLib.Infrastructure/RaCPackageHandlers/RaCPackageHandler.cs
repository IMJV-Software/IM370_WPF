using Microsoft.Practices.Prism.Events;
using MitLib.Infrastructure.Data;
using MitLib.Infrastructure.Events;
using MitLib.Infrastructure.Interfaces;
using MitLib.Infrastructure.Services;
using MitLib.Utility;
using MitLib.Utility.Mapper;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Reflection;

namespace MitLib.Infrastructure.RaCPackageHandlers
{
    public class RaCPackageHandler<TRaCPackageInfoDto, TRaCPackageData, TRaCPackageInfo> : IRaCPackageHandler
        where TRaCPackageInfoDto : class, new()
        where TRaCPackageData : class, new()
        where TRaCPackageInfo : class, new()
    {
        [Import(typeof(IConnectionStringProvider), AllowRecomposition = true)]
        private IConnectionStringProvider _connectionStringProvider;

        [Import(typeof(IEventAggregator), AllowRecomposition = true)]
        private IEventAggregator _eventAggregator;

        private ReelAutoChangerService <TRaCPackageInfoDto> RaCPackageService;

        private TRaCPackageData RaCPackageData;

        public void Initialize()
        {
            _eventAggregator.GetEvent<PackageLoadFromRecipeRequestEvent>().Subscribe(OnPackageLoadFromRecipeRequestEvent, ThreadOption.PublisherThread);
            RaCPackageService = new ReelAutoChangerService<TRaCPackageInfoDto>(_connectionStringProvider);
            //PackageData = new TPackageData();
        }

        public bool LoadPackage(string packageName)
        {
            TRaCPackageInfoDto packageDto = new TRaCPackageInfoDto();
            var packagelist = RaCPackageService.FindAll();

            packageDto = packagelist.FirstOrDefault(x => (string)x.GetType().GetProperty("PackageName").GetValue(x, null) == packageName);

            if (packageDto == null)
                return false;
            if (RaCPackageData == null)
                RaCPackageData = new TRaCPackageData();

            TRaCPackageInfo packageInfo = (TRaCPackageInfo)RaCPackageData.GetType().GetProperties().First(x => x.PropertyType == typeof(TRaCPackageInfo)).GetValue(RaCPackageData, null);

            DataMapper<TRaCPackageInfoDto, TRaCPackageInfo>.MapValues(packageDto, packageInfo);

            // No need send event as it was handled by Packageinfo
            //_eventAggregator.GetEvent<PackageLoadedEvent>().Publish(RaCPackageData);
            return true;
        }

        public bool AddPackage(object PackageObj)
        {
            var packageData = PackageObj as TRaCPackageData;

            //PackageInfo
            TRaCPackageInfo packageInfo = (TRaCPackageInfo)packageData.GetType().GetProperties().First(x => x.PropertyType == typeof(TRaCPackageInfo)).GetValue(packageData, null);
            var packageDto = new TRaCPackageInfoDto();
            DataMapper<TRaCPackageInfo, TRaCPackageInfoDto>.MapValues(packageInfo, packageDto);

            int result = RaCPackageService.AddItem(packageDto);
            if (result != 1)
                return false;

            // No need send event as it was handled by Packageinfo
            //_eventAggregator.GetEvent<PackageDatabaseAddedEvent>().Publish(packageData);
            return true;
        }

        public bool UpdatePackage(object PackageObj)
        {
            var packageData = PackageObj as TRaCPackageData;
            TRaCPackageInfo packageInfo = (TRaCPackageInfo)packageData.GetType().GetProperties().First(x => x.PropertyType == typeof(TRaCPackageInfo)).GetValue(packageData, null);
            var packageName = MethodPool.GetPropertyValue<string>("PackageName", packageInfo);
            var packageDto = new TRaCPackageInfoDto();
            DataMapper<TRaCPackageInfo, TRaCPackageInfoDto>.MapValues(packageInfo, packageDto);

            int result = RaCPackageService.Update(packageDto);

            if (result != 1)
                return false;

            // No need send event as it was handled by Packageinfo
            // _eventAggregator.GetEvent<PackageDatabaseUpdatedEvent>().Publish(packageData);

            if (GetPackageInfoProperty<string>("PackageName") == packageName) //Reload Package
            {
                LoadPackage(packageName);
            }

            return true;
        }

        public bool RemovePackage(string packageName)
        {
            TRaCPackageInfoDto packageDto = new TRaCPackageInfoDto();
            var packagelist = RaCPackageService.FindAll();

            packageDto = packagelist.FirstOrDefault(x => (string)x.GetType().GetProperty("PackageName").GetValue(x, null) == packageName);

            if (packageDto != null)
            {
                var packageNameProp = packageDto.GetType().GetProperty("PackageName");
                int result = RaCPackageService.Delete(((ColumnAttribute)Attribute.GetCustomAttribute(packageNameProp, typeof(ColumnAttribute))).Name,
                    packageNameProp.GetValue(packageDto, null).ToString());

                if (result != 1)
                    return false;
            }

            // Yik : RMS process using this routine to create recipe.zip. 
            // triggering this event will delete all the package list on the ui view
            //_eventAggregator.GetEvent<PackageDatabaseDeletedEvent>().Publish(packageName);

            return true;
        }

        public object GetPackageWithPackageInfo(string columnName, string value)
        {
            var packagelist = RaCPackageService.FindAll();

            TRaCPackageInfoDto packageDto = null;
            foreach (var package in packagelist)
            {
                var props = package.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public);
                foreach (var prop in props)
                {
                    var columnAtt = (ColumnAttribute)Attribute.GetCustomAttribute(prop, typeof(ColumnAttribute));
                    if (columnAtt == null)
                        continue;
                    string colValue = null;
                    if (columnAtt.Name == columnName)
                        colValue = prop.GetValue(package, null).ToString();

                    if (colValue == value)
                        packageDto = package;
                }

                if (packageDto != null)
                    break;
            }

            //TPackageInfoDto packageDto = packagelist.FirstOrDefault(x => x.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public)
            //.First(y => columnAtt.Name == columnName)
            //.GetValue(x, null).ToString() == value);

            if (packageDto == null)
                return null;

            TRaCPackageData packageData = new TRaCPackageData();
            TRaCPackageInfo packageInfo = (TRaCPackageInfo)packageData.GetType().GetProperties().First(x => x.PropertyType == typeof(TRaCPackageInfo)).GetValue(packageData, null);
            DataMapper<TRaCPackageInfoDto, TRaCPackageInfo>.MapValues(packageDto, packageInfo);
            return packageData;
        }

        public T GetPackageInfoProperty<T>(string propName)
        {
            TRaCPackageInfo packageInfo = (TRaCPackageInfo)RaCPackageData.GetType().GetProperties().First(x => x.PropertyType == typeof(TRaCPackageInfo)).GetValue(RaCPackageData, null);
            return MethodPool.GetPropertyValue<T>(propName, packageInfo);
        }

        public object GetPackageData()
        {
            Type type = this.GetType();
            var prop = this.GetType().GetField("RaCPackageData", BindingFlags.Instance | BindingFlags.NonPublic);
            return prop.GetValue(this);
        }

        public IList<T> GetPackagesData<T>(string columnName)
        {
            var columnDatas = RaCPackageService.GetColumn<T>(columnName);
            return columnDatas;
        }

        public IEnumerable<object> GetAllPackage()
        {
            IList<object> returnlist = new List<object>();
            var packagelist = RaCPackageService.FindAll();
            foreach (var packagedto in packagelist)
            {
                TRaCPackageData packageData = new TRaCPackageData();
                TRaCPackageInfo packageInfo = (TRaCPackageInfo)packageData.GetType().GetProperties().First(x => x.PropertyType == typeof(TRaCPackageInfo)).GetValue(packageData, null);
                DataMapper<TRaCPackageInfoDto, TRaCPackageInfo>.MapValues(packagedto, packageInfo);
                returnlist.Add(packageData);
            }

            return returnlist;
        }

        public IEnumerable<object> GetSomePackage(string columnName, string value)
        {
            IList<object> returnlist = new List<object>();
            var packageList = RaCPackageService.FindSome(columnName, value);

            foreach (var packageDto in packageList)
            {
                TRaCPackageData packageData = new TRaCPackageData();
                TRaCPackageInfo packageInfo = (TRaCPackageInfo)packageData.GetType().GetProperties().First(x => x.PropertyType == typeof(TRaCPackageInfo)).GetValue(packageData, null);
                DataMapper<TRaCPackageInfoDto, TRaCPackageInfo>.MapValues(packageDto, packageInfo);
                returnlist.Add(packageData);
            }

            return returnlist;

        }

        private void OnPackageLoadFromRecipeRequestEvent(string packageName)
        {
            LoadPackage(packageName);
        }
    }

    public class RaCPackageHandlerBase : IRaCPackageHandler //Sample Basic Class To Be Created //To make MEF Catalog detect Handler(Not working for open generic type)
    {
        public bool AddPackage(object PackageObj)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<object> GetAllPackage()
        {
            throw new NotImplementedException();
        }

        public IEnumerable<object> GetSomePackage(string columnName, string value)
        {
            throw new NotImplementedException();
        }

        public object GetPackageWithPackageInfo(string columnName, string value)
        {
            throw new NotImplementedException();
        }

        public object GetPackageData()
        {
            throw new NotImplementedException();
        }

        public T GetPackageInfoProperty<T>(string propName)
        {
            throw new NotImplementedException();
        }

        public IList<T> GetPackagesData<T>(string columnName)
        {
            throw new NotImplementedException();
        }

        public void Initialize()
        {
            throw new NotImplementedException();
        }

        public bool LoadPackage(string packageName)
        {
            throw new NotImplementedException();
        }

        public bool RemovePackage(string packageName)
        {
            throw new NotImplementedException();
        }

        public bool UpdatePackage(object PackageObj)
        {
            throw new NotImplementedException();
        }
    }
}