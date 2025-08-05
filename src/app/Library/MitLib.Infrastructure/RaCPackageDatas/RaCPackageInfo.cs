using MitLib.Infrastructure.Data;
using System.ComponentModel;

namespace MitLib.Infrastructure.RaCPackageDatas
{
    public class RaCPackageInfo : INotifyPropertyChanged
    {
        private string packageName;

        #region Public Properties

        public RaCPackageInfo()
        {
            GenerateDefaultValue();
        }

        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Gets or sets the Package Name.
        /// </summary>
        [Column(Name = "Package Name", IsPrimaryKey = true)]
        public string PackageName
        {
            get { return packageName; }
            set
            {
                packageName = value;
                OnPropertyChanged("PackageName");
            }
        }

        /// <summary>
        /// Gets or sets the RaC1 Enable.
        /// </summary>
        private bool localRaC1Enable = false;
        [Column(Name = "RaC1 Enable")]
        public bool RaC1Enable
        {
            get { return this.localRaC1Enable; }
            set { this.localRaC1Enable = value; }
        }

        /// <summary>
        /// Gets or sets the RaC2 Enable.
        /// </summary>
        private bool localRaC2Enable = false;
        [Column(Name = "RaC2 Enable")]
        public bool RaC2Enable
        {
            get { return this.localRaC2Enable; }
            set { this.localRaC2Enable = value; }
        }

        /// <summary>
        /// Gets or sets the RaC1 Insert Length.
        /// </summary>
        private long localRaC1InsertLength = 0;
        [Column(Name = "RaC1 Insert Length")]
        public long RaC1InsertLength
        {
            get { return this.localRaC1InsertLength; }
            set { this.localRaC1InsertLength = value; }
        }

        /// <summary>
        /// Gets or sets the RaC2 Insert Length.
        /// </summary>
        private long localRaC2InsertLength = 0;
        [Column(Name = "RaC2 Insert Length")]
        public long RaC2InsertLength
        {
            get { return this.localRaC2InsertLength; }
            set { this.localRaC2InsertLength = value; }
        }

        /// <summary>
        /// Gets or sets the RaC1 Reel Size.
        /// </summary>
        private long localRaC1ReelSize = 0;
        [Column(Name = "RaC1 Reel Size")]
        public long RaC1ReelSize
        {
            get { return this.localRaC1ReelSize; }
            set { this.localRaC1ReelSize = value; }
        }

        /// <summary>
        /// Gets or sets the RaC2 Reel Size.
        /// </summary>
        private long localRaC2ReelSize = 0;
        [Column(Name = "RaC2 Reel Size")]
        public long RaC2ReelSize
        {
            get { return this.localRaC2ReelSize; }
            set { this.localRaC2ReelSize = value; }
        }

        /// <summary>
        /// Gets or sets the RaC1 Hub Size.
        /// </summary>
        private long localRaC1HubSize = 0;
        [Column(Name = "RaC1 Hub Size")]
        public long RaC1HubSize
        {
            get { return this.localRaC1HubSize; }
            set { this.localRaC1HubSize = value; }
        }

        /// <summary>
        /// Gets or sets the RaC2 Hub Size.
        /// </summary>
        private long localRaC2HubSize = 0;
        [Column(Name = "RaC2 Hub Size")]
        public long RaC2HubSize
        {
            get { return this.localRaC2HubSize; }
            set { this.localRaC2HubSize = value; }
        }

        /// <summary>
        /// Gets or sets the RaC1 Hub Type.
        /// </summary>
        private string localRaC1HubType = "Flat";
        [Column(Name = "RaC1 Hub Type")]
        public string RaC1HubType
        {
            get { return this.localRaC1HubType; }
            set { this.localRaC1HubType = value; }
        }

        /// <summary>
        /// Gets or sets the RaC2 Hub Type.
        /// </summary>
        private string localRaC2HubType = "Flat";
        [Column(Name = "RaC2 Hub Type")]
        public string RaC2HubType
        {
            get { return this.localRaC2HubType; }
            set { this.localRaC2HubType = value; }
        }

        /// <summary>
        /// Gets or sets the RaC1 Barcode Scanner.
        /// </summary>
        private bool localRaC1BarcodeScanner = false;
        [Column(Name = "RaC1 Barcode Scanner")]
        public bool RaC1BarcodeScanner
        {
            get { return this.localRaC1BarcodeScanner; }
            set { this.localRaC1BarcodeScanner = value; }
        }

        /// <summary>
        /// Gets or sets the RaC2 Barcode Scanner.
        /// </summary>
        private bool localRaC2BarcodeScanner = false;
        [Column(Name = "RaC2 Barcode Scanner")]
        public bool RaC2BarcodeScanner
        {
            get { return this.localRaC2BarcodeScanner; }
            set { this.localRaC2BarcodeScanner = value; }
        }

        /// <summary>
        /// Gets or sets the RaC1 Sticker End.
        /// </summary>
        private bool localRaC1StickerEnd = true;
        [Column(Name = "RaC1 Sticker End")]
        public bool RaC1StickerEnd
        {
            get { return this.localRaC1StickerEnd; }
            set { this.localRaC1StickerEnd = value; }
        }

        /// <summary>
        /// Gets or sets the RaC2 Sticker End.
        /// </summary>
        private bool localRaC2StickerEnd = true;
        [Column(Name = "RaC2 Sticker End")]
        public bool RaC2StickerEnd
        {
            get { return this.localRaC2StickerEnd; }
            set { this.localRaC2StickerEnd = value; }
        }

