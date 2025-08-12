using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity;

namespace ZHJT.ICCSystem.Base.DBAccess.Mysql
{
    public class HotSpotConfigService
    {

        private MysqlHelper<HotSpotConfigEntity> mysqlHelper = new MysqlHelper<HotSpotConfigEntity>();
        private readonly static object lockobj = new object();

        public List<HotSpotConfigEntity> QueryHotSpotConfigAll()
        {
            return mysqlHelper.TbQuery();
        }

        public void SaveDiameterConfig(List<HotSpotConfigEntity> savelist)
        {
            int[] ids = mysqlHelper.dbClient.Queryable<DeviceEntity>().Select(x => x.Id).ToArray();

            foreach (var item in savelist)
            {
                if (ids.Contains(item.Id))
                {
                    mysqlHelper.TbUpdate(item);
                }
                else
                {
                    mysqlHelper.TbInsert(item);
                }
            }
        }


        //public  List<DeviceGroupView>  GetSeriesInfoBySeriesNo(List<int> series)
        //{
        //    return mysqlHelper.dbClient.Queryable<DeviceEntity>()
        //      .LeftJoin<DeviceGroupEntity>((d, dg) => d.DeviceGroupId == dg.Id)
        //      .Where((d,dg)=> series.Contains(d.DeviceGroupId))
        //      .Select((d, dg) => new DeviceGroupView
        //      {
        //          DeviceId = d.Id,
        //          DeviceName = d.Name,
        //          SeriesName = dg.SeriesName,
        //          WorkShopId = d.WorkShopId,
        //          DeviceGroupId = dg.Id,
        //          DeviceIP = d.IPCAddress
        //      }).ToList();



        //}
    }
}
