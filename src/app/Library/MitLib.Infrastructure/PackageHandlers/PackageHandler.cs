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

namespace MitLib.Infrastructure.PackageHandlers
{
    public class PackageHandler<TPackageInfoDto, TPackageData, TPackageInfo> : IPackageHandler
        where TPackageInfoDto : class, new()
        where TPackageData : class, new()
        where TPackageInfo : class, new()
    {
        [Import(typeof(IConnectionStringProvider), AllowRecomposition = true)]
        private IConnectionStringProvider _connectionStringProvider;

        [Import(typeof(IEventAggregator), AllowRecomposition = true)]
        private IEventAggregator _eventAggregator;

        private PackageInfoService<TPackageInfoDto> PackageService;

        private TPackageData PackageData;

        public void Initialize()
        {
            _eventAggregator.GetEvent<PackageLoadFromRecipeRequestEvent>().Subscribe(OnPackageLoadFromRecipeRequestEvent, ThreadOption.PublisherThread);
            PackageService = new PackageInfoService<TPackageInfoDto>(_connectionStringProvider);
            //PackageData = new TPackageData();
        }

        public bool LoadPackage(string packageName)
        {
            TPackageInfoDto packageDto = new TPackageInfoDto();
            var packagelist = PackageService.FindAll();

            packageDto = packagelist.FirstOrDefault(x => (string)x.GetType().GetProperty("PackageName").GetValue(x, null) == packageName);

            if (packageDto == null)
                return false;
            if (PackageData == null)
                PackageData = new TPackageData();

            TPackageInfo packageInfo = (TPackageInfo)PackageData.GetType().GetProperties().First(x => x.PropertyType == typeof(TPackageInfo)).GetValue(PackageData, null);

            DataMapper<TPackageInfoDto, TPackageInfo>.MapValues(packageDto, packageInfo);
            _eventAggregator.GetEvent<PackageLoadedEvent>().Publish(PackageData);
            return true;
        }

        public bool AddPackage(object PackageObj)
        {
            var packageData = PackageObj as TPackageData;

            //PackageInfo
            TPackageInfo packageInfo = (TPackageInfo)packageData.GetType().GetProperties().First(x => x.PropertyType == typeof(TPackageInfo)).GetValue(packageData, null);
            var packageDto = new TPackageInfoDto();
            DataMapper<TPackageInfo, TPackageInfoDto>.MapValues(packageInfo, packageDto);

            int result = PackageService.AddItem(packageDto);
            if (result != 1)
                return false;

            _eventAggregator.GetEvent<PackageDatabaseAddedEvent>().Publish(packageData);
            return true;
        }

        public bool UpdatePackage(object PackageObj)
        {
            var packageData = PackageObj as TPackageData;
            TPackageInfo packageInfo = (TPackageInfo)packageData.GetType().GetProperties().First(x => x.PropertyType == typeof(TPackageInfo)).GetValue(packageData, null);
            var packageName = MethodPool.GetPropertyValue<string>("PackageName", packageInfo);
            var packageDto = new TPackageInfoDto();
            DataMapper<TPackageInfo, TPackageInfoDto>.MapValues(packageInfo, packageDto);

            int result = PackageService.Update(packageDto);

            if (result != 1)
                return false;

            _eventAggregator.GetEvent<PackageDatabaseUpdatedEvent>().Publish(packageData);

            if (GetPackageInfoProperty<string>("PackageName") == packageName) //Reload Package
            {
                LoadPackage(packageName);
            }

            return true;
        }

        public bool RemovePackage(string packageName)
        {
            TPackageInfoDto packageDto = new TPackageInfoDto();
            var packagelist = PackageService.FindAll();

            packageDto = packagelist.FirstOrDefault(x => (string)x.GetType().GetProperty("PackageName").GetValue(x, null) == packageName);

            if (packageDto != null)
            {
                var packageNameProp = packageDto.GetType().GetProperty("PackageName");
                int result = PackageService.Delete(((ColumnAttribute)Attribute.GetCustomAttribute(packageNameProp, typeof(ColumnAttribute))).Name,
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
            var packagelist = PackageService.FindAll();

            TPackageInfoDto packageDto = null;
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

            TPackageData packageData = new TPackageData();
            TPackageInfo packageInfo = (TPackageInfo)packageData.GetType().GetProperties().First(x => x.PropertyType == typeof(TPackageInfo)).GetValue(packageData, null);
            DataMapper<TPackageInfoDto, TPackageInfo>.MapValues(packageDto, packageInfo);
            return packageData;
        }

        public T GetPackageInfoProperty<T>(string propName)
        {
            TPackageInfo packageInfo = (TPackageInfo)PackageData.GetType().GetProperties().First(x => x.PropertyType == typeof(TPackageInfo)).GetValue(PackageData, null);
            return MethodPool.GetPropertyValue<T>(propName, packageInfo);
        }

        public object GetPackageData()
        {
            Type type = this.GetType();
            var prop = this.GetType().GetField("PackageData", BindingFlags.Instance | BindingFlags.NonPublic);
            return prop.GetValue(this);
        }

        public IList<T> GetPackagesData<T>(string columnName)
        {
            var columnDatas = PackageService.GetColumn<T>(columnName);
            return columnDatas;
        }

        public IEnumerable<object> GetAllPackage()
        {
            IList<object> returnlist = new List<object>();
            var packagelist = PackageService.FindAll();
            foreach (var packagedto in packagelist)
            {
                TPackageData packageData = new TPackageData();
                TPackageInfo packageInfo = (TPackageInfo)packageData.GetType().GetProperties().First(x => x.PropertyType == typeof(TPackageInfo)).GetValue(packageData, null);
                DataMapper<TPackageInfoDto, TPackageInfo>.MapValues(packagedto, packageInfo);
                returnlist.Add(packageData);
            }

            return returnlist;
        }

        public IEnumerable<object> GetSomePackage(string columnName, string value)
        {
            IList<object> returnlist = new List<object>();
            var packageList = PackageService.FindSome(columnName, value);

            foreach (var packageDto in packageList)
            {
                TPackageData packageData = new TPackageData();
                TPackageInfo packageInfo = (TPackageInfo)packageData.GetType().GetProperties().First(x => x.PropertyType == typeof(TPackageInfo)).GetValue(packageData, null);
                DataMapper<TPackageInfoDto, TPackageInfo>.MapValues(packageDto, packageInfo);
                returnlist.Add(packageData);
            }

            return returnlist;

        }

        private void OnPackageLoadFromRecipeRequestEvent(string packageName)
        {
            LoadPackage(packageName);
        }
    }

    public class PackageHandlerBase : IPackageHandler //Sample Basic Class To Be Created //To make MEF Catalog detect Handler(Not working for open generic type)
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