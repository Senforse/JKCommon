using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity
{

    [SugarTable("t_jk_diametersetconfig")]
    [Serializable]
    public class DiameterSetConfigEntity
    {
        [SugarColumn(ColumnName = "Id", IsPrimaryKey = true, IsIdentity = false)]
        public int Id { get; set; }
        [SugarColumn(ColumnName = "Name")]
        public string Name { get; set; }

        [SugarColumn(ColumnName = "SetValue")]
        public int SetValue { get; set; }

        [SugarColumn(ColumnName = "Ratio")]
        public float Ratio { get; set; }

        [SugarColumn(ColumnName = "BrokenRemoveLength")]
        public int BrokenRemoveLength { get; set; }

        [SugarColumn(ColumnName = "StopRemoveLength")]
        public int StopRemoveLength { get; set; }


        [SugarColumn(ColumnName = "CheckLength")]
        public int CheckLength { get; set; }

    }
}



