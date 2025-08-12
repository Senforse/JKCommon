using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.Base.DBAccess.Mysql.EventArgs
{
    public class SqlErrorEventArgs : System.EventArgs
    {
        public string Sql { get; private set; }

        public string Message { get; private set; }

        public SqlErrorEventArgs(SqlSugarException sqlSugarException)
        {
            Sql = sqlSugarException.Sql;
            Message = sqlSugarException.Message;
        }
    }
}
