//--------------------------------------------------------------------------------------------------------------------
//<copyright file="gemcppbase.cs" company= "MIT">
//
// </copyright>
// <summary>
//   The gemcppbase.cs is used to send secsgem data to host.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.InfrastructureModules.Data
{
    /// <summary>
    ///  The gemcppbase.cs is used to send secsgem data to host
    /// </summary>

     public class Gemcppbase
    {
        #region Public constant Field

        public const int AddPackageEvent =  199;

        public const int AlarmOffEvent =  181;

        public const int AlarmOnEvent =  180;

        public const int AutomaticLoginFailureEvent =  579;

        public const int AutomaticLoginRequestEvent =  578;

        public const int AutomaticLoginSuccessEvent =  580;

        public const int AutomaticLogoutEvent =  585;

        public const int BatchAbortEvent =  215;

        public const int BatchCompleteEvent =  214;

        public const int BatchLoginRequestEvent =  210;

        public const int BatchOpenFailEvent =  213;

        public const int BatchOpenSucceedEvent =  212;

        public const int BatchReLoginRequestEvent =  211;

        public const int CancelCompletedEvent =  205;

        public const int CarrierManualReadIDEvent =  502;

        public const int CarrierReadIDEvent =  500;

        public const int CarrierReadIDFailureEvent =  501;

        public const int CarrierScanEvent =  587;

        public const int CarrierScanRejectEvent =  589;

        public const int CarrierScanRetryEvent =  588;

        public const int CarrierTapeEmptyEvent =  523;

        public const int CarrierTapeInstalledEvent =  525;

        public const int CarrierTapeRemovedEvent =  524;

        public const int CarrierUnloadedEvent =  505;

        public const int CassetteLoadEvent =  450;

        public const int CassetteUnloadEvent =  452;

        public const int ConfEvent =  1000;

        public const int ConfEvent1 =  1001;

        public const int ConfEvent2 =  1002;

        public const int CoverTapeEmptyEvent =  507;

        public const int CoverTapeInstalledEvent =  509;

        public const int CoverTapeRemovedEvent =  508;

        public const int DeletePackageEvent =  200;

        public const int DieInspectedAfterPlacementEvent =  535;

        public const int DieInspectedAfterSealEvent =  541;

        public const int DieInspectionFailureAfterPlacementEvent =  536;

        public const int DieInspectionFailureAfterSealEvent =  542;

        public const int DieSurfaceInspectedAfterPlacementEvent =  539;

        public const int DieSurfaceInspectionFailureAfterPlacementEvent =  540;

        public const int DownloadMapFailureEvent =  520;

        public const int DownTimeEndEvent =  183;

        public const int DownTimeStartEvent =  182;

        public const int E10StateChangeEvent =  120;

        public const int EditPackageEvent =  198;

        public const int Ejector_InstalledEvent =  577;

        public const int Ejector_LifeExpiredEvent =  575;

        public const int Ejector_RemovedEvent =  576;

        public const int EjectorPinLifeCounterReachEvent =  601;

        public const int EngineeringModeEndEvent =  113;

        public const int EngineeringModeStartEvent =  112;

        public const int EngineeringStateEndEvent =  126;

        public const int EngineeringStateStartEvent =  125;

        public const int EngineeringSwitchOffEvent =  136;

        public const int EngineeringSwitchOnEvent =  135;

        public const int EqConstChanged =  16;

        public const int EqLimitsTest =  17;

        public const int Flipper_InstalledEvent =  571;

        public const int Flipper_LifeExpiredEvent =  569;

        public const int Flipper_RemovedEvent =  570;

        public const int FlipperTipLifeCounterReachEvent =  603;

        public const int GemBadDownloadEvent =  2;

        public const int GemBadUploadEvent =  19;

        public const int GemControlStateChangeEvent =  9;

        public const int GemControlStateLOCAL =  4;

        public const int GemControlStateREMOTE =  5;

        public const int GemEquipmentOFFLINE =  3;

        public const int GemEquipmentStateChangeEvent =  10;

        public const int GemMaterialReceivedEvent =  12;

        public const int GemMaterialRemovedEvent =  13;

        public const int GemPPChangeEvent =  1;

        public const int GemProcessStateChangeEvent =  11;

        public const int GemSpoolingActivated =  6;

        public const int GemSpoolingDeactivated =  7;

        public const int GemSpoolTransmitFailure =  8;

        public const int GemSuccessfulUploadEvent =  18;

        public const int GetWaferMapEvent =  465;

        public const int HandlerDownEvent =  165;

        public const int HandlerEMOffEvent =  162;

        public const int HandlerOutputStartEvent =  167;

        public const int HandlerOutputStopEvent =  168;

        public const int HandlerParamChangedEvent =  470;

        public const int HandlerPowerUpEvent =  160;

        public const int HandlerRestartEvent =  166;

        public const int HandlerShutDownEvent =  161;

        public const int HandlerStartEvent =  163;

        public const int HandlerStopEvent =  164;

        public const int LoadPackageEvent =  195;

        public const int LoadPkgFailEvent =  196;

        public const int LotAbortEvent =  221;

        public const int LotCompleteEvent =  220;

        public const int LotEndTriggerEvent =  179;

        public const int LotIdReadEvent =  607;

        public const int LotIsOpenedEvent =  468;

        public const int LotLoginRequestEvent =  216;

        public const int LotOpenFailEvent =  219;

        public const int LotOpenSucceedEvent =  218;

        public const int LotQuantityReachEvent =  592;

        public const int LotReLoginRequestEvent =  217;

        public const int ManualLoginFailureEvent =  582;

        public const int ManualLoginRequestEvent =  581;

        public const int ManualLoginSuccessEvent =  583;

        public const int ManualLogoutEvent =  584;

        public const int MarkInspectedAfterSealEvent =  543;

        public const int MarkInspectedEvent =  537;

        public const int MarkInspectionFailureAfterSealEvent =  544;

        public const int MarkInspectionFailureEvent =  538;

        public const int McSettingChangedEvent =  201;

        public const int MESClientEvent =  586;

        public const int NewReelRequestEvent =  593;

        public const int NoMaterialModeEndEvent =  119;

        public const int NoMaterialModeStartEvent =  118;

        public const int NonScheduleModeEndEvent =  117;

        public const int NonScheduleModeStartEvent =  116;

        public const int OperatorCommand =  14;

        public const int PickHead_BumpInspectedEvent =  550;

        public const int PickHead_BumpInspectionFailureEvent =  551;

        public const int PickHead_DiePickedAlignedEvent =  553;

        public const int PickHead_DiePickedEvent =  552;

        public const int PickHead_DieSurfaceInspectedBeforePlacementEvent =  548;

        public const int PickHead_DieSurfaceInspectionFailureBeforePlacementEvent =  549;

        public const int PickHead_DieToRejectEvent =  556;

        public const int PickHead_DieToTapeEvent =  554;

        public const int PickHead_DieToTapeFailureEvent =  555;

        public const int PickHead_InstalledEvent =  547;

        public const int PickHead_LifeExpiredEvent =  545;

        public const int PickHead_RemovedEvent =  546;

        public const int PNPTipLifeCounterReachEvent =  602;

        public const int PocketInspectedEvent =  533;

        public const int PocketNotEmptyEvent =  534;

        public const int PostSeal1InspectionFailEvent =  590;

        public const int PPSelectedEvent =  203;

        public const int PPSelectedFailEvent =  204;

        public const int PPSELECTFailEvent =  466;

        public const int ProcessAbortEvent =  154;

        public const int ProcessAlarmPauseEvent =  151;

        public const int ProcessCarrierFailureEvent =  506;

        public const int ProcessCarrierReadyEvent =  504;

        public const int ProcessCarrierRequestEvent =  503;

        public const int ProcessCompleteEvent =  153;

        public const int ProcessDiagnoseEvent =  150;

        public const int ProcessEStopEvent =  146;

        public const int ProcessEvent1 =  141;

        public const int ProcessEvent2 =  142;

        public const int ProcessInitialEvent =  147;

        public const int ProcessReadyEvent =  143;

        public const int ProcessRunningEvent =  148;

        public const int ProcessSelfDiagEvent =  149;

        public const int ProcessStartEvent =  144;

        public const int ProcessStateChangeEvent =  140;

        public const int ProcessStopEvent =  145;

        public const int ProcessWarningEvent =  152;

        public const int ProductionModeEndEvent =  111;

        public const int ProductionModeStartEvent =  110;

        public const int PurgeTriggerEvent =  178;

        public const int QueryRecipeDoneEvent =  471;

        public const int QuitToProductionEvent =  185;

        public const int QuitToTechnicianEvent =  186;

        public const int ReadyToStartEvent =  467;

        public const int ReadyToStartFailEvent =  469;

        public const int RealTimeEvent =  230;

        public const int RecipeChangeEvent =  193;

        public const int RecipeCreateEvent =  190;

        public const int RecipeDeleteEvent =  191;

        public const int RecipeLoadedEvent =  517;

        public const int RecipeLoadedManuallyEvent =  519;

        public const int RecipeLoadFailureEvent =  518;

        public const int RecipeModifiedEvent =  192;

        public const int RecipeSelectEvent =  194;

        public const int ReelFinishEvent =  591;

        public const int ReelFullEvent =  526;

        public const int ReelIdReadEvent =  605;

        public const int ReelInstalledEvent =  528;

        public const int ReelRemovedEvent =  527;

        public const int ReelStartEvent =  606;

        public const int RejectBinFullEvent =  530;

        public const int RejectBinInstalledEvent =  532;

        public const int RejectBinRemovedEvent =  531;

        public const int RequestTechnicianEvent =  184;

        public const int ResetTriggerEvent =  177;

        public const int RmtCmdAcceptEvent =  170;

        public const int RmtCmdRejectEvent =  171;

        public const int RunningStateEndEvent =  124;

        public const int RunningStateStartEvent =  123;

        public const int S10Ack =  15;

        public const int ScheduleActModeEndEvent =  115;

        public const int ScheduleActModeStartEvent =  114;

        public const int ScheduleDownStateEndEvent =  128;

        public const int ScheduleDownStateStartEvent =  127;

        public const int SortRequestEvent =  516;

        public const int SortWaferFailureEvent =  521;

        public const int StandbyStateEndEvent =  122;

        public const int StandbyStateStartEvent =  121;

        public const int StartTriggerEvent =  175;

        public const int StopTriggerEvent =  176;

        public const int TapeCutEvent =  529;

        public const int TapeFinishEvent =  610;

        public const int TapeIdReadEvent =  608;

        public const int TapeStartEvent =  609;

        public const int TechRepairCompleteEvent =  188;

        public const int TechRepairStartEvent =  187;

        public const int TnRCompletedEvent =  262;

        public const int TNRRejectUnitToRejectStationEvent =  515;

        public const int UnloadPackageEvent =  197;

        public const int UnscheduleDownStateEndEvent =  130;

        public const int UnscheduleDownStateStartEvent =  129;

        public const int UserLevelChangeEvent =  103;

        public const int UserLoginEvent =  100;

        public const int UserLogoutEvent =  101;

        public const int UserLogoutFailEvent =  107;

        public const int UserLogoutSuccessfulEvent =  106;

        public const int UserNewAddInEvent =  102;

        public const int UserPwdAuthenticEvent =  104;

        public const int UserPwdChangeEvent =  105;

        public const int UserRightAddFailEvent =  384;

        public const int UserRightAddSuccessfulEvent =  383;

        public const int UserRightConfigFailEvent =  382;

        public const int UserRightConfigSuccessfulEvent =  381;

        public const int UserRightDeleteFailEvent =  388;

        public const int UserRightDeleteSuccessfulEvent =  387;

        public const int UserRightEditFailEvent =  386;

        public const int UserRightEditSuccessfulEvent =  385;

        public const int VisionParaChangedEvent =  202;

        public const int WaferAlignedEvent =  514;

        public const int WaferLoadEvent =  456;

        public const int WaferManualReadRingIDEvent =  512;

        public const int WaferMapFailEvent =  472;

        public const int WaferMapSuccessfulEvent =  473;

        public const int WaferReadIdEvent =  458;

        public const int WaferReadRingIDEvent =  510;

        public const int WaferReadRingIDFailureEvent =  511;

        public const int WaferRejectEvent =  463;

        public const int WaferRingRotatedEvent =  513;

        public const int WaferSortedEvent =  522;

        public const int WaferStartAlignEvent =  459;

        public const int WaferUnloadEvent =  457;

        public const int LotOpenEvent = 222;

        public const int WaferValidationEvent = 700;

        public const int LotInfoEvent = 701;

        public const int Alarm0001 =  1;

        public const int Alarm0002 =  2;

        public const int Alarm0003 =  3;

        public const int Alarm0004 =  4;

        public const int Alarm0005 =  5;

        public const int Alarm0006 =  6;

        public const int Alarm0007 =  7;

        public const int Alarm0008 =  8;

        public const int Alarm0009 =  9;

        public const int Alarm0010 =  10;

        public const int Alarm0011 =  11;

        public const int Alarm0012 =  12;

        public const int Alarm0013 =  13;

        public const int Alarm0014 =  14;

        public const int Alarm0015 =  15;

        public const int Alarm0016 =  16;

        public const int Alarm0017 =  17;

        public const int Alarm0051 =  51;

        public const int Alarm0052 =  52;

        public const int Alarm0053 =  53;

        public const int Alarm0054 =  54;

        public const int Alarm0055 =  55;

        public const int Alarm0056 =  56;

        public const int Alarm0057 =  57;

        public const int Alarm0058 =  58;

        public const int Alarm0059 =  59;

        public const int Alarm0060 =  60;

        public const int Alarm0061 =  61;

        public const int Alarm0062 =  62;

        public const int Alarm0063 =  63;

        public const int Alarm0064 =  64;

        public const int Alarm0065 =  65;

        public const int Alarm0066 =  66;

        public const int Alarm0101 =  101;

        public const int Alarm0102 =  102;

        public const int Alarm0103 =  103;

        public const int Alarm0104 =  104;

        public const int Alarm0105 =  105;

        public const int Alarm0106 =  106;

        public const int Alarm0107 =  107;

        public const int Alarm0108 =  108;

        public const int Alarm0109 =  109;

        public const int Alarm0110 =  110;

        public const int Alarm0111 =  111;

        public const int Alarm0112 =  112;

        public const int Alarm0113 =  113;

        public const int Alarm0201 =  201;

        public const int Alarm0202 =  202;

        public const int Alarm0203 =  203;

        public const int Alarm0204 =  204;

        public const int Alarm0205 =  205;

        public const int Alarm0206 =  206;

        public const int Alarm0207 =  207;

        public const int Alarm0208 =  208;

        public const int Alarm0209 =  209;

        public const int Alarm0210 =  210;

        public const int Alarm0251 =  251;

        public const int Alarm0252 =  252;

        public const int Alarm0271 =  271;

        public const int Alarm0272 =  272;

        public const int Alarm0273 =  273;

        public const int Alarm0274 =  274;

        public const int Alarm0301 =  301;

        public const int Alarm0302 =  302;

        public const int Alarm0303 =  303;

        public const int Alarm0304 =  304;

        public const int Alarm0305 =  305;

        public const int Alarm0306 =  306;

        public const int Alarm0307 =  307;

        public const int Alarm0308 =  308;

        public const int Alarm0401 =  401;

        public const int Alarm0402 =  402;

        public const int Alarm0403 =  403;

        public const int Alarm0404 =  404;

        public const int Alarm0405 =  405;

        public const int Alarm0406 =  406;

        public const int Alarm0407 =  407;

        public const int Alarm0411 =  411;

        public const int Alarm0412 =  412;

        public const int Alarm0421 =  421;

        public const int Alarm0422 =  422;

        public const int Alarm0431 =  431;

        public const int Alarm0432 =  432;

        public const int Alarm0441 =  441;

        public const int Alarm0442 =  442;

        public const int Alarm0451 =  451;

        public const int Alarm0452 =  452;

        public const int Alarm0501 =  501;

        public const int Alarm0502 =  502;

        public const int Alarm0503 =  503;

        public const int Alarm0504 =  504;

        public const int Alarm0601 =  601;

        public const int Alarm0602 =  602;

        public const int Alarm0603 =  603;

        public const int Alarm0651 =  651;

        public const int Alarm0652 =  652;

        public const int Alarm0701 =  701;

        public const int Alarm0702 =  702;

        public const int Alarm10001 =  10001;

        public const int Alarm10002 =  10002;

        public const int Alarm10003 =  10003;

        public const int Alarm1001 =  1001;

        public const int Alarm1002 =  1002;

        public const int Alarm1003 =  1003;

        public const int Alarm1004 =  1004;

        public const int Alarm1005 =  1005;

        public const int Alarm1006 =  1006;

        public const int Alarm1007 =  1007;

        public const int Alarm1008 =  1008;

        public const int Alarm1009 =  1009;

        public const int Alarm1010 =  1010;

        public const int Alarm1011 =  1011;

        public const int Alarm1012 =  1012;

        public const int Alarm1013 =  1013;

        public const int Alarm1014 =  1014;

        public const int Alarm1015 =  1015;

        public const int Alarm1016 =  1016;

        public const int Alarm1017 =  1017;

        public const int Alarm1018 =  1018;

        public const int Alarm1031 =  1031;

        public const int Alarm1032 =  1032;

        public const int Alarm1041 =  1041;

        public const int Alarm1042 =  1042;

        public const int Alarm1043 =  1043;

        public const int Alarm1051 =  1051;

        public const int Alarm1052 =  1052;

        public const int Alarm1061 =  1061;

        public const int Alarm1062 =  1062;

        public const int Alarm1071 =  1071;

        public const int Alarm1072 =  1072;

        public const int Alarm1101 =  1101;

        public const int Alarm1102 =  1102;

        public const int Alarm1103 =  1103;

        public const int Alarm1104 =  1104;

        public const int Alarm1105 =  1105;

        public const int Alarm1106 =  1106;

        public const int Alarm1107 =  1107;

        public const int Alarm1108 =  1108;

        public const int Alarm1109 =  1109;

        public const int Alarm1110 =  1110;

        public const int Alarm1111 =  1111;

        public const int Alarm1112 =  1112;

        public const int Alarm1113 =  1113;

        public const int Alarm1114 =  1114;

        public const int Alarm1115 =  1115;

        public const int Alarm1116 =  1116;

        public const int Alarm1117 =  1117;

        public const int Alarm1118 =  1118;

        public const int Alarm1131 =  1131;

        public const int Alarm1132 =  1132;

        public const int Alarm1141 =  1141;

        public const int Alarm1142 =  1142;

        public const int Alarm1143 =  1143;

        public const int Alarm1151 =  1151;

        public const int Alarm1152 =  1152;

        public const int Alarm1161 =  1161;

        public const int Alarm1162 =  1162;

        public const int Alarm1171 =  1171;

        public const int Alarm1172 =  1172;

        public const int Alarm1501 =  1501;

        public const int Alarm1502 =  1502;

        public const int Alarm1503 =  1503;

        public const int Alarm1504 =  1504;

        public const int Alarm1505 =  1505;

        public const int Alarm1506 =  1506;

        public const int Alarm1507 =  1507;

        public const int Alarm1508 =  1508;

        public const int Alarm1509 =  1509;

        public const int Alarm1510 =  1510;

        public const int Alarm1511 =  1511;

        public const int Alarm1512 =  1512;

        public const int Alarm1513 =  1513;

        public const int Alarm1514 =  1514;

        public const int Alarm1515 =  1515;

        public const int Alarm1516 =  1516;

        public const int Alarm1517 =  1517;

        public const int Alarm1518 =  1518;

        public const int Alarm1519 =  1519;

        public const int Alarm1520 =  1520;

        public const int Alarm1521 =  1521;

        public const int Alarm1522 =  1522;

        public const int Alarm1531 =  1531;

        public const int Alarm1532 =  1532;

        public const int Alarm1533 =  1533;

        public const int Alarm1534 =  1534;

        public const int Alarm1535 =  1535;

        public const int Alarm1536 =  1536;

        public const int Alarm1537 =  1537;

        public const int Alarm1538 =  1538;

        public const int Alarm1539 =  1539;

        public const int Alarm1540 =  1540;

        public const int Alarm1541 =  1541;

        public const int Alarm1542 =  1542;

        public const int Alarm1543 =  1543;

        public const int Alarm1544 =  1544;

        public const int Alarm1545 =  1545;

        public const int Alarm1546 =  1546;

        public const int Alarm1547 =  1547;

        public const int Alarm1548 =  1548;

        public const int Alarm1549 =  1549;

        public const int Alarm1550 =  1550;

        public const int Alarm1551 =  1551;

        public const int Alarm1552 =  1552;

        public const int Alarm1561 =  1561;

        public const int Alarm1562 =  1562;

        public const int Alarm1563 =  1563;

        public const int Alarm1564 =  1564;

        public const int Alarm1565 =  1565;

        public const int Alarm1566 =  1566;

        public const int Alarm1567 =  1567;

        public const int Alarm1568 =  1568;

        public const int Alarm1569 =  1569;

        public const int Alarm1570 =  1570;

        public const int Alarm1571 =  1571;

        public const int Alarm1572 =  1572;

        public const int Alarm1573 =  1573;

        public const int Alarm1574 =  1574;

        public const int Alarm1575 =  1575;

        public const int Alarm1576 =  1576;

        public const int Alarm1577 =  1577;

        public const int Alarm1578 =  1578;

        public const int Alarm1579 =  1579;

        public const int Alarm1580 =  1580;

        public const int Alarm1581 =  1581;

        public const int Alarm1582 =  1582;

        public const int Alarm1583 =  1583;

        public const int Alarm1601 =  1601;

        public const int Alarm1602 =  1602;

        public const int Alarm1603 =  1603;

        public const int Alarm1604 =  1604;

        public const int Alarm1605 =  1605;

        public const int Alarm1606 =  1606;

        public const int Alarm1607 =  1607;

        public const int Alarm1608 =  1608;

        public const int Alarm1609 =  1609;

        public const int Alarm1610 =  1610;

        public const int Alarm1611 =  1611;

        public const int Alarm1612 =  1612;

        public const int Alarm1613 =  1613;

        public const int Alarm1614 =  1614;

        public const int Alarm1615 =  1615;

        public const int Alarm1616 =  1616;

        public const int Alarm1617 =  1617;

        public const int Alarm1618 =  1618;

        public const int Alarm1619 =  1619;

        public const int Alarm1620 =  1620;

        public const int Alarm1621 =  1621;

        public const int Alarm1622 =  1622;

        public const int Alarm1631 =  1631;

        public const int Alarm1632 =  1632;

        public const int Alarm1633 =  1633;

        public const int Alarm1634 =  1634;

        public const int Alarm1635 =  1635;

        public const int Alarm1636 =  1636;

        public const int Alarm1637 =  1637;

        public const int Alarm1638 =  1638;

        public const int Alarm1639 =  1639;

        public const int Alarm1640 =  1640;

        public const int Alarm1641 =  1641;

        public const int Alarm1642 =  1642;

        public const int Alarm1643 =  1643;

        public const int Alarm1644 =  1644;

        public const int Alarm1645 =  1645;

        public const int Alarm1646 =  1646;

        public const int Alarm1647 =  1647;

        public const int Alarm1648 =  1648;

        public const int Alarm1649 =  1649;

        public const int Alarm1650 =  1650;

        public const int Alarm1651 =  1651;

        public const int Alarm1652 =  1652;

        public const int Alarm1661 =  1661;

        public const int Alarm1662 =  1662;

        public const int Alarm1663 =  1663;

        public const int Alarm1664 =  1664;

        public const int Alarm1665 =  1665;

        public const int Alarm1666 =  1666;

        public const int Alarm1667 =  1667;

        public const int Alarm1668 =  1668;

        public const int Alarm1669 =  1669;

        public const int Alarm1670 =  1670;

        public const int Alarm1671 =  1671;

        public const int Alarm1672 =  1672;

        public const int Alarm1673 =  1673;

        public const int Alarm1674 =  1674;

        public const int Alarm1675 =  1675;

        public const int Alarm1676 =  1676;

        public const int Alarm1677 =  1677;

        public const int Alarm1678 =  1678;

        public const int Alarm1679 =  1679;

        public const int Alarm1680 =  1680;

        public const int Alarm1681 =  1681;

        public const int Alarm1682 =  1682;

        public const int Alarm1683 =  1683;

        public const int Alarm2001 =  2001;

        public const int Alarm2002 =  2002;

        public const int Alarm2003 =  2003;

        public const int Alarm2004 =  2004;

        public const int Alarm2005 =  2005;

        public const int Alarm2006 =  2006;

        public const int Alarm2007 =  2007;

        public const int Alarm2008 =  2008;

        public const int Alarm2009 =  2009;

        public const int Alarm2010 =  2010;

        public const int Alarm2011 =  2011;

        public const int Alarm2012 =  2012;

        public const int Alarm2013 =  2013;

        public const int Alarm2021 =  2021;

        public const int Alarm2022 =  2022;

        public const int Alarm2023 =  2023;

        public const int Alarm2024 =  2024;

        public const int Alarm2025 =  2025;

        public const int Alarm2026 =  2026;

        public const int Alarm2027 =  2027;

        public const int Alarm2028 =  2028;

        public const int Alarm2029 =  2029;

        public const int Alarm2030 =  2030;

        public const int Alarm2031 =  2031;

        public const int Alarm2032 =  2032;

        public const int Alarm2033 =  2033;

        public const int Alarm2041 =  2041;

        public const int Alarm2042 =  2042;

        public const int Alarm2051 =  2051;

        public const int Alarm2052 =  2052;

        public const int Alarm2053 =  2053;

        public const int Alarm2054 =  2054;

        public const int Alarm2061 =  2061;

        public const int Alarm2062 =  2062;

        public const int Alarm2063 =  2063;

        public const int Alarm2064 =  2064;

        public const int Alarm2065 =  2065;

        public const int Alarm2066 =  2066;

        public const int Alarm2067 =  2067;

        public const int Alarm2068 =  2068;

        public const int Alarm2069 =  2069;

        public const int Alarm2070 =  2070;

        public const int Alarm2071 =  2071;

        public const int Alarm2072 =  2072;

        public const int Alarm2073 =  2073;

        public const int Alarm2074 =  2074;

        public const int Alarm2075 =  2075;

        public const int Alarm2101 =  2101;

        public const int Alarm2102 =  2102;

        public const int Alarm2103 =  2103;

        public const int Alarm2104 =  2104;

        public const int Alarm2105 =  2105;

        public const int Alarm2106 =  2106;

        public const int Alarm2201 =  2201;

        public const int Alarm2202 =  2202;

        public const int Alarm2211 =  2211;

        public const int Alarm2212 =  2212;

        public const int Alarm2213 =  2213;

        public const int Alarm2214 =  2214;

        public const int Alarm2215 =  2215;

        public const int Alarm2216 =  2216;

        public const int Alarm2217 =  2217;

        public const int Alarm2301 =  2301;

        public const int Alarm2302 =  2302;

        public const int Alarm2303 =  2303;

        public const int Alarm2304 =  2304;

        public const int Alarm2305 =  2305;

        public const int Alarm2311 =  2311;

        public const int Alarm2312 =  2312;

        public const int Alarm2313 =  2313;

        public const int Alarm2314 =  2314;

        public const int Alarm2315 =  2315;

        public const int Alarm2321 =  2321;

        public const int Alarm2322 =  2322;

        public const int Alarm2331 =  2331;

        public const int Alarm2332 =  2332;

        public const int Alarm2341 =  2341;

        public const int Alarm2342 =  2342;

        public const int Alarm2343 =  2343;

        public const int Alarm2344 =  2344;

        public const int Alarm2345 =  2345;

        public const int Alarm2346 =  2346;

        public const int Alarm2347 =  2347;

        public const int Alarm2348 =  2348;

        public const int Alarm2349 =  2349;

        public const int Alarm2350 =  2350;

        public const int Alarm2351 =  2351;

        public const int Alarm2352 =  2352;

        public const int Alarm2353 =  2353;

        public const int Alarm2354 =  2354;

        public const int Alarm2355 =  2355;

        public const int Alarm2356 =  2356;

        public const int Alarm2381 =  2381;

        public const int Alarm2401 =  2401;

        public const int Alarm2402 =  2402;

        public const int Alarm2403 =  2403;

        public const int Alarm2404 =  2404;

        public const int Alarm2405 =  2405;

        public const int Alarm2406 =  2406;

        public const int Alarm2407 =  2407;

        public const int Alarm2408 =  2408;

        public const int Alarm2409 =  2409;

        public const int Alarm2410 =  2410;

        public const int Alarm2411 =  2411;

        public const int Alarm2412 =  2412;

        public const int Alarm2413 =  2413;

        public const int Alarm2414 =  2414;

        public const int Alarm2415 =  2415;

        public const int Alarm2421 =  2421;

        public const int Alarm2422 =  2422;

        public const int Alarm2423 =  2423;

        public const int Alarm2424 =  2424;

        public const int Alarm2425 =  2425;

        public const int Alarm2426 =  2426;

        public const int Alarm2427 =  2427;

        public const int Alarm2431 =  2431;

        public const int Alarm2432 =  2432;

        public const int Alarm2433 =  2433;

        public const int Alarm2434 =  2434;

        public const int Alarm2441 =  2441;

        public const int Alarm2442 =  2442;

        public const int Alarm2443 =  2443;

        public const int Alarm2444 =  2444;

        public const int Alarm2445 =  2445;

        public const int Alarm2446 =  2446;

        public const int Alarm2451 =  2451;

        public const int Alarm2452 =  2452;

        public const int Alarm2453 =  2453;

        public const int Alarm2461 =  2461;

        public const int Alarm2462 =  2462;

        public const int Alarm2463 =  2463;

        public const int Alarm2471 =  2471;

        public const int Alarm2472 =  2472;

        public const int Alarm2473 =  2473;

        public const int Alarm2474 =  2474;

        public const int Alarm2475 =  2475;

        public const int Alarm2476 =  2476;

        public const int Alarm2477 =  2477;

        public const int Alarm2478 =  2478;

        public const int Alarm2479 =  2479;

        public const int Alarm2480 =  2480;

        public const int Alarm2481 =  2481;

        public const int Alarm2482 =  2482;

        public const int Alarm2483 =  2483;

        public const int Alarm2484 =  2484;

        public const int Alarm2490 =  2490;

        public const int Alarm2491 =  2491;

        public const int Alarm2492 =  2492;

        public const int Alarm2493 =  2493;

        public const int Alarm2494 =  2494;

        public const int Alarm2495 =  2495;

        public const int Alarm2496 =  2496;

        public const int Alarm2497 =  2497;

        public const int Alarm2498 =  2498;

        public const int Alarm2499 =  2499;

        public const int Alarm2500 =  2500;

        public const int Alarm2501 =  2501;

        public const int Alarm2502 =  2502;

        public const int Alarm2503 =  2503;

        public const int Alarm2511 =  2511;

        public const int Alarm2512 =  2512;

        public const int Alarm2513 =  2513;

        public const int Alarm2514 =  2514;

        public const int Alarm2515 =  2515;

        public const int Alarm2516 =  2516;

        public const int Alarm2517 =  2517;

        public const int Alarm2531 =  2531;

        public const int Alarm2532 =  2532;

        public const int Alarm2533 =  2533;

        public const int Alarm2534 =  2534;

        public const int Alarm2535 =  2535;

        public const int Alarm2536 =  2536;

        public const int Alarm2537 =  2537;

        public const int Alarm2538 =  2538;

        public const int Alarm2539 =  2539;

        public const int Alarm2540 =  2540;

        public const int Alarm2541 =  2541;

        public const int Alarm2542 =  2542;

        public const int Alarm2543 =  2543;

        public const int Alarm2544 =  2544;

        public const int Alarm2545 =  2545;

        public const int Alarm2551 =  2551;

        public const int Alarm2552 =  2552;

        public const int Alarm2553 =  2553;

        public const int Alarm2554 =  2554;

        public const int Alarm2555 =  2555;

        public const int Alarm2561 =  2561;

        public const int Alarm2562 =  2562;

        public const int Alarm2563 =  2563;

        public const int Alarm2564 =  2564;

        public const int Alarm2565 =  2565;

        public const int Alarm2566 =  2566;

        public const int Alarm2567 =  2567;

        public const int Alarm2568 =  2568;

        public const int Alarm2571 =  2571;

        public const int Alarm2572 =  2572;

        public const int Alarm2573 =  2573;

        public const int Alarm2574 =  2574;

        public const int Alarm2575 =  2575;

        public const int Alarm2576 =  2576;

        public const int Alarm2577 =  2577;

        public const int Alarm2578 =  2578;

        public const int Alarm2581 =  2581;

        public const int Alarm2582 =  2582;

        public const int Alarm2583 =  2583;

        public const int Alarm2584 =  2584;

        public const int Alarm2585 =  2585;

        public const int Alarm2621 =  2621;

        public const int Alarm2622 =  2622;

        public const int Alarm2623 =  2623;

        public const int Alarm2624 =  2624;

        public const int Alarm2625 =  2625;

        public const int Alarm2626 =  2626;

        public const int Alarm2627 =  2627;

        public const int Alarm2628 =  2628;

        public const int Alarm2629 =  2629;

        public const int Alarm2630 =  2630;

        public const int Alarm2631 =  2631;

        public const int Alarm2632 =  2632;

        public const int Alarm2633 =  2633;

        public const int Alarm2634 =  2634;

        public const int Alarm2635 =  2635;

        public const int Alarm2636 =  2636;

        public const int Alarm2637 =  2637;

        public const int Alarm2638 =  2638;

        public const int Alarm2639 =  2639;

        public const int Alarm2640 =  2640;

        public const int Alarm2641 =  2641;

        public const int Alarm2642 =  2642;

        public const int Alarm2643 =  2643;

        public const int Alarm2644 =  2644;

        public const int Alarm2645 =  2645;

        public const int Alarm2646 =  2646;

        public const int Alarm2647 =  2647;

        public const int Alarm2648 =  2648;

        public const int Alarm2649 =  2649;

        public const int Alarm2650 =  2650;

        public const int Alarm2651 =  2651;

        public const int Alarm2652 =  2652;

        public const int Alarm2653 =  2653;

        public const int Alarm2654 =  2654;

        public const int Alarm2661 =  2661;

        public const int Alarm2662 =  2662;

        public const int Alarm2663 =  2663;

        public const int Alarm2664 =  2664;

        public const int Alarm2665 =  2665;

        public const int Alarm2701 =  2701;

        public const int Alarm2702 =  2702;

        public const int Alarm2703 =  2703;

        public const int Alarm2711 =  2711;

        public const int Alarm2712 =  2712;

        public const int Alarm2713 =  2713;

        public const int Alarm2719 =  2719;

        public const int Alarm2720 =  2720;

        public const int Alarm2721 =  2721;

        public const int Alarm2722 =  2722;

        public const int Alarm2723 =  2723;

        public const int Alarm2724 =  2724;

        public const int Alarm2725 =  2725;

        public const int Alarm2726 =  2726;

        public const int Alarm2727 =  2727;

        public const int Alarm2728 =  2728;

        public const int Alarm2729 =  2729;

        public const int Alarm2730 =  2730;

        public const int Alarm2731 =  2731;

        public const int Alarm2732 =  2732;

        public const int Alarm2733 =  2733;

        public const int Alarm2734 =  2734;

        public const int Alarm2735 =  2735;

        public const int Alarm2736 =  2736;

        public const int Alarm2737 =  2737;

        public const int Alarm2738 =  2738;

        public const int Alarm2739 =  2739;

        public const int Alarm2740 =  2740;

        public const int Alarm2741 =  2741;

        public const int Alarm2742 =  2742;

        public const int Alarm2743 =  2743;

        public const int Alarm2744 =  2744;

        public const int Alarm2745 =  2745;

        public const int Alarm2746 =  2746;

        public const int Alarm2747 =  2747;

        public const int Alarm2748 =  2748;

        public const int Alarm2749 =  2749;

        public const int Alarm2750 =  2750;

        public const int Alarm2751 =  2751;

        public const int Alarm2752 =  2752;

        public const int Alarm2753 =  2753;

        public const int Alarm2761 =  2761;

        public const int Alarm2762 =  2762;

        public const int Alarm2763 =  2763;

        public const int Alarm2769 =  2769;

        public const int Alarm2770 =  2770;

        public const int Alarm2771 =  2771;

        public const int Alarm2772 =  2772;

        public const int Alarm2773 =  2773;

        public const int Alarm2774 =  2774;

        public const int Alarm2775 =  2775;

        public const int Alarm2776 =  2776;

        public const int Alarm2777 =  2777;

        public const int Alarm2778 =  2778;

        public const int Alarm2779 =  2779;

        public const int Alarm2780 =  2780;

        public const int Alarm2781 =  2781;

        public const int Alarm2782 =  2782;

        public const int Alarm2783 =  2783;

        public const int Alarm2784 =  2784;

        public const int Alarm2785 =  2785;

        public const int Alarm2786 =  2786;

        public const int Alarm2787 =  2787;

        public const int Alarm2788 =  2788;

        public const int Alarm2789 =  2789;

        public const int Alarm2790 =  2790;

        public const int Alarm2791 =  2791;

        public const int Alarm2792 =  2792;

        public const int Alarm2793 =  2793;

        public const int Alarm2794 =  2794;

        public const int Alarm2795 =  2795;

        public const int Alarm2796 =  2796;

        public const int Alarm2797 =  2797;

        public const int Alarm2798 =  2798;

        public const int Alarm2799 =  2799;

        public const int Alarm2800 =  2800;

        public const int Alarm2801 =  2801;

        public const int Alarm2802 =  2802;

        public const int Alarm2803 =  2803;

        public const int Alarm2811 =  2811;

        public const int Alarm2812 =  2812;

        public const int Alarm2813 =  2813;

        public const int Alarm2814 =  2814;

        public const int Alarm2815 =  2815;

        public const int Alarm2816 =  2816;

        public const int Alarm2817 =  2817;

        public const int Alarm2818 =  2818;

        public const int Alarm2819 =  2819;

        public const int Alarm2820 =  2820;

        public const int Alarm2821 =  2821;

        public const int Alarm2822 =  2822;

        public const int Alarm2823 =  2823;

        public const int Alarm2824 =  2824;

        public const int Alarm2825 =  2825;

        public const int Alarm2826 =  2826;

        public const int Alarm2827 =  2827;

        public const int Alarm2828 =  2828;

        public const int Alarm2829 =  2829;

        public const int Alarm2830 =  2830;

        public const int Alarm2831 =  2831;

        public const int Alarm2832 =  2832;

        public const int Alarm2833 =  2833;

        public const int Alarm2834 =  2834;

        public const int Alarm2835 =  2835;

        public const int Alarm2836 =  2836;

        public const int Alarm2837 =  2837;

        public const int Alarm2838 =  2838;

        public const int Alarm2839 =  2839;

        public const int Alarm2840 =  2840;

        public const int Alarm2901 =  2901;

        public const int Alarm2902 =  2902;

        public const int Alarm2903 =  2903;

        public const int Alarm2911 =  2911;

        public const int Alarm2912 =  2912;

        public const int Alarm2913 =  2913;

        public const int Alarm2914 =  2914;

        public const int Alarm2951 =  2951;

        public const int Alarm3001 =  3001;

        public const int Alarm3002 =  3002;

        public const int Alarm3003 =  3003;

        public const int Alarm3011 =  3011;

        public const int Alarm3012 =  3012;

        public const int Alarm3013 =  3013;

        public const int Alarm3021 =  3021;

        public const int Alarm3022 =  3022;

        public const int Alarm3023 =  3023;

        public const int Alarm3024 =  3024;

        public const int Alarm3025 =  3025;

        public const int Alarm3026 =  3026;

        public const int Alarm3027 =  3027;

        public const int Alarm3028 =  3028;

        public const int Alarm3031 =  3031;

        public const int Alarm3032 =  3032;

        public const int Alarm3041 =  3041;

        public const int Alarm3042 =  3042;

        public const int Alarm3043 =  3043;

        public const int Alarm3044 =  3044;

        public const int Alarm3051 =  3051;

        public const int Alarm3052 =  3052;

        public const int Alarm3053 =  3053;

        public const int Alarm3054 =  3054;

        public const int Alarm3055 =  3055;

        public const int Alarm3056 =  3056;

        public const int Alarm3057 =  3057;

        public const int Alarm3058 =  3058;

        public const int Alarm3059 =  3059;

        public const int Alarm3060 =  3060;

        public const int Alarm3061 =  3061;

        public const int Alarm3062 =  3062;

        public const int Alarm3063 =  3063;

        public const int Alarm3064 =  3064;

        public const int Alarm3065 =  3065;

        public const int Alarm3066 =  3066;

        public const int Alarm3071 =  3071;

        public const int Alarm3072 =  3072;

        public const int Alarm3073 =  3073;

        public const int Alarm3074 =  3074;

        public const int Alarm3075 =  3075;

        public const int Alarm3076 =  3076;

        public const int Alarm3081 =  3081;

        public const int Alarm3082 =  3082;

        public const int Alarm3083 =  3083;

        public const int Alarm3091 =  3091;

        public const int Alarm3092 =  3092;

        public const int Alarm3093 =  3093;

        public const int Alarm3094 =  3094;

        public const int Alarm3095 =  3095;

        public const int Alarm3096 =  3096;

        public const int Alarm3097 =  3097;

        public const int Alarm3101 =  3101;

        public const int Alarm3102 =  3102;

        public const int Alarm3103 =  3103;

        public const int Alarm3104 =  3104;

        public const int Alarm3111 =  3111;

        public const int Alarm3112 =  3112;

        public const int Alarm3121 =  3121;

        public const int Alarm3122 =  3122;

        public const int Alarm3123 =  3123;

        public const int Alarm3124 =  3124;

        public const int Alarm3125 =  3125;

        public const int Alarm3126 =  3126;

        public const int Alarm3127 =  3127;

        public const int Alarm3128 =  3128;

        public const int Alarm3131 =  3131;

        public const int Alarm3132 =  3132;

        public const int Alarm3133 =  3133;

        public const int Alarm3134 =  3134;

        public const int Alarm3135 =  3135;

        public const int Alarm3136 =  3136;

        public const int Alarm3137 =  3137;

        public const int Alarm3138 =  3138;

        public const int Alarm3141 =  3141;

        public const int Alarm3142 =  3142;

        public const int Alarm3143 =  3143;

        public const int Alarm3144 =  3144;

        public const int Alarm3145 =  3145;

        public const int Alarm3146 =  3146;

        public const int Alarm3147 =  3147;

        public const int Alarm3148 =  3148;

        public const int Alarm3151 =  3151;

        public const int Alarm3152 =  3152;

        public const int Alarm3153 =  3153;

        public const int Alarm3154 =  3154;

        public const int Alarm3155 =  3155;

        public const int Alarm3156 =  3156;

        public const int Alarm3157 =  3157;

        public const int Alarm3158 =  3158;

        public const int Alarm3161 =  3161;

        public const int Alarm3162 =  3162;

        public const int Alarm3163 =  3163;

        public const int Alarm3164 =  3164;

        public const int Alarm3165 =  3165;

        public const int Alarm3166 =  3166;

        public const int Alarm3167 =  3167;

        public const int Alarm3168 =  3168;

        public const int Alarm3171 =  3171;

        public const int Alarm3172 =  3172;

        public const int Alarm3173 =  3173;

        public const int Alarm3174 =  3174;

        public const int Alarm3175 =  3175;

        public const int Alarm3176 =  3176;

        public const int Alarm3177 =  3177;

        public const int Alarm3178 =  3178;

        public const int Alarm3181 =  3181;

        public const int Alarm3182 =  3182;

        public const int Alarm3183 =  3183;

        public const int Alarm3184 =  3184;

        public const int Alarm3185 =  3185;

        public const int Alarm3186 =  3186;

        public const int Alarm3187 =  3187;

        public const int Alarm3188 =  3188;

        public const int Alarm3191 =  3191;

        public const int Alarm3192 =  3192;

        public const int Alarm3193 =  3193;

        public const int Alarm3194 =  3194;

        public const int Alarm3195 =  3195;

        public const int Alarm3196 =  3196;

        public const int Alarm3197 =  3197;

        public const int Alarm3198 =  3198;

        public const int Alarm3199 =  3199;

        public const int Alarm3200 =  3200;

        public const int Alarm3201 =  3201;

        public const int Alarm3301 =  3301;

        public const int Alarm3302 =  3302;

        public const int Alarm3303 =  3303;

        public const int Alarm3311 =  3311;

        public const int Alarm3312 =  3312;

        public const int Alarm3313 =  3313;

        public const int Alarm3321 =  3321;

        public const int Alarm3322 =  3322;

        public const int Alarm3323 =  3323;

        public const int Alarm3324 =  3324;

        public const int Alarm3325 =  3325;

        public const int Alarm3326 =  3326;

        public const int Alarm3327 =  3327;

        public const int Alarm3328 =  3328;

        public const int Alarm3331 =  3331;

        public const int Alarm3332 =  3332;

        public const int Alarm3341 =  3341;

        public const int Alarm3342 =  3342;

        public const int Alarm3343 =  3343;

        public const int Alarm3344 =  3344;

        public const int Alarm3351 =  3351;

        public const int Alarm3352 =  3352;

        public const int Alarm3353 =  3353;

        public const int Alarm3354 =  3354;

        public const int Alarm3355 =  3355;

        public const int Alarm3356 =  3356;

        public const int Alarm3357 =  3357;

        public const int Alarm3358 =  3358;

        public const int Alarm3359 =  3359;

        public const int Alarm3360 =  3360;

        public const int Alarm3361 =  3361;

        public const int Alarm3362 =  3362;

        public const int Alarm3363 =  3363;

        public const int Alarm3364 =  3364;

        public const int Alarm3365 =  3365;

        public const int Alarm3366 =  3366;

        public const int Alarm3371 =  3371;

        public const int Alarm3372 =  3372;

        public const int Alarm3373 =  3373;

        public const int Alarm3374 =  3374;

        public const int Alarm3375 =  3375;

        public const int Alarm3376 =  3376;

        public const int Alarm3381 =  3381;

        public const int Alarm3382 =  3382;

        public const int Alarm3383 =  3383;

        public const int Alarm3391 =  3391;

        public const int Alarm3392 =  3392;

        public const int Alarm3393 =  3393;

        public const int Alarm3394 =  3394;

        public const int Alarm3395 =  3395;

        public const int Alarm3396 =  3396;

        public const int Alarm3397 =  3397;

        public const int Alarm3401 =  3401;

        public const int Alarm3402 =  3402;

        public const int Alarm3403 =  3403;

        public const int Alarm3404 =  3404;

        public const int Alarm3411 =  3411;

        public const int Alarm3412 =  3412;

        public const int Alarm3421 =  3421;

        public const int Alarm3422 =  3422;

        public const int Alarm3423 =  3423;

        public const int Alarm3424 =  3424;

        public const int Alarm3425 =  3425;

        public const int Alarm3426 =  3426;

        public const int Alarm3427 =  3427;

        public const int Alarm3428 =  3428;

        public const int Alarm3431 =  3431;

        public const int Alarm3432 =  3432;

        public const int Alarm3433 =  3433;

        public const int Alarm3434 =  3434;

        public const int Alarm3435 =  3435;

        public const int Alarm3436 =  3436;

        public const int Alarm3437 =  3437;

        public const int Alarm3438 =  3438;

        public const int Alarm3441 =  3441;

        public const int Alarm3442 =  3442;

        public const int Alarm3443 =  3443;

        public const int Alarm3444 =  3444;

        public const int Alarm3445 =  3445;

        public const int Alarm3446 =  3446;

        public const int Alarm3447 =  3447;

        public const int Alarm3448 =  3448;

        public const int Alarm3451 =  3451;

        public const int Alarm3452 =  3452;

        public const int Alarm3453 =  3453;

        public const int Alarm3454 =  3454;

        public const int Alarm3455 =  3455;

        public const int Alarm3456 =  3456;

        public const int Alarm3457 =  3457;

        public const int Alarm3458 =  3458;

        public const int Alarm3461 =  3461;

        public const int Alarm3462 =  3462;

        public const int Alarm3463 =  3463;

        public const int Alarm3464 =  3464;

        public const int Alarm3465 =  3465;

        public const int Alarm3466 =  3466;

        public const int Alarm3467 =  3467;

        public const int Alarm3468 =  3468;

        public const int Alarm3471 =  3471;

        public const int Alarm3472 =  3472;

        public const int Alarm3473 =  3473;

        public const int Alarm3474 =  3474;

        public const int Alarm3475 =  3475;

        public const int Alarm3476 =  3476;

        public const int Alarm3477 =  3477;

        public const int Alarm3478 =  3478;

        public const int Alarm3481 =  3481;

        public const int Alarm3482 =  3482;

        public const int Alarm3483 =  3483;

        public const int Alarm3484 =  3484;

        public const int Alarm3485 =  3485;

        public const int Alarm3486 =  3486;

        public const int Alarm3487 =  3487;

        public const int Alarm3488 =  3488;

        public const int Alarm3491 =  3491;

        public const int Alarm3492 =  3492;

        public const int Alarm3493 =  3493;

        public const int Alarm3494 =  3494;

        public const int Alarm3495 =  3495;

        public const int Alarm3496 =  3496;

        public const int Alarm3497 =  3497;

        public const int Alarm3498 =  3498;

        public const int Alarm3499 =  3499;

        public const int Alarm3500 =  3500;

        public const int Alarm3501 =  3501;

        public const int ConfAlarm =  10000;

        public const int OnFire =  30000;

        public const int ActualWaferRingRotation =  610;

        public const int AfterSealFailForeignMaterialCount =  711;

        public const int AfterSealInspectionPocketX =  619;

        public const int AfterSealInspectionPocketY =  620;

        public const int AssistCount =  540;

        public const int BottomInspection1Fail =  765;

        public const int BottomInspection1Pass =  764;

        public const int BottomInspection1Yield =  982;

        public const int BottomInspection2Fail =  767;

        public const int BottomInspection2Pass =  766;

        public const int BottomInspection2Yield =  983;

        public const int BumpSufaceCount =  703;

        public const int CarrierID =  560;

        public const int CarrierMapping =  624;

        public const int CarrierTapeId =  450;

        public const int CarrierTapeRemainingPocketCount =  629;

        public const int CassetteId =  550;

        public const int ConfDataList =  5001;

        public const int ConfSetPoint =  5002;

        public const int ConfStatus =  1001;

        public const int ConfTempActual =  5000;

        public const int ConfTestASCIIConst =  9999;

        public const int CoverTapeId =  451;

        public const int CoverTapeRemainingPocketCount =  628;

        public const int CurrentReelCount =  621;

        public const int CurrentReelNo =  422;

        public const int CurrentUnitInReel =  423;

        public const int CustomizedVariable =  109;

        public const int DestinationPocketX =  617;

        public const int DestinationPocketY =  618;

        public const int Device_ID =  204;

        public const int Device_Name =  203;

        public const int Device_Type =  202;

        public const int DieColumnCount =  486;

        public const int DieRowCount =  485;

        public const int DieSizeXAsis =  483;

        public const int DieSizeYAsis =  484;

        public const int DieUnitOfMeasure =  482;

        public const int ECChangeTestECID5003 =  5003;

        public const int ECChangeTestECID5004 =  5004;

        public const int ECIDChanged =  1000;

        public const int EjectorNeedleHeight =  714;

        public const int EjectorPinLifeCounter =  552;

        public const int EjectorPinMarkFailCount =  706;

        public const int EmptyPocketCount =  709;

        public const int EquipmentHostStatus =  600;

        public const int EquipmentID =  102;

        public const int EquipmentName =  101;

        public const int EquipmentSNo =  103;

        public const int EquipmentVender =  100;

        public const int FailureCount =  541;

        public const int FilmFrameFNLocation =  473;

        public const int FilmFrameRotation =  474;

        public const int Flipper1DieLost =  731;

        public const int Flipper1DiePicked =  721;

        public const int Flipper1TipLifeCounter =  571;

        public const int Flipper2DieLost =  732;

        public const int Flipper2DiePicked =  722;

        public const int Flipper2TipLifeCounter =  572;

        public const int Flipper3DieLost =  733;

        public const int Flipper3DiePicked =  723;

        public const int Flipper3TipLifeCounter =  573;

        public const int Flipper4DieLost =  734;

        public const int Flipper4DiePicked =  724;

        public const int Flipper4TipLifeCounter =  574;

        public const int Flipper5DieLost =  735;

        public const int Flipper5DiePicked =  725;

        public const int Flipper5TipLifeCounter =  575;

        public const int Flipper6DieLost =  736;

        public const int Flipper6DiePicked =  726;

        public const int Flipper6TipLifeCounter =  576;

        public const int FlipperData =  322;

        public const int FlipperDiceLostCount =  701;

        public const int FlipperDiceReject =  453;

        public const int FlipperHeadNumber =  321;

        public const int FlipperTipLifeReachArmNumber =  568;

        public const int FlipperTipLifeReachCounter =  570;

        public const int GCDFileVersion =  106;

        public const int GemAbortLevel =  22;

        public const int GemAlarmFileName =  1;

        public const int GemAlarmId =  23;

        public const int GemAlarmsEnabled =  24;

        public const int GemAlarmsSet =  25;

        public const int GemAlarmState =  26;

        public const int GemALIDFormat =  70;

        public const int GemALIDList =  82;

        public const int GemAllowStringFields =  94;

        public const int GemASer =  27;

        public const int GemCEIDFormat =  71;

        public const int GemCEIDList =  83;

        public const int GemCircuitAssurance =  251;

        public const int GemClock =  28;

        public const int GemConfigAlarms =  2;

        public const int GemConfigConnect =  3;

        public const int GemConfigDSREADLN =  96;

        public const int GemConfigEvents =  4;

        public const int GemConfigReportLinkCEIDStatus =  92;

        public const int GemConfigSpool =  65;

        public const int GemConfigTimeSetReq =  88;

        public const int GemConnectionEstablishment =  250;

        public const int GemConstantFileName =  5;

        public const int GemControlState =  29;

        public const int GemDataId =  30;

        public const int GemDATAIDFormat =  72;

        public const int GemDeviceID =  255;

        public const int GemDeviceName =  6;

        public const int GemDisableDSUploadEvents =  97;

        public const int GemDSIDFormat =  73;

        public const int GemDynamicDataLimit =  80;

        public const int GemE50308Time =  91;

        public const int GemE50707Compliance =  90;

        public const int GemECEquipmentState =  85;

        public const int GemEntity =  242;

        public const int GemEquipmentState =  86;

        public const int GemEstabCommDelay =  7;

        public const int GemEventLimit =  60;

        public const int GemEventsEnabled =  31;

        public const int GemHostId =  8;

        public const int GemHostMessageLimit =  78;

        public const int GemHostOrEquipment =  241;

        public const int GemInitCommState =  9;

        public const int GemInitControlState =  10;

        public const int GemIPAddress =  243;

        public const int GemLimitsDelay =  62;

        public const int GemLimitsFileName =  63;

        public const int GemLimitsTest =  800;

        public const int GemLimitsVID =  59;

        public const int GemLinkState =  32;

        public const int GemMaxSpoolFileSize =  47;

        public const int GemMaxSpoolTransmit =  48;

        public const int GemMDLN =  33;

        public const int GemMemoryStall =  253;

        public const int GemMinimumInterval =  77;

        public const int GemOfflineSubstate =  44;

        public const int GemOnlineFailed =  45;

        public const int GemOnlineSubstate =  46;

        public const int GemOverWriteSpool =  64;

        public const int GemPollDelay =  11;

        public const int GemPort =  256;

        public const int GemPPChangeName =  42;

        public const int GemPPChangeStatus =  43;

        public const int GemPPDir =  13;

        public const int GemPPExecName =  34;

        public const int GemPPExt =  12;

        public const int GemPPKeepSecsHeader =  58;

        public const int GemPPTempFileName =  14;

        public const int GemPPTocName =  15;

        public const int GemPreviousCeid =  35;

        public const int GemPreviousCommand =  36;

        public const int GemPreviousControlState =  37;

        public const int GemPreviousEquipmentState =  87;

        public const int GemPreviousProcessState =  38;

        public const int GemPrimaryMessageLimit =  84;

        public const int GemProcessState =  39;

        public const int GemProtocol =  240;

        public const int GemRecipeType =  16;

        public const int GemReportFileName =  17;

        public const int GemRPTIDFormat =  74;

        public const int GemRpType =  18;

        public const int GemSharedMemorySize =  79;

        public const int GemSOFTREV =  40;

        public const int GemSpoolCountActual =  50;

        public const int GemSpoolCountTotal =  51;

        public const int GemSpoolFileName =  49;

        public const int GemSpoolFullTime =  52;

        public const int GemSpoolLoadSubstate =  53;

        public const int GemSpoolStartTime =  54;

        public const int GemSpoolState =  55;

        public const int GemSpoolUnloadSubstate =  56;

        public const int GemStartUpDelay =  69;

        public const int GemStrictECSVCompliance =  93;

        public const int GemT3 =  245;

        public const int GemT5 =  246;

        public const int GemT6 =  247;

        public const int GemT7 =  248;

        public const int GemT8 =  249;

        public const int GemTCPPort =  244;

        public const int GemTermReqRecvMax =  67;

        public const int GemTermReqSendMax =  66;

        public const int GemTgrace =  252;

        public const int GemTime =  41;

        public const int GemTimeFormat =  68;

        public const int GemTransType =  61;

        public const int GemTRIDFormat =  75;

        public const int GemVIDFormat =  76;

        public const int GemVIDList =  81;

        public const int GemWBitS10 =  19;

        public const int GemWBitS5 =  20;

        public const int GemWBitS6 =  21;

        public const int GemWBitS6F1 =  89;

        public const int GemWriteStall =  254;

        public const int GrossUPH =  133;

        public const int HandlerSoftwareVersion =  104;

        public const int Head_DiePickX =  611;

        public const int Head_DiePickY =  612;

        public const int Head1_CurrentPickLife =  613;

        public const int IndSecsgemSoftVersion =  105;

        public const int InPktCheckPass =  529;

        public const int InPktCheckReject =  530;

        public const int InPktCheckYield =  531;

        public const int InTapeCheckPass =  532;

        public const int InTapeCheckReject =  533;

        public const int InTapeCheckYield =  534;

        public const int InTapeFailChipping =  991;

        public const int IntapeFailChippingCount =  705;

        public const int InTapeFailForeignMaterialCount =  710;

        public const int InTapeFailMark =  992;

        public const int InTapeFailPin1 =  990;

        public const int InTapeInspectionYield =  984;

        public const int InTapePass =  989;

        public const int IOBay1CarrierID =  601;

        public const int IOBayCarrierType =  602;

        public const int IOBayWaferQty =  603;

        public const int Jam_Time =  815;

        public const int JamCount =  539;

        public const int LastCounterResetTime =  401;

        public const int LoginRequestUserName =  606;

        public const int LoginUserLevel =  607;

        public const int LotBalanceQuantity =  420;

        public const int LotDownTime =  180;

        public const int LotEndTime =  177;

        public const int LotNumber =  175;

        public const int LotProcessTime =  179;

        public const int LotQuantity =  181;

        public const int LotRunTime =  178;

        public const int LotStartTime =  176;

        public const int MapDataFormat =  472;

        public const int MapDataIDType =  471;

        public const int MessageLength =  488;

        public const int MessageString =  590;

        public const int MTBA =  130;

        public const int MTBF =  131;

        public const int MTTA =  132;

        public const int NetUPH =  134;

        public const int NoSymbolCount =  707;

        public const int NullBinCodeValue =  480;

        public const int NumberOfReelProcessed =  444;

        public const int OpBinCodeEquiv =  477;

        public const int OperatorID =  164;

        public const int OperatorShift =  165;

        public const int OriginLocation =  475;

        public const int PackageID =  207;

        public const int PackageName =  206;

        public const int PackageType =  205;

        public const int PickUpFailureCount =  700;

        public const int PNP1DiceLost =  751;

        public const int PNP1DicePicked =  741;

        public const int PNP1TipLifeCounter =  553;

        public const int PNP2DiceLost =  752;

        public const int PNP2DicePicked =  742;

        public const int PNP2TipLifeCounter =  554;

        public const int PNP3DiceLost =  753;

        public const int PNP3DicePicked =  743;

        public const int PNP3TipLifeCounter =  555;

        public const int PNP4DiceLost =  754;

        public const int PNP4DicePicked =  744;

        public const int PNP4TipLifeCounter =  556;

        public const int PNP5DiceLost =  755;

        public const int PNP5DicePicked =  745;

        public const int PNP5TipLifeCounter =  557;

        public const int PNP6DiceLost =  756;

        public const int PNP6DicePicked =  746;

        public const int PNP6TipLifeCounter =  558;

        public const int PNPData =  312;

        public const int PnPDiceLostCount =  702;

        public const int PNPDiceReject =  452;

        public const int PNPHeadNumber =  311;

        public const int PNPTipLifeReachArmNumber =  567;

        public const int PNPTipLifeReachCounter =  569;

        public const int PocketNumAtPlace =  625;

        public const int PocketNumAtPostSeal1 =  626;

        public const int PocketNumAtPostSeal2 =  627;

        public const int PostSealFailNoDevice =  768;

        public const int PostSealFailPin1 =  769;

        public const int ProcessAxis =  476;

        public const int ProcessDieCount =  487;

        public const int QueryRecipeName =  561;

        public const int RcpExecName =  95;

        public const int RealTimeInterval =  300;

        public const int Recipe_Name =  200;

        public const int RecipeID =  201;

        public const int ReelData =  424;

        public const int ReelId =  551;

        public const int ReelNumber =  425;

        public const int ReelQuantity =  210;

        public const int ReferencePoint =  481;

        public const int RemainingTapeCount =  622;

        public const int RequiredWaferRingRotation =  605;

        public const int SealingTemperature =  712;

        public const int SealingTime =  713;

        public const int SecsGemLogFilePath =  108;

        public const int SlotNumber =  623;

        public const int SprintUPH =  135;

        public const int SurfaceScratchCount =  708;

        public const int TapeType =  454;

        public const int TestMaterializeECVariable4502 =  4502;

        public const int TestMaterializeVariable4500 =  4500;

        public const int TESTSTRING =  5005;

        public const int TnRLeaderLength =  211;

        public const int TnrPostSealReject =  537;

        public const int TnRTrailerLength =  212;

        public const int TotalDicePick =  498;

        public const int TotalDicePlace =  499;

        public const int TotalInTapeFail =  993;

        public const int TotalPass =  403;

        public const int TotalPassYield =  404;

        public const int TotalReject =  405;

        public const int TotalRejectYield =  406;

        public const int TotalRun =  402;

        public const int TotalUnitInTape =  421;

        public const int TotalWaferProcessed =  952;

        public const int TotalYield =  980;

        public const int UserID =  162;

        public const int UserLevel =  161;

        public const int UserName =  160;

        public const int UserPassword =  163;

        public const int WaferDiceInspectionFail =  986;

        public const int WaferDiceInspectionPass =  985;

        public const int WaferDiceInspectionYield =  981;

        public const int WaferId =  950;

        public const int WaferInspectionNoBumpCount =  704;

        public const int WaferMapData =  987;

        public const int WaferRingID =  604;

        public const int WaferDieQuantity = 920;

        public const int LotInfoContent = 921;

        public const int LotRptPath = 922;


        #endregion Public data Field
    }
}
