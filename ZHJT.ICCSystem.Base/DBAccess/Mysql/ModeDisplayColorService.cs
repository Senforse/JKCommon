using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZHJT.ICCSystem.Base.Common;
using ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity;

namespace ZHJT.ICCSystem.Base.DBAccess.Mysql
{
    public class ModeDisplayColorService
    {
        private MysqlHelper<ModedisplaycolorEntity> _mysqlHelper = new MysqlHelper<ModedisplaycolorEntity>();
        private MysqlHelper<ModedisplaycolorUcfEntity> _mysqlHelper2 = new MysqlHelper<ModedisplaycolorUcfEntity>();

        public List<ModedisplaycolorEntity> QueryAllDefault()
        {

            return _mysqlHelper.TbQuery();

            //List <teacher> list1 = db.SqlQuery<teacher>("select * from teacher where tsex=@tsex", new { tsex = "女" });
        }

        public int Insert(ModedisplaycolorEntity user)
        {

            return _mysqlHelper.TbInsert(user);

        }

        public int UpdatePwd(ModedisplaycolorEntity user)
        {
            return _mysqlHelper.TbUpdate(user);
        }

        public List<ModedisplaycolorEntity> QueryModeColorByLoginNameAndSeries(string loginName)
        {
            List<ModedisplaycolorEntity> rdata = QueryAllDefault();

            List<ModedisplaycolorUcfEntity> usercfg = QueryByLoginNameAndSeries(loginName);

            if (usercfg != null&&rdata!=null)
            {
                foreach (var item in usercfg)
                {
                    var tmp = rdata.Where(x => x.Id == item.ModeId).ToList();
                    if (tmp != null&&tmp.Count>0)
                    {
                        tmp.ToList().FirstOrDefault().ModeColor = item.ModeColor;
                        tmp.ToList().FirstOrDefault().ModeName = item.ModeName;


                    }
                    else
                    {
                        //throw new Exception($"用户配置的工艺模式ID{item.ModeId}不存在");
                        ModedisplaycolorEntity mode = new ModedisplaycolorEntity();
                        mode.Id = item.ModeId;
                        mode.ModeName = item.ModeName;
                        mode.ModeColor = item.ModeColor;
                        rdata.Add(mode);
                        try
                        {

                            Insert(mode);
                        }
                        catch (Exception ex) { Console.WriteLine("QueryModeColorByLoginNameAndSeries Insert error:"+ex.Message); }
                    }

                }
            }
            return rdata;
        }

        public List<ModedisplaycolorUcfEntity> QueryByLoginNameAndSeries(string loginName, int series)
        {
            return _mysqlHelper2.dbClient.Queryable<ModedisplaycolorUcfEntity>()
               .Where(x => x.LoginName.Equals(loginName) && x.SeriesId == series).ToList();
        }
       public List<ModedisplaycolorUcfEntity> QueryByLoginNameAndSeries(string loginName)
        {
            return _mysqlHelper2.dbClient.Queryable<ModedisplaycolorUcfEntity>()
               .Where(x => x.LoginName.Equals(loginName)).ToList();
        }

        public int InsertUcfModeColor(ModedisplaycolorUcfEntity ucf)
        {
            return _mysqlHelper2.TbInsert(ucf);
        }

        public void DeleteUcfModeColorByLoginnameSeries(string loginname,int series)
        {
            _mysqlHelper2.dbClient.Deleteable<ModedisplaycolorUcfEntity>().Where(x=>x.LoginName.Equals( loginname)&&x.SeriesId== series).ExecuteCommand();
        }
    }
}
