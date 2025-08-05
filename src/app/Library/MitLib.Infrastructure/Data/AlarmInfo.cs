// --------------------------------------------------------------------------------------------------------------------
// <copyright file="AlarmInfo.cs" company="">
//
// </copyright>
// <summary>
//   AlarmInfo is send by the AlarmService during an AlarmUpdateEvent.
//   When a new alarm is generated the AlarmDto is also send.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System;
namespace MitLib.Infrastructure.Data
{
    /// <summary>
    ///     AlarmInfo is send by the AlarmService during an AlarmUpdateEvent.
    ///     When a new alarm is generated the AlarmDto is also send.
    /// </summary>
    public class AlarmInfo
    {
        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="AlarmInfo"/> class.
        /// Constructor
        /// </summary>
        /// <param name="id">
        /// The alarm id
        /// </param>
        /// <param name="state">
        /// 1 for a new alarm, 0 otherwise
        /// </param>
        public AlarmInfo(int id, int state)
        {
            this.Id = id;
            this.State = state;
            this.AlarmDto = null;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AlarmInfo"/> class.
        /// </summary>
        /// <param name="a">
        /// The a.
        /// </param>
        public AlarmInfo(AlarmInfo a)
        {
            this.Id = a.Id;
            this.State = a.State;
            this.AlarmDto = a.AlarmDto;
        }

        #endregion Constructors and Destructors

        #region Public Properties

        /// <summary>
        /// Gets or sets the alarm dto.
        /// </summary>
        public AlarmDto AlarmDto { get; set; }

        /// <summary>
        ///     The Id of the alarm
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the state.
        /// </summary>
        public int State { get; set; }

        #endregion Public Properties

        #region Public Methods and Operators

        /// <summary>
        /// The to string.
        /// </summary>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        public override string ToString()
        {
            if (this.AlarmDto == null)
            {
                return String.Format("Alarm: {0}", this.Id);
            }

            return String.Format("{0} : {1} ", this.AlarmDto.MessageId, this.AlarmDto.Message);
        }

        #endregion Public Methods and Operators
    }
}