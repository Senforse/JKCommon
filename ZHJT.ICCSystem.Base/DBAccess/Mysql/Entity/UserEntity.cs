using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity
{
    [SugarTable("t_user")]
    [Serializable]
    public class UserEntity
    {
        [SugarColumn(ColumnName = "UserCode", IsPrimaryKey = true, IsIdentity = false)]
        public string UserCode { get; set; }

        [SugarColumn(ColumnName = "UserName")]
        public string UserName { get; set; }

        [SugarColumn(ColumnName = "LoginName")]
        public string LoginName { get; set; }

        [SugarColumn(ColumnName = "NiceName")]
        public string NiceName { get; set; }

        [SugarColumn(ColumnName = "LoginPwd")]
        public string LoginPwd { get; set; }

        [SugarColumn(ColumnName = "IsFrozen")]
        public int IsFrozen { get; set; }

        [SugarColumn(ColumnName = "regDate", ColumnDataType = "DATETIME(3) ")]
        public DateTime regDate { get; set; }

        [SugarColumn(ColumnName = "IsAdmin")]
        public int IsAdmin { get; set; }
        


    }
}
