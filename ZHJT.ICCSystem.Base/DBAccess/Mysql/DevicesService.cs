using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity;

namespace ZHJT.ICCSystem.Base.DBAccess.Mysql
{
    public class DevicesService
    {

        private MysqlHelper<DeviceEntity> mysqlHelper = new MysqlHelper<DeviceEntity>();
        private readonly static object lockobj = new object();

        private static HashSet<DeviceEntity> devicesEntities = new HashSet<DeviceEntity>();
        //private HashSet<DeviceEntity> _devicesEntities { get { return devicesEntities; }set { devicesEntities = value; } }

        public  List<DeviceEntity> GetDevicesBySeries(int series) 
        {
            lock (lockobj)
            {
                List<DeviceEntity>  rList = new List<DeviceEntity>();    


                if (devicesEntities != null)
                {
                    rList = devicesEntities.Where<DeviceEntity>(x => x.DeviceGroupId == series).ToList();

                    if (rList.Count > 0) { return rList; }
                }

                rList= mysqlHelper.dbClient.Queryable<DeviceEntity>().Where(x => x.DeviceGroupId == series).ToList();
                  
                //可异步操作
                if (rList.Count > 0) {
                    devicesEntities.UnionWith(rList);   
                }

                return rList;
            }
        }

        public  List<DeviceGroupEntity>  GetServerInfoBySeries(List<int> series)
        {
            
            return mysqlHelper.dbClient.Queryable<DeviceGroupEntity>().Where(x => series.Contains(x.Id)).ToList();

        }

        public List<DeviceEntity> GetServerInfoByDeviceId(List<int> devices)
        {

            return mysqlHelper.dbClient.Queryable<DeviceEntity>().Where(x => devices.Contains(x.Id)).ToList();

        }

        public  List<DeviceGroupView>  GetSeriesInfoBySeriesNo(List<int> series)
        {
            return mysqlHelper.dbClient.Queryable<DeviceEntity>()
              .LeftJoin<DeviceGroupEntity>((d, dg) => d.DeviceGroupId == dg.Id)
              .Where((d,dg)=> series.Contains(d.DeviceGroupId))
              .Select((d, dg) => new DeviceGroupView
              {
                  DeviceId = d.Id,
                  DeviceName = d.Name,
                  SeriesName = dg.SeriesName,
                  WorkShopId = d.WorkShopId,
                  DeviceGroupId = dg.Id,
                  DeviceIP = d.IPCAddress
              }).ToList();

             
            
        }

        //public  void CombineEntity(DeviceEntity src, ref DeviceEntity dst)
        //{
        //    dst.Id = src.Id;
        //    dst.Name = src.Name;
        //    dst.DeviceGroupId = src.DeviceGroupId;
        //    dst.WorkShopId = src.WorkShopId;
        //    dst.IPCAddress = src.IPCAddress;
        //    dst.DeviceIP = src.DeviceIP;
        //    dst.DevicePort = src.DevicePort;
        //    dst.DeviceUserName = src.DeviceUserName;
        //    dst.DevicePassword = src.DevicePassword;
        //    dst.DeviceStatus = src.DeviceStatus;
        //    dst.DeviceVersion = src.DeviceVersion;
        //    dst.DeviceModel = src.DeviceModel;
        //    dst.DeviceMac = src.DeviceMac;
        //    dst.DeviceSerial = src.DeviceSerial;
        //    dst.DeviceFactory = src.DeviceFactory;
        //    dst.DeviceFactoryDate = src.DeviceFactoryDate;
        //    dst.DevicePurchaseDate = src.DevicePurchaseDate;    
        //}


           
        public void SaveDeviceConfig(int series, List<DeviceEntity> savelist)
        {
            //List<DeviceEntity> rl = mysqlHelper.dbClient.Queryable<DeviceEntity>().Where(x => x.DeviceGroupId == series).ToList();
            //int[] ids = new int[0];
            //if (rl!=null && rl.Count > 0)
            //{
            //   ids = rl.Select(x=>x.Id).ToArray();
            //}
            int[] ids = mysqlHelper.dbClient.Queryable<DeviceEntity>().Where(x => x.DeviceGroupId == series).Select(x => x.Id).ToArray();
            foreach (var item in savelist)
            {
               
                    int rout = 0;
                    if (ids.Contains(item.Id))
                    {

                        rout = mysqlHelper.TbUpdate(item);
                    }
                    else
                    {
                        rout = mysqlHelper.TbInsert(item);
                    }
                    if (rout <= 0)  
                    {
                        throw new Exception("SaveDeviceConfig 保存失败");
                    }
             
             
            }

        }
    }
}
