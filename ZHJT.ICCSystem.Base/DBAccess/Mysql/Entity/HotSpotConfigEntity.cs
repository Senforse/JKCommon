using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity
{

    [SugarTable("t_jk_hotspotconfig")]
    [Serializable]
    public class HotSpotConfigEntity
    {
        [SugarColumn(ColumnName = "Id", IsPrimaryKey = true, IsIdentity = false)]
        public int Id { get; set; }
        [SugarColumn(ColumnName = "Name")]
        public string Name { get; set; }

        [SugarColumn(ColumnName = "Size")]
        public int Size { get; set; }

        [SugarColumn(ColumnName = "StopTime")]
        public float StopTime { get; set; }

        [SugarColumn(ColumnName = "StopWeight")]
        public int StopWeight { get; set; }



    }
}





