using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity;

namespace ZHJT.ICCSystem.Base.DBAccess.Mysql
{
    public class ThresholdalarmService
    {
        private MysqlHelper<ThresholdalarmEntity> _mysqlHelper = new MysqlHelper<ThresholdalarmEntity>();



        public List<ThresholdalarmEntity> QueryAll()
        {
            return _mysqlHelper.TbQuery();
        }

        public List<ThresholdalarmEntity> QueryEnableAll()
        {
            return _mysqlHelper.TbQuery().Where(x => x.Enable == 1).ToList();
        }

        public void MargeThresholdalarm(ThresholdalarmEntity entity)
        {

            var cfg = _mysqlHelper.dbClient.Queryable<ThresholdalarmEntity>().Where(x => x.AlarmVarId == entity.AlarmVarId).ToList().FirstOrDefault();
            if (cfg != null)
            {
                //Update;
                entity.Id = cfg.Id;
                UpdateThresholdalarm(entity);
            }
            else
            {
                AddThresholdalarm(entity);
            }
        }

        public void AddThresholdalarm(ThresholdalarmEntity entity)
        {
            _mysqlHelper.TbInsert(entity);
        }

        public void UpdateThresholdalarm(ThresholdalarmEntity entity)
        {
            _mysqlHelper.TbUpdate(entity);
        }
    }
}
