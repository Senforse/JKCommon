using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using SqlSugar;
using StackExchange.Redis;

namespace ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity
{
    [SugarTable("t_jk_alarm")]
    [Serializable]
    public class AlarmEntity
    {
        [SugarColumn(ColumnName = "Id", IsPrimaryKey = true, IsIdentity = false)]
        public int id { get; set; }

        [SugarColumn(ColumnName = "AlarmVarId")]
        public int AlarmVarId { get; set; }

        //[SugarColumn(ColumnName = "DisplayName")]
        //public string Name { get; set; }
        
        [SugarColumn(ColumnName = "DisplayName")]
        public string DisplayName { get; set; }
        
        [SugarColumn(ColumnName = "IsTwinkle")]
        public short IsTwinkle { get; set; }
        
        [SugarColumn(ColumnName = "Level")]
        public int Level { get; set; }
                
        [SugarColumn(ColumnName = "DeviceType")]
        public int DeviceType { get; set; }
                
        [SugarColumn(ColumnName = "Condition")]
        public string Condition { get; set; }
                
        [SugarColumn(ColumnName = "Color")]
        public string Color { get; set; }
        
        [SugarColumn(ColumnName = "Modes")]
        public string Modes { get; set; }
                
        [SugarColumn(ColumnName = "IsShow")]
        public short IsShow { get; set; }
                
        [SugarColumn(ColumnName = "IsShowInScreen")]
        public int IsShowInScreen { get; set; }
               
        [SugarColumn(ColumnName = "IsSpeech")]
        public short IsSpeech { get; set; }
               
        [SugarColumn(ColumnName = "Crystal")]
        public short Crystal { get; set; }
               
        [SugarColumn(ColumnName = "Recast")]
        public short Recast { get; set; }
               
        [SugarColumn(ColumnName = "Inspection")]
        public short Inspection { get; set; }

    }
        
}

