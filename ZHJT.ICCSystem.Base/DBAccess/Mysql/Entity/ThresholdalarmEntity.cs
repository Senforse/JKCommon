using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity
{
    [SugarTable("t_jk_thresholdalarm")]
    [Serializable]
    public class ThresholdalarmEntity
    {
        [SugarColumn(ColumnName = "Id", IsPrimaryKey = true, IsIdentity = false)]
        public int Id { get; set; }

        [SugarColumn(ColumnName = "AlarmVarId")]
        public int AlarmVarId { get; set; }

        [SugarColumn(ColumnName = "Name")]
        public string DisplayName { get; set; }

        [SugarColumn(ColumnName = "DeviceType")]
        public int DeviceType { get; set; }

        [SugarColumn(ColumnName = "Expression")]
        public string Expression { get; set; }

        [SugarColumn(ColumnName = "Modes")]
        public string Modes { get; set; }

        [SugarColumn(ColumnName = "Enable")]
        public short Enable { get; set; }

        [SugarColumn(ColumnName = "StayTime")]
        public int StayTime { get; set; }

        [SugarColumn(ColumnName = "AlarmLevel")]
        public int AlarmLevel { get; set; }

        [SugarColumn(ColumnName = "Color")]
        public string Color { get; set; }

        [SugarColumn(IsIgnore = true)]
        public List<int> ModeList
        {
            get
            {
                if (!string.IsNullOrEmpty(Modes))
                {
                    return Modes.Split(',').ToList().ConvertAll<int>(int.Parse);
                }
                return new List<int>();
            }
        }
    }
}




