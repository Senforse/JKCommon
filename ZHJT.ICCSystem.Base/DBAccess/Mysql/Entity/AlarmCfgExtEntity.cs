using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity
{
    [SugarTable("t_jk_externalalarm")]
    [Serializable]
    public class AlarmCfgExtEntity
    {
        

        [SugarColumn(ColumnName = "Id", IsPrimaryKey = true, IsIdentity = true)]
        public int Id { get; set; }
        [SugarColumn(ColumnName = "AlarmVarId")]
        public int AlarmVarId { get; set; }
        [SugarColumn(ColumnName = "DisplayName")]
        public string DisplayName { get; set; }
        [SugarColumn(ColumnName = "IsTwinkle")]
        public short IsTwinkle { get; set; }
        [SugarColumn(ColumnName = "Level")]
        public int Level { get; set; }
        [SugarColumn(ColumnName = "Color")]
        public string Color { get; set; } 
        [SugarColumn(ColumnName = "AlarmModes")]
        public string AlarmModes { get; set; }

        //[SugarColumn(ColumnName = "IsShow")]
        //public short IsShow { get; set; }
        //[SugarColumn(ColumnName = "IntervalTime")]
        //public int IntervalTime { get; set; }
        [SugarColumn(ColumnName = "DeviceType")]
        public int DeviceType { get; set; }


    }
}