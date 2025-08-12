using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity
{
    [SugarTable("t_jk_ccdparamconfig")]
    [Serializable]
    public class CcdParasListEntity
    {
        [SugarColumn(ColumnName = "Id", IsPrimaryKey = true, IsIdentity = false)]
        public int Id { get; set; }

        [SugarColumn(ColumnName = "VarId")]
        public int VarId { get; set; }
        [SugarColumn(ColumnName = "DisplayName")]
        public string DisplayName { get; set; }


        [SugarColumn(ColumnName = "LanguageType")]
        public int LanguageType { get; set; }

    
    }
}