        /// <summary>
        /// Gets or sets the RaC1 Search Slot.
        /// </summary>
        private bool localRaC1SearchSlot = true;
        [Column(Name = "RaC1 Search Slot")]
        public bool RaC1SearchSlot
        {
            get { return this.localRaC1SearchSlot; }
            set { this.localRaC1SearchSlot = value; }
        }

        /// <summary>
        /// Gets or sets the RaC2 Search Slot.
        /// </summary>
        private bool localRaC2SearchSlot = true;
        [Column(Name = "RaC2 Search Slot")]
        public bool RaC2SearchSlot
        {
            get { return this.localRaC2SearchSlot; }
            set { this.localRaC2SearchSlot = value; }
        }

        /// <summary>
        /// Gets or sets the RaC1 Initial Torque.
        /// </summary>
        private double localRaC1InitialTorque = 0.0;
        [Column(Name = "RaC1 Initial Torque")]
        public double RaC1InitialTorque
        {
            get { return this.localRaC1InitialTorque; }
            set { this.localRaC1InitialTorque = value; }
        }

        /// <summary>
        /// Gets or sets the RaC2 Initial Torque.
        /// </summary>
        private double localRaC2InitialTorque = 0.0;
        [Column(Name = "RaC2 Initial Torque")]
        public double RaC2InitialTorque
        {
            get { return this.localRaC2InitialTorque; }
            set { this.localRaC2InitialTorque = value; }
        }

        /// <summary>
        /// Gets or sets the RaC1 1st Torque.
        /// </summary>
        private double localRaC11stTorque = 0.0;
        [Column(Name = "RaC1 1st Torque")]
        public double RaC11stTorque
        {
            get { return this.localRaC11stTorque; }
            set { this.localRaC11stTorque = value; }
        }

        /// <summary>
        /// Gets or sets the RaC2 1st Torque.
        /// </summary>
        private double localRaC21stTorque = 0.0;
        [Column(Name = "RaC2 1st Torque")]
        public double RaC21stTorque
        {
            get { return this.localRaC21stTorque; }
            set { this.localRaC21stTorque = value; }
        }

        /// <summary>
        /// Gets or sets the RaC1 2nd Torque.
        /// </summary>
        private double localRaC12ndTorque = 0.0;
        [Column(Name = "RaC1 2nd Torque")]
        public double RaC12ndTorque
        {
            get { return this.localRaC12ndTorque; }
            set { this.localRaC12ndTorque = value; }
        }

        /// <summary>
        /// Gets or sets the RaC2 2nd Torque.
        /// </summary>
        private double localRaC22ndTorque = 0.0;
        [Column(Name = "RaC2 2nd Torque")]
        public double RaC22ndTorque
        {
            get { return this.localRaC22ndTorque; }
            set { this.localRaC22ndTorque = value; }
        }

        /// <summary>
        /// Gets or sets the RaC1 1st Torque Switch Pos.
        /// </summary>
        private double localRaC11stTorqueSwitchPos = 0.0;
        [Column(Name = "RaC1 1st Torque Switch Pos")]
        public double RaC11stTorqueSwitchPos
        {
            get { return this.localRaC11stTorqueSwitchPos; }
            set { this.localRaC11stTorqueSwitchPos = value; }
        }

        /// <summary>
        /// Gets or sets the RaC2 1st Torque Switch Pos.
        /// </summary>
        private double localRaC21stTorqueSwitchPos = 0.0;
        [Column(Name = "RaC2 1st Torque Switch Pos")]
        public double RaC21stTorqueSwitchPos
        {
            get { return this.localRaC21stTorqueSwitchPos; }
            set { this.localRaC21stTorqueSwitchPos = value; }
        }

        /// <summary>
        /// Gets or sets the RaC1 2nd Torque Switch Pos.
        /// </summary>
        private double localRaC12ndTorqueSwitchPos = 0.0;
        [Column(Name = "RaC1 2nd Torque Switch Pos")]
        public double RaC12ndTorqueSwitchPos
        {
            get { return this.localRaC12ndTorqueSwitchPos; }
            set { this.localRaC12ndTorqueSwitchPos = value; }
        }

        /// <summary>
        /// Gets or sets the RaC2 2nd Torque Switch Pos.
        /// </summary>
        private double localRaC22ndTorqueSwitchPos = 0.0;
        [Column(Name = "RaC2 2nd Torque Switch Pos")]
        public double RaC22ndTorqueSwitchPos
        {
            get { return this.localRaC22ndTorqueSwitchPos; }
            set { this.localRaC22ndTorqueSwitchPos = value; }
        }

        #endregion Public Properties

        public RaCPackageInfo DeepCopy()
        {
            RaCPackageInfo TargetObj = new RaCPackageInfo();
            foreach (var prop in typeof(RaCPackageInfo).GetProperties())
            {
                var strValue = prop.GetValue(this, null);
                prop.SetValue(TargetObj, strValue, null);
            }

            return TargetObj;
        }

        private void GenerateDefaultValue()
        {
            var props = this.GetType().GetProperties();

            foreach (var prop in props)
            {
                if (prop.GetType() == typeof(string))
                {
                    prop.SetValue(this, "", null);
                }
            }
        }

        protected void OnPropertyChanged(string name)
        {
            if (PropertyChanged != null)
                PropertyChanged.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}