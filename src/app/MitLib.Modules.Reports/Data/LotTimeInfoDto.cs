using MitLib.Infrastructure.Data;
using System;

namespace MitLib.Modules.Reports.Data
{
    [Table(Name = "Lot Time Info")]
    public class LotTimeInfoDto
    {
        [Column(Name = "Lot Number", IsPrimaryKey = true)]
        public string LotNumber { get; set; }

        [Column(Name = "Start Lot Time")]
        public string StartLotTime { get; set; }

        [Column(Name = "Regular Production")]
        public double RegularProduction { get; set; }

        [Column(Name = "No Material")]
        public double NoMaterial { get; set; }

        [Column(Name = "Stop Machine")]
        public double StopMachine { get; set; }

        [Column(Name = "Jam")]
        public double Jam { get; set; }

        [Column(Name = "Assist Time")]
        public double AssistTime { get; set; }

        [Column(Name = "Failure Time")]
        public double FailureTime { get; set; }

        [Column(Name = "Assist Count")]
        public long AssistCount { get; set; }

        [Column(Name = "Failure Count")]
        public long FailureCount { get; set; }




        //unused
        [Column(Name = "Unworked Shifts Days")]
        public double UnworkedShiftsDays { get; set; }

        [Column(Name = "Installation Modification Rebuild Upgrade")]
        public double InstallationModificationRebuildUpgrade { get; set; }

        [Column(Name = "OffLine Training")]
        public double OffLineTraining { get; set; }

        [Column(Name = "Shutdown Startup")]
        public double ShutdownStartup { get; set; }

        [Column(Name = "Process Experiments")]
        public double ProcessExperiments { get; set; }

        [Column(Name = "Equipment Experiments")]
        public double EquipmentExperiments { get; set; }

        [Column(Name = "Software Qualification")]
        public double SoftwareQualification { get; set; }

        [Column(Name = "Work For 3rd Party")]
        public double WorkForThreerdParty { get; set; }

        [Column(Name = "Rework")]
        public double Rework { get; set; }

        [Column(Name = "Engineering Runs")]
        public double EngineeringRuns { get; set; }

        [Column(Name = "No Operator")]
        public double NoOperator { get; set; }

        [Column(Name = "No Support Tool")]
        public double NoSupportTool { get; set; }

        [Column(Name = "UnScheduled Maintenance Delay")]
        public double UnScheduledMaintenanceDelay { get; set; }

        [Column(Name = "UnScheduled Change Of Consumables Chemicals")]
        public double UnScheduledChangeOfConsumablesChemicals { get; set; }

        [Column(Name = "Out Of Spec Input")]
        public double OutOfSpecInput { get; set; }

        [Column(Name = "UnScheduled Facilities Related")]
        public double UnScheduledFacilitiesRelated { get; set; }

        [Column(Name = "Scheduled Maintenance Delay")]
        public double ScheduledMaintenanceDelay { get; set; }

        [Column(Name = "Production Test")]
        public double ProductionTest { get; set; }

        [Column(Name = "Preventive Maintenance")]
        public double PreventiveMaintenance { get; set; }

        [Column(Name = "Scheduled Change Of Consumables Chemicals")]
        public double ScheduledChangeOfConsumablesChemicals { get; set; }

        [Column(Name = "Setup")]
        public double Setup { get; set; }

        [Column(Name = "Scheduled Facilities Related")]
        public double ScheduledFacilitiesRelated { get; set; }

        [Column(Name = "Unit Count")]
        public long UnitCount { get; set; }
    }
}