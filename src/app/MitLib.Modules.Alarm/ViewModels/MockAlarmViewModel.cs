// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MockAlarmViewModel.cs" company="">
//
// </copyright>
// <summary>
//   The mock alarm view model.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Modules.Alarm.ViewModels
{
    using MitLib.Infrastructure.Data;
    using System.Collections.ObjectModel;
    using System.Linq;

    /// <summary>
    ///     The mock alarm view model.
    /// </summary>
    internal class MockAlarmViewModel : AlarmViewModel
    {
        #region Constructors and Destructors

        /// <summary>
        ///     Initializes a new instance of the <see cref="MockAlarmViewModel" /> class.
        /// </summary>
        public MockAlarmViewModel()
        {
            this.AlarmList = new ObservableCollection<AlarmDto>();
            foreach (var i in Enumerable.Range(101, 110))
            {
                this.AddWarning(i);
            }

            //this.CurrentAlarmItem = this.AlarmList.Single(x => x.Id == 104);
        }

        #endregion Constructors and Destructors

        #region Public Methods and Operators

        /// <summary>
        /// The add warning.
        /// </summary>
        /// <param name="i">
        /// The i.
        /// </param>
        public void AddWarning(int i)
        {
            var dto = new AlarmDto
            {
                Id = i,
                Message = "Alarm Text",
                MessageId = string.Format("A{0}", i.ToString("D4")),
                ModuleName = string.Format("A{0}", (i % 10).ToString("D2")),
                Remedy1 = "Remedy1",
                Remedy2 = "Remedy2",
                Remedy3 = "Remedy3",
                AlarmCategory = (int)AlarmCategory.Category2,
                AlarmType = (AlarmType)(i % 3)
            };

            this.AlarmList.Add(dto);
        }

        #endregion Public Methods and Operators
    }
}