// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ViewModelBaseTest.cs" company="">
//
// </copyright>
// <summary>
//   The view model base test.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Infrastructure.Test.Data
{
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using MitLib.Infrastructure.Data;
    using System.ComponentModel;

    /// <summary>
    ///     The view model base test.
    /// </summary>
    [TestClass]
    public class ViewModelBaseTest
    {
        #region Constants

        /// <summary>
        ///     The value 1.
        /// </summary>
        private const string Value1 = "Value1";

        /// <summary>
        ///     The value 2.
        /// </summary>
        private const string Value2 = "Value2";

        #endregion Constants

        #region Fields

        /// <summary>
        ///     The _model.
        /// </summary>
        private ViewModel model;

        /// <summary>
        ///     The _property name.
        /// </summary>
        private string propertyName;

        #endregion Fields

        #region Public Methods and Operators

        /// <summary>
        ///     The initialize.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            this.model = new ViewModel();
        }

        /// <summary>
        ///     The test not notified.
        /// </summary>
        [TestMethod]
        public void TestNotNotified()
        {
            this.model.PropertyChanged += this.ModelPropertyChanged;
            this.model.Bool1 = true;
            Assert.IsTrue(this.model.Bool1);
            Assert.AreEqual("Bool1", this.propertyName);
            this.propertyName = null;
            this.model.Bool1 = true;
            Assert.IsNull(this.propertyName);
        }

        /// <summary>
        ///     The test notified.
        /// </summary>
        [TestMethod]
        public void TestNotified()
        {
            this.model.PropertyChanged += this.ModelPropertyChanged;
            this.model.Bool1 = true;
            Assert.IsTrue(this.model.Bool1);
            Assert.AreEqual("Bool1", this.propertyName);
            this.propertyName = null;
            this.model.Bool1 = false;
            Assert.AreEqual("Bool1", this.propertyName);
        }

        /// <summary>
        ///     The test set and get bool.
        /// </summary>
        [TestMethod]
        public void TestSetAndGetBool()
        {
            this.model.Bool1 = true;
            Assert.IsTrue(this.model.Bool1);
            this.model.Bool1 = false;
            Assert.IsFalse(this.model.Bool1);
        }

        /// <summary>
        ///     The test set and get string.
        /// </summary>
        [TestMethod]
        public void TestSetAndGetString()
        {
            this.model.Prop1 = Value1;
            Assert.AreEqual(Value1, this.model.Prop1);
            this.model.Prop1 = Value2;
            Assert.AreEqual(Value2, this.model.Prop1);
        }

        #endregion Public Methods and Operators

        #region Methods

        /// <summary>
        /// The model_ property changed.
        /// </summary>
        /// <param name="sender">
        /// The sender.
        /// </param>
        /// <param name="e">
        /// The e.
        /// </param>
        private void ModelPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            this.propertyName = e.PropertyName;
        }

        #endregion Methods
    }

    /// <summary>
    ///     The view model.
    /// </summary>
    public class ViewModel : ViewModelBase
    {
        #region Public Properties

        /// <summary>
        ///     Gets or sets a value indicating whether bool 1.
        /// </summary>
        public bool Bool1
        {
            get
            {
                return this.GetValue(() => this.Bool1);
            }

            set
            {
                this.SetValue(() => this.Bool1, value);
            }
        }

        /// <summary>
        ///     Gets or sets the prop 1.
        /// </summary>
        public string Prop1
        {
            get
            {
                return this.GetValue(() => this.Prop1);
            }

            set
            {
                this.SetValue(() => this.Prop1, value);
            }
        }

        #endregion Public Properties
    }
}