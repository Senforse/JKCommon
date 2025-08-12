using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity
{
    [SugarTable("t_ccd_Paras")]
    [Serializable]
    public class CcdParasEntity
    {
        [SugarColumn(ColumnName = "uid", IsPrimaryKey = true, IsIdentity = false)]
        public string Uid { get; set; }
        [SugarColumn(ColumnName = "LoginName")]
        public string LoginName { get; set; }
        [SugarColumn(ColumnName = "ParasConf")]
        public string ParasConf { get; set; } 


        [SugarColumn(ColumnName = "ParasMode")]
        public string ParasMode { get; set; }
        
        [SugarColumn(ColumnName = "UpdateDate")]
        public DateTime UpdateDate { get; set; }


    }
}


