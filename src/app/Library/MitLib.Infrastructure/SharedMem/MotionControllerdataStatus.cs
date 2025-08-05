namespace MitLib.Infrastructure.SharedMem.Data
{
    public class MotionControllerdataStatus
    {
        public int[] IntInputIOData = new int[(int)nsMotionControllerdata.eInputIOdataDbl.MAX_INPUT_IO_DBL_ITEM];
        public int[] IntOutputIOData = new int[(int)nsMotionControllerdata.eOutputIOdataDbl.MAX_OUTPUT_IO_DBL_ITEM];
        public int[] IntMotorPositiveLimitData = new int[(int)nsMotionControllerdata.eMotorPositiveLimitdataDbl.MAX_MOTOR_POSITIVE_LIMIT_DBL_ITEM];
        public int[] IntMotorNegativeLimitData = new int[(int)nsMotionControllerdata.eMotorNegativeLimitdataDbl.MAX_MOTOR_NEGATIVE_LIMIT_DBL_ITEM];
        public int[] IntMotorHomeData = new int[(int)nsMotionControllerdata.eMotorHomedataDbl.MAX_MOTOR_HOME_DBL_ITEM];
        public int[] IntMotorAlarmData = new int[(int)nsMotionControllerdata.eMotorAlarmdataDbl.MAX_MOTOR_ALARM_DBL_ITEM];
        public int[] IntMotorEnableData = new int[(int)nsMotionControllerdata.eMotorEnabledataDbl.MAX_MOTOR_ENABLE_DBL_ITEM];
        public int[] IntMotorInPositionData = new int[(int)nsMotionControllerdata.eMotorInPositiondataDbl.MAX_MOTOR_IN_POSITION_DBL_ITEM];
        public double[] DoubleCurrentPositionData = new double[(int)nsMotionControllerdata.ePositiondataDbl.MAX_CURRENT_POSITION_DBL_ITEM];
        public double[] DoublePositionErrorData = new double[(int)nsMotionControllerdata.ePositionErrordataDbl.MAX_POSITION_ERROR_DBL_ITEM];

        public int GetIntInputIOData(int data)
        {
            return IntInputIOData[data];
        }

        public int GetIntOutputIOData(int data)
        {
            return IntOutputIOData[data];
        }

        public int GetIntMotorHomeData(int data)
        {
            return IntMotorHomeData[data];
        }

        public int GetIntMotorPositiveLimitData(int data)
        {
            return IntMotorPositiveLimitData[data];
        }

        public int GetIntMotorNegativeLimitData(int data)
        {
            return IntMotorNegativeLimitData[data];
        }

        public int GetIntMotorAlarmData(int data)
        {
            return IntMotorAlarmData[data];
        }

        public int GetIntMotorEnableData(int data)
        {
            return IntMotorEnableData[data];
        }

        public int GetIntMotorInPositionData(int data)
        {
            return IntMotorInPositionData[data];
        }

        public double GetDoubleCurrentPositionData(int data)
        {
            return DoubleCurrentPositionData[data];
        }

        public double GetDoublePositionErrorData(int data)
        {
            return DoublePositionErrorData[data];
        }
    }
}