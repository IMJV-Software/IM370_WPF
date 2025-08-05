using MitLib.Infrastructure.Data;

namespace MitLib.Modules.Reports.Data
{
    [Table(Name = "Lot Wafer Vision Stats")]
    public class LotWaferVisionStatsDto
    {
        [Column(Name = "ID", IsPrimaryKey = false)]
        public long ID { get; set; }

        [Column(Name = "Lot Number", IsPrimaryKey = true)]
        public string LotNumber { get; set; }

        [Column(Name = "Start Lot Time")]
        public string StartLotTime { get; set; }

        [Column(Name = "WaferID")]
        public string WaferID { get; set; }

        [Column(Name = "Wafer Load Time")]
        public string WaferLoadTime { get; set; }

        [Column(Name = "Wafer Unload Time")]
        public string WaferUnloadTime { get; set; }

        [Column(Name = "Total Unit")]
        public long TotalUnit { get; set; }

        [Column(Name = "Pass Die")]
        public long PASS_DIE { get; set; }

        [Column(Name = "Null Die")]
        public long NULL_DIE { get; set; }

        [Column(Name = "Defect A")]
        public long A_DEFECT { get; set; }

        [Column(Name = "Defect B")]
        public long B_DEFECT { get; set; }

        [Column(Name = "Defect C")]
        public long C_DEFECT { get; set; }

        [Column(Name = "Defect D")]
        public long D_DEFECT { get; set; }

        [Column(Name = "Defect E")]
        public long E_DEFECT { get; set; }

        [Column(Name = "Defect F")]
        public long F_DEFECT { get; set; }

        [Column(Name = "Defect G")]
        public long G_DEFECT { get; set; }

        [Column(Name = "Defect H")]
        public long H_DEFECT { get; set; }

        [Column(Name = "Defect I")]
        public long I_DEFECT { get; set; }

        [Column(Name = "Defect J")]
        public long J_DEFECT { get; set; }

        [Column(Name = "Defect K")]
        public long K_DEFECT { get; set; }

        [Column(Name = "Defect L")]
        public long L_DEFECT { get; set; }

        [Column(Name = "Defect M")]
        public long M_DEFECT { get; set; }

        [Column(Name = "Defect O")]
        public long O_DEFECT { get; set; }

        [Column(Name = "Defect Q")]
        public long Q_DEFECT { get; set; }

        [Column(Name = "Defect R")]
        public long R_DEFECT { get; set; }

        [Column(Name = "Defect S")]
        public long S_DEFECT { get; set; }

        [Column(Name = "Defect T")]
        public long T_DEFECT { get; set; }

        [Column(Name = "Defect U")]
        public long U_DEFECT { get; set; }

        [Column(Name = "Defect V")]
        public long V_DEFECT { get; set; }

        [Column(Name = "Defect W")]
        public long W_DEFECT { get; set; }

        [Column(Name = "Defect X")]
        public long X_DEFECT { get; set; }

        [Column(Name = "Defect Y")]
        public long Y_DEFECT { get; set; }

        [Column(Name = "Defect Z")]
        public long Z_DEFECT { get; set; }

        [Column(Name = "Defect_a")]
        public long a_DEFECT { get; set; }

        [Column(Name = "Defect_b")]
        public long b_DEFECT { get; set; }

        [Column(Name = "Defect_c")]
        public long c_DEFECT { get; set; }

        [Column(Name = "Defect_d")]
        public long d_DEFECT { get; set; }

        [Column(Name = "Defect_e")]
        public long e_DEFECT { get; set; }
    }
}