using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity
{
    [SugarTable("t_ExtAlarm_log")]
    [Serializable]
    public class ExtAlarmLogEntity
    {
   
        [SugarColumn(ColumnName = "MsgId", IsPrimaryKey = true, IsIdentity = false)]
        public string MsgId { get; set; }
        [SugarColumn(ColumnName = "DeviceId")]
        public int DeviceId { get; set; }
        [SugarColumn(ColumnName = "Workshop")]
        public int Workshop { get; set; }
        [SugarColumn(ColumnName = "AlarmVarId")]
        public int AlarmVarId { get; set; }
        [SugarColumn(ColumnName = "AlarmValue")]
        public string AlarmValue { get; set; }
        [SugarColumn(ColumnName = "ShowParas")]
        public string ShowParas { get; set; }
        [SugarColumn(ColumnName = "OperaterParas")]
        public string OperaterParas { get; set; }
        [SugarColumn(ColumnName = "Callback")]
        public string Callback { get; set; }
        [SugarColumn(ColumnName = "AlarmTime")]
        public DateTime AlarmTime { get; set; }
        [SugarColumn(ColumnName = "ReturnOperPara")]
        public string ReturnOperPara { get; set; }

        [SugarColumn(ColumnName = "CallbackTime")]
        public DateTime CallbackTime { get; set; }
        [SugarColumn(ColumnName = "ExtResponse")]
        public string ExtResponse { get; set; }

        
    }
}





