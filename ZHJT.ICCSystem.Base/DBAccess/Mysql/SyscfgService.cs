using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZHJT.ICCSystem.Base.DBAccess.Mysql;
using ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity;

namespace ZHJT.ICCSystem.Base.DBAccess.Mysql
{
    public class SyscfgService
    {
        private MysqlHelper<SyscfgEntity> _mysqlHelper = new MysqlHelper<SyscfgEntity>();
        public List<SyscfgEntity> QueryAll()
        {
            return _mysqlHelper.TbQuery();
        }        
        
        public int InsertSyscfg(SyscfgEntity entity)
        {
            return _mysqlHelper.TbInsert(entity);
        }
    }
}
