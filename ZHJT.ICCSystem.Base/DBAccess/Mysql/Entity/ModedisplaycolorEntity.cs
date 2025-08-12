using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity
{
    [SugarTable("t_jk_modedisplaycolor")]
    [Serializable]
    public class ModedisplaycolorEntity
    {
        [SugarColumn(ColumnName = "Id", IsPrimaryKey = true, IsIdentity = false)]
        public int Id { get; set; }
        [SugarColumn(ColumnName = "ModeColor")]
        public string ModeColor { get; set; }  
        [SugarColumn(ColumnName = "ModeName")]
        public string ModeName { get; set; }


    }
}
