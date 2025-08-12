using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZHJT.ICCSystem.Base.DBAccess.Mysql;
using SqlSugar;

namespace ZHJT.ICCSystem.Base.DBAccess.Mysql.EventArgs
{
    public class SqlLogEventArgs : System.EventArgs
    {
        private string _sql;

        private string _paramString;

        public string Sql
        {
            get
            {
                return _sql;
            }
        }

        public string ParamString
        {
            get
            {
                return _paramString;
            }
        }

        public SqlLogEventArgs(string sql, SugarParameter[] parameters)
        {
            _sql = sql;
            _paramString = SqlSugarHelper.Db.Utilities.SerializeObject(parameters.ToDictionary((SugarParameter it) => it.ParameterName, (SugarParameter it) => it.Value));
        }
    }
}
