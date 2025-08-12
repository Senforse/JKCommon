using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity;

namespace ZHJT.ICCSystem.Base.DBAccess.Mysql
{
    public class VariableService
    {

        private MysqlHelper<VariableEntity> _mysqlHelper = new MysqlHelper<VariableEntity>();
        private MysqlHelper<VariableBaseEntity> _mysqlHelper2 = new MysqlHelper<VariableBaseEntity>();
        public List<VariableEntity> QueryAll()
        {
            return _mysqlHelper.TbQuery();
        }

        public int InsertSyscfg(VariableEntity entity)
        {
            return _mysqlHelper.TbInsert(entity);
        }


        public VariableBaseEntity QueryVarBaseById(int id)
        {
            return _mysqlHelper2.dbClient.Queryable<VariableBaseEntity>().Where(x=>x.PiontId==id).ToList().FirstOrDefault();
        }

        public List<VariableBaseEntity> QueryBaseAll()
        {
            return _mysqlHelper2.TbQuery();
        }
    }
}
