// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DataAdapterTest.cs" company="">
//
// </copyright>
// <summary>
//   Summary description for DataAdapterTest
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Infrastructure.Test.Data
{
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using MitLib.Infrastructure.Data;
    using System.Collections.Generic;
    using System.Data.OleDb;

    /// <summary>
    ///     Summary description for DataAdapterTest
    /// </summary>
    [TestClass]
    public class DataAdapterTest
    {
        #region Fields

        /// <summary>
        ///     The _da.
        /// </summary>
        private DatabaseAdapter<TestConfig> da;

        /// <summary>
        ///     The _list.
        /// </summary>
        private Dictionary<string, object> list;

        #endregion Fields

        #region Public Methods and Operators

        /// <summary>
        ///     The adapt from data record.
        /// </summary>
        [TestMethod]
        public void AdaptFromDataRecord()
        {
            TestConfig tc = this.da.GetItem(new DataRecordAdapter(this.list));
            Assert.AreEqual("MC_BEGIN", tc.MachineStatus);
            Assert.AreEqual(100, tc.LightOnTime);
            Assert.AreEqual(SignalMode.On, tc.RedLight);
        }

        /// <summary>
        ///     The add parameters to command.
        /// </summary>
        [TestMethod]
        public void AddParametersToCommand()
        {
            var cmd = new OleDbCommand(this.da.UpdateString);
            TestConfig tc = this.da.GetItem(new DataRecordAdapter(this.list));
            this.da.AddParameters(cmd, tc);
            Assert.AreEqual(tc.Id, cmd.Parameters["@Id"].Value);
            Assert.AreEqual(tc.MachineStatus, cmd.Parameters["@MachineStatus"].Value);
            Assert.AreEqual(tc.RedLight, cmd.Parameters["@RedLight"].Value);
            Assert.AreEqual(tc.LightOnTime, cmd.Parameters["@LightOnTime"].Value);
        }

        /// <summary>
        ///     The primary key from adapator.
        /// </summary>
        [TestMethod]
        public void PrimaryKeyFromAdapator()
        {
            Assert.AreEqual("ID", this.da.PrimaryKeyName);
        }

        /// <summary>
        ///     The setup.
        /// </summary>
        [TestInitialize]
        public void Setup()
        {
            this.list = new Dictionary<string, object>
                            {
                                { "ID", 1 },
                                { "Machine Status", "MC_BEGIN" },
                                { "Light On Time", 100 },
                                { "Red Light", 1 }
                            };
            this.da = new DatabaseAdapter<TestConfig>();
        }

        /// <summary>
        ///     The table name from adapter.
        /// </summary>
        [TestMethod]
        public void TableNameFromAdapter()
        {
            Assert.AreEqual("TestTable", this.da.TableName);
        }

        /// <summary>
        ///     The test select string.
        /// </summary>
        [TestMethod]
        public void TestSelectString()
        {
            Assert.AreEqual("select * from [TestTable] where [ID] = @Id;", this.da.SelectString);
        }

        /// <summary>
        ///     The test update string.
        /// </summary>
        [TestMethod]
        public void TestUpdateString()
        {
            const string Sql =
                "update [TestTable] set " + "[Light On Time] = @LightOnTime, " + "[Machine Status] = @MachineStatus, "
                + "[Red Light] = @RedLight where [ID] = @Id;";
            var result = this.da.UpdateString;
            Assert.AreEqual(Sql, result);
        }

        #endregion Public Methods and Operators

        /// <summary>
        ///     The test config.
        /// </summary>
        [Table(Name = "TestTable")]
        internal class TestConfig
        {
            #region Public Properties

            /// <summary>
            ///     Gets or sets the id.
            /// </summary>
            [Column(Name = "ID", IsPrimaryKey = true)]
            public int Id { get; set; }

            /// <summary>
            ///     Gets or sets the light on time.
            /// </summary>
            [Column(Name = "Light On Time")]
            public int LightOnTime { get; set; }

            /// <summary>
            ///     Gets or sets the machine status.
            /// </summary>
            [Column(Name = "Machine Status")]
            public string MachineStatus { get; set; }

            /// <summary>
            ///     Gets or sets the red light.
            /// </summary>
            [Column(Name = "Red Light")]
            public SignalMode RedLight { get; set; }

            #endregion Public Properties
        }
    }
}