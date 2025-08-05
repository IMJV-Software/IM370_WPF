// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LightConfigDTO.cs" company="">
//
// </copyright>
// <summary>
//   The light config dto.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Data
{
    using System;
    using System.Collections.Generic;
    using System.Linq.Expressions;

    /// <summary>
    /// The light config dto.
    /// </summary>
    [Table(Name = "LightConfig")]
    public class LightConfigDto : ViewModelBase
    {
        #region Fields

        private List<SignalMode> lightModeList = new List<SignalMode>();

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="LightConfigDto"/> class.
        /// </summary>
        public LightConfigDto()
        {
            for (int i = 0; i < 3; i++)
            {
                lightModeList.Add(SignalMode.On);
            }
            LightModeList = lightModeList;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="LightConfigDto"/> class.
        /// </summary>
        /// <param name="copyFrom">
        /// The copy from.
        /// </param>
        public LightConfigDto(LightConfigDto copyFrom)
        {
            ID = copyFrom.ID;
            MachineStatus = copyFrom.MachineStatus;
            RedLight = copyFrom.RedLight;
            GreenLight = copyFrom.GreenLight;
            AmberLight = copyFrom.AmberLight;
            Buzzer = copyFrom.Buzzer;
            BuzzerOffTime = copyFrom.BuzzerOffTime;
            BuzzerOnTime = copyFrom.BuzzerOnTime;
            LightOffTime = copyFrom.LightOffTime;
            LightOnTime = copyFrom.LightOnTime;
        }

        #endregion Constructors and Destructors

        #region Public Properties

        #region Database Column Items

        /// <summary>
        /// Gets or sets the amber light.
        /// </summary>
        [Column(Name = "Amber Light")]
        public SignalMode AmberLight
        {
            get { return GetValue(() => AmberLight); }
            set
            {
                SetLightModeList(value, () => AmberLight);
                SetValue(() => AmberLight, value);
            }
        }

        /// <summary>
        /// Gets or sets the buzzer.
        /// </summary>
        [Column(Name = "Buzzer")]
        public SignalMode Buzzer
        {
            get { return GetValue(() => Buzzer); }
            set { SetValue(() => Buzzer, value); }
        }

        /// <summary>
        /// Gets or sets the buzzer off time.
        /// </summary>
        [Column(Name = "Buzzer Off Time")]
        public long BuzzerOffTime
        {
            get { return GetValue(() => BuzzerOffTime); }
            set { SetValue(() => BuzzerOffTime, value); }
        }

        /// <summary>
        /// Gets or sets the buzzer on time.
        /// </summary>
        [Column(Name = "Buzzer On Time")]
        public long BuzzerOnTime
        {
            get { return GetValue(() => BuzzerOnTime); }
            set { SetValue(() => BuzzerOnTime, value); }
        }

        /// <summary>
        /// Gets or sets the green light.
        /// </summary>
        [Column(Name = "Green Light")]
        public SignalMode GreenLight
        {
            get { return GetValue(() => GreenLight); }
            set { SetLightModeList(value, () => GreenLight); SetValue(() => GreenLight, value); }
        }

        /// <summary>
        /// Gets or sets the id.
        /// </summary>
        [Column(Name = "ID", IsPrimaryKey = true)]
        public long ID
        {
            get { return GetValue(() => ID); }
            set { SetValue(() => ID, value); }
        }

        /// <summary>
        /// Gets or sets the light off time.
        /// </summary>
        [Column(Name = "Light Off Time")]
        public long LightOffTime
        {
            get { return GetValue(() => LightOffTime); }
            set { SetValue(() => LightOffTime, value); }
        }

        /// <summary>
        /// Gets or sets the light on time.
        /// </summary>
        [Column(Name = "Light On Time")]
        public long LightOnTime
        {
            get { return GetValue(() => LightOnTime); }
            set { SetValue(() => LightOnTime, value); }
        }

        /// <summary>
        /// Gets or sets the machine status.
        /// </summary>
        [Column(Name = "Machine Status")]
        public string MachineStatus
        {
            get { return GetValue(() => MachineStatus); }
            set { SetValue(() => MachineStatus, value); }
        }

        /// <summary>
        /// Gets or sets the red light.
        /// </summary>
        [Column(Name = "Red Light")]
        public SignalMode RedLight
        {
            get { return GetValue(() => RedLight); }
            set { SetLightModeList(value, () => RedLight); SetValue(() => RedLight, value); }
        }

        #endregion Database Column Items

        #region Non Database Column Items
        public List<SignalMode> LightModeList;
        //public List<SignalMode> LightModeList
        //{
        //    get { return this.lightModeList; }
        //    set { SetValue(() => lightModeList, value); }
        //}

        #endregion Non Database Column Items

        #endregion Public Properties

        public LightConfigDto DeepCopy()
        {
            LightConfigDto TargetObj = new LightConfigDto();
            foreach (var prop in typeof(LightConfigDto).GetProperties())
            {
                var strValue = prop.GetValue(this, null);
                prop.SetValue(TargetObj, strValue, null);
            }

            return TargetObj;
        }
        #region Private Methods

        /// <summary>
        /// Get enum item index according to property name
        /// </summary>
        /// <param name="propertyIndex"></param>
        /// <param name="memberExpression"></param>
        /// <returns></returns>
        /// TODO Improvement: bind property name to enum item name, otherwise index tracing would fail.
        private bool GetLightIndexInEnum(out int propertyIndex, Expression<Func<SignalMode>> memberExpression)
        {
            MemberExpression expressionBody = (MemberExpression)memberExpression.Body;
            propertyIndex = 0;

            for (int x = 0; x < (int)LampNameEnum.MaxNumLight; x++)
            {
                if (expressionBody.Member.Name == Enum.GetName(typeof(LampNameEnum), x))
                {
                    propertyIndex = x;
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Populate LightModeList based on enum sequence.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="property"></param>
        private void SetLightModeList(SignalMode value, Expression<Func<SignalMode>> property)
        {
            int propertyIndex;
            if (GetLightIndexInEnum(out propertyIndex, property))
                this.lightModeList[propertyIndex] = value;
            LightModeList = lightModeList;
        }

        #endregion Private Methods
    }

    public enum LampNameEnum
    {
        RedLight = 0,
        AmberLight = 1,
        GreenLight = 2,

        MaxNumLight = 3,
    }
}