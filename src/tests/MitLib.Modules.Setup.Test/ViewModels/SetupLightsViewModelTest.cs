// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SetupLightsViewModelTest.cs" company="">
// </copyright>
// <summary>
//   The setup lights view model test.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Modules.Setup.Test.ViewModels
{
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.Logging;
    using MitLib.Modules.Setup.ViewModels;
    using NMock;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>
    ///     The setup lights view model test.
    /// </summary>
    [TestClass]
    public class SetupLightsViewModelTest
    {
        #region Fields

        /// <summary>
        ///     The _factory.
        /// </summary>
        private readonly MockFactory factory = new MockFactory();

        /// <summary>
        ///     The _list.
        /// </summary>
        private List<LightConfigDto> list;

        /// <summary>
        ///     The _mock service.
        /// </summary>
        private Mock<IMachineDataService<LightConfigDto>> mockService;

        /// <summary>
        ///     The _service.
        /// </summary>
        private MockService service;

        /// <summary>
        ///     The _vm.
        /// </summary>
        private SetupLightsViewModel vm;

        #endregion Fields

        #region Public Methods and Operators

        /// <summary>
        ///     The retrieve list.
        /// </summary>
        [TestMethod]
        public void RetrieveList()
        {
            Assert.AreNotSame(this.list, this.vm.TowerLightConfigList);
            Assert.AreEqual(this.list.Count, this.vm.TowerLightConfigList.Count);
        }

        /// <summary>
        ///     The save changes.
        /// </summary>
        [TestMethod]
        public void SaveChanges()
        {
            var viewModelList = this.vm.TowerLightConfigList;
            var item = this.service.Find(viewModelList[0].ID);
            Assert.AreEqual(item.RedLight, viewModelList[0].RedLight);
            viewModelList[0].RedLight = SignalMode.OnOff;
            Assert.AreNotEqual(item, viewModelList[0].RedLight);
            //this.vm.SaveConfig();

            var item2 = this.service.Find(viewModelList[0].ID);
            Assert.AreEqual(SignalMode.OnOff, item2.RedLight);
        }

        /// <summary>
        ///     The save delegate command.
        /// </summary>
        [TestMethod]
        public void SaveDelegateCommand()
        {
            var cmd = this.vm.SaveTowerLightCommand;

            var viewModelList = this.vm.TowerLightConfigList;
            var item = this.service.Find(viewModelList[0].ID);
            Assert.AreEqual(item.RedLight, viewModelList[0].RedLight);
            viewModelList[0].RedLight = SignalMode.OnOff;
            Assert.AreNotEqual(item, viewModelList[0].RedLight);

            cmd.Execute(viewModelList);

            var item2 = this.service.Find(viewModelList[0].ID);
            Assert.AreEqual(SignalMode.OnOff, item2.RedLight);
        }

        /// <summary>
        ///     The setup.
        /// </summary>
        [TestInitialize]
        public void Setup()
        {
            this.list = new List<LightConfigDto>
                            {
                                CreateLightConfig(
                                    1,
                                    @"MC_BEGIN",
                                    SignalMode.Off,
                                    SignalMode.Off),
                                CreateLightConfig(
                                    2,
                                    @"MC_INITIALIZING",
                                    SignalMode.Off,
                                    SignalMode.Off)
                            };
            this.service = new MockService(this.list);
            //   this.vm = new SetupLightsViewModel(this.service);
            //   this.mockService = this.factory.CreateMock<IMachineDataService<LightConfigDto>>();
        }

        #endregion Public Methods and Operators

        #region Methods

        /// <summary>
        ///     The create light config.
        /// </summary>
        /// <param name="id">
        ///     The id.
        /// </param>
        /// <param name="machineStatus">
        ///     The machine status.
        /// </param>
        /// <param name="redLight">
        ///     The red light.
        /// </param>
        /// <param name="greenLight">
        ///     The green light.
        /// </param>
        /// <returns>
        ///     The <see cref="LightConfigDto" />.
        /// </returns>
        private static LightConfigDto CreateLightConfig(
            int id,
            string machineStatus,
            SignalMode redLight,
            SignalMode greenLight)
        {
            var item = new LightConfigDto
            {
                ID = id,
                MachineStatus = machineStatus,
                GreenLight = greenLight,
                RedLight = redLight
            };
            return item;
        }

        #endregion Methods
    }

    /// <summary>
    ///     The mock service.
    /// </summary>
    internal class MockService : IMachineDataService<LightConfigDto>
    {
        #region Fields

        /// <summary>
        ///     The _db.
        /// </summary>
        private readonly Dictionary<long, LightConfigDto> db;

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        ///     Initializes a new instance of the <see cref="MockService" /> class.
        /// </summary>
        /// <param name="list">
        ///     The list.
        /// </param>
        public MockService(IEnumerable<LightConfigDto> list)
        {
            this.db = new Dictionary<long, LightConfigDto>();
            foreach (var item in list)
            {
                this.db.Add(item.ID, item);
            }
        }

        #endregion Constructors and Destructors

        #region Public Methods and Operators

        /// <summary>
        ///     The find.
        /// </summary>
        /// <param name="id">
        ///     The id.
        /// </param>
        /// <returns>
        ///     The <see cref="LightConfigDto" />.
        /// </returns>
        public LightConfigDto Find(object id)
        {
            var item = this.db[(long)id];
            return item;
        }

        /// <summary>
        ///     The find all.
        /// </summary>
        /// <returns>
        ///     The <see>
        ///         <cref>List</cref>
        ///     </see>
        ///     .
        /// </returns>
        public IList<LightConfigDto> FindSome(string param, string str, string orderByColumn = "")
        {
            return this.db.Values.Select(item => new LightConfigDto(item)).ToList();
        }

        /// <summary>
        ///     The find all.
        /// </summary>
        /// <returns>
        ///     The <see>
        ///         <cref>List</cref>
        ///     </see>
        ///     .
        /// </returns>
        public IList<LightConfigDto> FindAll(string orderByColumn = "")
        {
            return this.db.Values.Select(item => new LightConfigDto(item)).ToList();
        }

        /// <summary>
        ///     The update.
        /// </summary>
        /// <param name="item">
        ///     The item.
        /// </param>
        /// <returns>
        ///     The <see cref="int" />.
        /// </returns>
        public int Update(LightConfigDto item)
        {
            if (this.db.ContainsKey(item.ID))
            {
                this.db[item.ID] = new LightConfigDto(item);
                return 1;
            }

            this.Log().DebugFormat("Updating not found: {0}", item.ID);
            return 0;
        }

        /// <summary>
        /// Delete data from data base
        /// </summary>
        /// <param name="param"></param>
        /// <param name="str"></param>
        /// <returns></returns>
        public int Delete(string param, string str)
        {
            return 0;
        }

        public int Add(string param, string str)
        {
            return 0;
        }

        public int AddItem(LightConfigDto item)
        {
            return 0;
        }

        public int UpdateItem(LightConfigDto item, string param, string str)
        {
            return 0;
        }

        public List<ColumnInfo> GetColumnData(LightConfigDto item)// dummy data
        {
            List<ColumnInfo> collist = new List<ColumnInfo>();

            return collist;
        }

        /// <summary>
        /// Update one column data only
        /// </summary>
        /// <param name="param"></param>
        /// <param name="str"></param>
        /// <returns></returns>
        public int UpdateData(string Priaram, object Privalue, string param, object obj)
        {
            return 0;
        }

        public int UpdateItem(List<LightConfigDto> item, string param, string str)
        {
            return 0;
        }

        public IList<object> FindColumn(string columnName)
        {
            return null;
        }

        #endregion Public Methods and Operators

        public List<Tres> GetColumn<Tres>(string columnName)
        {
            throw new NotImplementedException();
        }

        public void Initialize(IConnectionStringProvider connectionStringProvider)
        {
            throw new NotImplementedException();
        }
    }
}