using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity
{
    [SugarTable("t_jk_variable")]
    [Serializable]
    public class VariableEntity
    {

        [SugarColumn(ColumnName = "Id", IsPrimaryKey = true, IsIdentity = false)]
        public int PiontId { get; set; }

        [SugarColumn(ColumnName = "Datatype")]
        public int Datatype { get; set; } 
        
        [SugarColumn(ColumnName = "CanWritten")]
        public int CanWritten { get; set; }

    }
}
