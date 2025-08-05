// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IMachineService.cs" company="">
//
// </copyright>
// <summary>
//   The MachineService interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using MitLib.Infrastructure.Data;
using System.Collections.Generic;

namespace MitLib.Infrastructure.Interfaces
{
    /// <summary>
    /// The MachineService interface.
    /// </summary>
    public interface IMachineService
    {
        #region Public Methods and Operators

        /// <summary>
        /// The send command.
        /// </summary>
        /// <param name="command">
        /// The command.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        bool SendCommand(string command);

        /// The send string
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        bool SendString(string str);

        /// <summary>
        /// The start.
        /// </summary>
        void Start();

        /// <summary>
        /// Stop the machine service. Close the connection and terminate the threads.
        /// </summary>
        /// <returns>
        /// Returns true if the threads were terminated.
        /// </returns>
        bool Stop();

        /// <summary>
        /// SendMessage To Handler
        /// </summary>
        /// <param name="iModule"></param>
        /// <param name="iReplymessage"></param>
        void SendMessageToHandler(int iModule, int iReplymessage);

        /// <summary>
        /// Send Post Win Msg To Handler
        /// </summary>
        /// <param name="msgid"></param>
        /// <param name="wp"></param>
        /// <param name="lp"></param>
        void SendPostWinMsgToHandler(int msgid, int wp, int lp);

        /// <summary>
        /// DisplayConfirmMessageBox
        /// </summary>
        /// <param name="Ok"></param>
        /// <param name="Cancel"></param>
        /// <param name="msg"></param>
        bool DisplayConfirmMessageBox(string Ok, string Cancel, string msg);

        /// <summary>
        /// DisplayMessage
        /// </summary>
        /// <param name="msg"></param>
        void DisplayMessage(string msg);

        /// <summary>
        /// SendMessageToHandlerForJog
        /// </summary>
        /// <param name="iModule"></param>
        /// <param name="iReplymessage"></param>
        /// <param name="MoveDistance"></param>
        void SendMessageToHandlerForJog(int iModule, int iReplymessage, double MoveDistance);

        /// <summary>
        /// Send data to handler for out put
        /// </summary>
        /// <param name="iModule"></param>
        /// <param name="iReplymessage"></param>
        void SendMessageToHandlerForOutput(int iRunclass, int iModule, int iOutput, int iOnOff);

        /// <summary>
        /// Get RunMode Status
        /// </summary>
        /// <returns></returns>
        RunModeEnum GetRunModeStatus();

        /// <summary>
        /// Get Input Wafer Table Motor Pos
        /// </summary>
        /// <param name="ypos"></param>
        /// <param name="xpos"></param>
        /// <param name="thetapos"></param>
        void GetInputWaferTableMotorPos(out double ypos, out double xpos, out double thetapos);

        /// <summary>
        /// Get Maintenance Message
        /// </summary>
        /// <returns></returns>
        string GetMaintenanceMessage();

        /// <summary>
        /// command motor Home under Maintenance Mode
        /// </summary>
        /// <param name="SelectedSequenceNum"></param>
        /// <param name="SelectedModuleId"></param>
        /// <param name="SelectMotorIndex"></param>
        /// <returns></returns>
        bool MaintMotorHome(int SelectedSequenceNum, int SelectedModuleId, int SelectMotorIndex);

        /// <summary>
        /// command motor move under Maintenance Mode
        /// </summary>
        /// <param name="SelectedSequenceNum"></param>
        /// <param name="SelectedModuleId"></param>
        /// <param name="SelectMotorIndex"></param>
        /// <param name="SelectedMotorPosIndex"></param>
        /// <param name="PositionValue"></param>
        /// <param name="iSpeed"></param>
        /// <returns></returns>
        bool MaintMotorMove(int SelectedSequenceNum, int SelectedModuleId, int SelectMotorIndex, int SelectedMotorPosIndex, string PositionValue, int iSpeed);
        
        /// <summary>
        /// command motor stop under Maintenance Mode
        /// </summary>
        /// <param name="SelectedSequenceNum"></param>
        /// <param name="SelectedModuleId"></param>
        /// <param name="SelectMotorIndex"></param>
        /// <returns></returns>
        bool MaintMotorStop(int SelectedSequenceNum, int SelectedModuleId, int SelectMotorIndex);
        
        /// <summary>
        /// command motor ON under Maintenance Mode
        /// </summary>
        /// <param name="SelectedSequenceNum"></param>
        /// <param name="SelectedModuleId"></param>
        /// <param name="SelectMotorIndex"></param>
        /// <returns></returns>
        bool MaintMotorOn(int SelectedSequenceNum, int SelectedModuleId, int SelectMotorIndex);
        
        /// <summary>
        /// command motor OFF under Maintenance Mode
        /// </summary>
        /// <param name="SelectedSequenceNum"></param>
        /// <param name="SelectedModuleId"></param>
        /// <param name="SelectMotorIndex"></param>
        /// <returns></returns>
        bool MaintMotorOff(int SelectedSequenceNum, int SelectedModuleId, int SelectMotorIndex);

        bool IsHandlerConnected();

        /// <summary>
        /// GetModuleList
        /// </summary>
        /// <returns></returns>
        List<ModuleDto> GetModuleList(bool bexclusion = false);

        string GetModuleName(int moduleindex);

        #endregion Public Methods and Operators
    }
}