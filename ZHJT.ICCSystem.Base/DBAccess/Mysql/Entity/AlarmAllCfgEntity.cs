using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity
{
    [SugarTable("t_alarm_all_cfg")]
    [Serializable]
    public class AlarmAllCfgEntity
    {
        [SugarColumn(ColumnName = "cid", IsPrimaryKey = true, IsIdentity = false)]
        public string cid { get; set; }
        [SugarColumn(ColumnName = "AlarmVarId")]
        public int AlarmVarId { get; set; }
        [SugarColumn(ColumnName = "DeviceType")]
        public int DeviceType { get; set; }
        [SugarColumn(ColumnName = "bLJShow")]
        public int bLJShow { get; set; }
        [SugarColumn(ColumnName = "bLJPopUp")]
        public int bLJPopUp { get; set; }
        [SugarColumn(ColumnName = "bFTShow")]
        public int bFTShow { get; set; }
        [SugarColumn(ColumnName = "bFTPopUp")]
        public int bFTPopUp { get; set; }
        [SugarColumn(ColumnName = "bYCShow")]
        public int bYCShow { get; set; }
        [SugarColumn(ColumnName = "bYCPopUp")]
        public int bYCPopUp { get; set; }
        [SugarColumn(ColumnName = "bJCShow")]
        public int bJCShow { get; set; }
        [SugarColumn(ColumnName = "bJCPopUp")]
        public int bJCPopUp { get; set; }
        [SugarColumn(ColumnName = "bBeep")]
        public int bBeep { get; set; }
        [SugarColumn(ColumnName = "bRun")]
        public int bRun { get; set; }
        [SugarColumn(ColumnName = "bManual")]
        public int bManual { get; set; }
        [SugarColumn(ColumnName = "bCcdShow")]
        public int bCcdShow { get; set; }
        [SugarColumn(ColumnName = "AlarmInterval")]
        public int AlarmInterval { get; set; }
        [SugarColumn(ColumnName = "Twinkle")]
        public int Twinkle { get; set; }

    }
}




