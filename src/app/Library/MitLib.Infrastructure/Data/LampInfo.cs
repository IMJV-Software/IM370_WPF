namespace MitLib.Infrastructure.Data
{
    public struct LampInfo
    {
        /// <summary>
        /// Lamp index in update list
        /// </summary>
        public int Index;

        /// <summary>
        /// Lamp On/Off status in each timer interval
        /// </summary>
        public bool Status;

        public LampInfo(int x, bool b)
        {
            Index = x;
            Status = b;
        }

        public LampInfo(LampInfo b)
        {
            Index = b.Index;
            Status = b.Status;
        }
    }
}