using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity
{
    [SugarTable("t_jk_sys_cfg")]
    [Serializable]
    public class SyscfgEntity
    {
        [SugarColumn(ColumnName = "uid", IsPrimaryKey = true, IsIdentity = false)]
        public string uid { get; set; }

        [SugarColumn(ColumnName = "cfgname")]
        public string cfgname { get; set; }

        [SugarColumn(ColumnName = "cfgvalue")]
        public string cfgvalue { get; set; }

        [SugarColumn(ColumnName = "cfgremark")]
        public string cfgremark { get; set; }  
        
        [SugarColumn(ColumnName = "cfgtype")]
        public int cfgtype { get; set; }

        




    }
}
