using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using ZHJT.ICCSystem.Base.DBAccess.Mysql.Client;
using ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity;


namespace ZHJT.ICCSystem.Base.DBAccess.Mysql
{
    public class AlarmService
    {
        private MysqlHelper<AlarmEntity> _mysqlHelper = new MysqlHelper<AlarmEntity>();
        private MysqlHelper<ExtAlarmLogEntity> mysqlHelper2 = new MysqlHelper<ExtAlarmLogEntity>();
        //private MysqlHelper<AlarmCfgExtEntity> _mysqlHelper2 = new MysqlHelper<AlarmCfgExtEntity>();
        //private MysqlHelper<ThresholdalarmEntity> _mysqlHelper3 = new MysqlHelper<ThresholdalarmEntity>();

        /// <summary>
        /// 添加外部报警日志
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public int AddExtAlarmLog(ExtAlarmLogEntity entity)
        {
            return mysqlHelper2.TbInsert(entity);
        }
        public ExtAlarmLogEntity QueryExtAlarmLogByMid(string mid)
        {
            return mysqlHelper2.TbQuery().Where(x => x.MsgId == mid).FirstOrDefault();
        }
        public int UpdateExtAlarmLog(ExtAlarmLogEntity entity)
        {
            return mysqlHelper2.dbClient.Updateable<ExtAlarmLogEntity>(entity).UpdateColumns(it => new { it.ReturnOperPara,it.CallbackTime,it.ExtResponse }).ExecuteCommand();

            //var result = db.Updateable(updateObj).UpdateColumns(it => new { it.Name, it.CreateTime }).ExecuteCommand();
        }

        /// <summary>
        /// 查询本地报警列表
        /// </summary>
        /// <returns></returns>
        public List<AlarmEntity> QueryAll()
        {
            return _mysqlHelper.TbQuery();
        } 
        
        public List<AlarmAllCfgEntity> QueryAllCfgByDeviceType(int deviceType)
        {
            return _mysqlHelper.dbClient.Queryable<AlarmAllCfgEntity>().Where(x => x.DeviceType == deviceType).ToList();
        }
        public void MergeLocalAlarm(AlarmEntity entity)
        {
            var cfg = _mysqlHelper.dbClient.Queryable<AlarmEntity>().Where(x => x.AlarmVarId == entity.AlarmVarId).ToList().FirstOrDefault();
            if (cfg != null)
            {
                //Update;
                entity.id = cfg.id;
                //UpdateThresholdalarm(entity);
                _mysqlHelper.dbClient.Updateable<AlarmEntity>(entity).ExecuteCommand();
            }
            else
            {
                //AddThresholdalarm(entity);
                int maxid = _mysqlHelper.dbClient.Queryable<AlarmEntity>().Where(x => x.DeviceType == entity.DeviceType).Max(x => x.id);
                entity.id = maxid + 1;
                _mysqlHelper.dbClient.Insertable<AlarmEntity>(entity).ExecuteCommand();
            }
        }


        public void MergeThresholdAlarm(ThresholdalarmEntity entity)
        {
            var cfg = _mysqlHelper.dbClient.Queryable<ThresholdalarmEntity>().Where(x => x.AlarmVarId == entity.AlarmVarId).ToList().FirstOrDefault();
            if (cfg != null)
            {
                //Update;
                entity.Id = cfg.Id;
                //UpdateThresholdalarm(entity);
                _mysqlHelper.dbClient.Updateable<ThresholdalarmEntity>(entity).ExecuteCommand();
            }
            else
            {
                //AddThresholdalarm(entity);
                int maxid = _mysqlHelper.dbClient.Queryable<ThresholdalarmEntity>().Where(x => x.DeviceType == entity.DeviceType).Max(x => x.Id);
                entity.Id = maxid + 1;
                _mysqlHelper.dbClient.Insertable<ThresholdalarmEntity>(entity).ExecuteCommand();
            }
        }
        public List<AlarmAllCfgView> QueryByDeviceType( int deviceType)
        {
            return _mysqlHelper.dbClient.Queryable<AlarmEntity>().Where(x => x.DeviceType == deviceType)
                .LeftJoin<AlarmAllCfgEntity>((a, ac) => a.AlarmVarId == ac.AlarmVarId)
                .Select((a, ac) => new AlarmAllCfgView {
                    DeviceType = a.DeviceType,
                    AlarmVarId = a.AlarmVarId,
                    AlarmTypeId = 1,
                    DisplayName = a.DisplayName,
                    Condition = a.Condition,
                    Color = a.Color,
                    Level = a.Level,
                    Modes = a.Modes,
                    bLJShow =ac.bLJShow,
                    bLJPopUp =ac.bLJPopUp,
                    bFTShow =ac.bFTShow,
                    bFTPopUp =ac.bFTPopUp,
                    bYCShow =ac.bYCShow,
                    bYCPopUp =ac.bYCPopUp,
                    bJCShow =ac.bJCShow,
                    bJCPopUp =ac.bJCPopUp,
                    bBeep =ac.bBeep,
                    bRun =ac.bRun,
                    bManual =ac.bManual,
                    bCcdShow =ac.bCcdShow,
                    AlarmInterval =ac.AlarmInterval,
                    Twinkle =ac.Twinkle

                }).ToList();
        }



        public int[] QueryAllAlarmVarId()
        {
            //return _mysqlHelper.dbClient.Queryable<AlarmEntity>().Select(x=>x.AlarmVarId).ToArray();
            var q1 = _mysqlHelper.dbClient.Queryable<AlarmEntity>().Select(x => new { id = x.AlarmVarId });
            var q2 = _mysqlHelper.dbClient.Queryable<AlarmCfgExtEntity>().Select(x => new { id = x.AlarmVarId });
            var q3 = _mysqlHelper.dbClient.Queryable<ThresholdalarmEntity>().Select(x => new { id = x.AlarmVarId });

            return  _mysqlHelper.dbClient.UnionAll(q1,q2,q3).Select(x=>x.id).ToArray();

            ////SqlSugarCore 5.1.4.147-preview14 及以上 完美支持匿名对象 请升级
            //var q1 = db.Queryable<Order>().Select(it => new { id = it.Uid });//select结构要一样
            //var q2 = db.Queryable<Order>().Select(it => new { id = it.Uid });
            //db.UnionAll(q1, q2).ToList();

            ////SqlSugarCore 5.1.4.147-preview14 及以下
            //var q1 = db.Queryable<Order>().Select(it => (object)new { id = it.Uid });
            //var q2 = db.Queryable<Order>().Select(it => (object)new { id = it.Uid });
            //db.UnionAll(q1, q2).Select<Order>().ToList();

        }

        ///---外部报警配置表----///
        public void MargeAlarmExtCfg(AlarmCfgExtEntity entity)
        {

            var cfg =   _mysqlHelper.dbClient.Queryable<AlarmCfgExtEntity>().Where(x=>x.AlarmVarId==entity.AlarmVarId).ToList().FirstOrDefault();
            if (cfg != null)
            {
                //Update;
                entity.Id = cfg.Id;
                UpdateAlarmCfgExt(entity);
            }
            else
            {
                AddAlarmCfgExt(entity);
            }
        }

        public void AddAlarmCfgExt(AlarmCfgExtEntity entity)
        {
            _mysqlHelper.dbClient.Insertable(entity).ExecuteCommand();
        }

        public void UpdateAlarmCfgExt(AlarmCfgExtEntity entity)
        {
            _mysqlHelper.dbClient.Updateable(entity).ExecuteCommand();  
        }
        public List<AlarmCfgExtEntity> QuaryAlarmCfgAll()
        {
            return  _mysqlHelper.dbClient.Queryable<AlarmCfgExtEntity>().ToList();
        }
        public List<AlarmCfgExtEntity> QuaryAlarmCfgByids(List<int> aids)
        {
            return _mysqlHelper.dbClient.Queryable<AlarmCfgExtEntity>().Where(x => aids.Contains(x.AlarmVarId) ).ToList();
        }
        public List<AlarmAllCfgView> QuaryAlarmCfgByDeviceType(int deviceType)
        {
            //return _mysqlHelper.dbClient.Queryable<AlarmCfgExtEntity>().Where(x => x.DeviceType == deviceType).ToList();
            return _mysqlHelper.dbClient.Queryable<AlarmCfgExtEntity>().Where(x => x.DeviceType == deviceType)
               .LeftJoin<AlarmAllCfgEntity>((a, ac) => a.AlarmVarId == ac.AlarmVarId)
               .Select((a, ac) => new AlarmAllCfgView
               {
                   DeviceType = a.DeviceType,
                   AlarmVarId = a.AlarmVarId,
                   AlarmTypeId = 3,
                   DisplayName = a.DisplayName,
                   Condition = "",
                   Color = a.Color,
                   Level = a.Level,
                   Modes = a.AlarmModes,
                   bLJShow = ac.bLJShow,
                   bLJPopUp = ac.bLJPopUp,
                   bFTShow = ac.bFTShow,
                   bFTPopUp = ac.bFTPopUp,
                   bYCShow = ac.bYCShow,
                   bYCPopUp = ac.bYCPopUp,
                   bJCShow = ac.bJCShow,
                   bJCPopUp = ac.bJCPopUp,
                   bBeep = ac.bBeep,
                   bRun = ac.bRun,
                   bManual = ac.bManual,
                   bCcdShow = ac.bCcdShow,
                   AlarmInterval = ac.AlarmInterval,
                   Twinkle = ac.Twinkle

               }).ToList();
        }

        public List<AlarmAllCfgView> QuaryThresholdAlarmAllByDeviceType(int deviceType)
        {
            //return _mysqlHelper.dbClient.Queryable<ThresholdalarmEntity>().Where(x => x.DeviceType == deviceType).ToList();

            return _mysqlHelper.dbClient.Queryable<ThresholdalarmEntity>().Where(x => x.DeviceType == deviceType)
                .LeftJoin<AlarmAllCfgEntity>((a, ac) => a.AlarmVarId == ac.AlarmVarId)
                .Select((a, ac) => new AlarmAllCfgView
                {
                    DeviceType = a.DeviceType,
                    AlarmVarId = a.AlarmVarId,
                    AlarmTypeId = 2,
                    DisplayName = a.DisplayName,
                    Condition = a.Expression,
                    Color = a.Color,
                    Level = a.AlarmLevel,
                    Modes = a.Modes,
                    bLJShow = ac.bLJShow,
                    bLJPopUp = ac.bLJPopUp,
                    bFTShow = ac.bFTShow,
                    bFTPopUp = ac.bFTPopUp,
                    bYCShow = ac.bYCShow,
                    bYCPopUp = ac.bYCPopUp,
                    bJCShow = ac.bJCShow,
                    bJCPopUp = ac.bJCPopUp,
                    bBeep = ac.bBeep,
                    bRun = ac.bRun,
                    bManual = ac.bManual,
                    bCcdShow = ac.bCcdShow,
                    AlarmInterval = ac.AlarmInterval,
                    Twinkle = ac.Twinkle

                }).ToList();

        }

        public void MergeAlarmAllCfg(AlarmAllCfgEntity entity)
        {
            var cfg = _mysqlHelper.dbClient.Queryable<AlarmAllCfgEntity>().Where(x => x.AlarmVarId == entity.AlarmVarId).ToList().FirstOrDefault();
            if (cfg != null)
            {
                //Update;
                entity.cid = cfg.cid;
                //UpdateThresholdalarm(entity);
                _mysqlHelper.dbClient.Updateable<AlarmAllCfgEntity>(entity).ExecuteCommand();
            }
            else
            {
                //AddThresholdalarm(entity);
                entity.cid = Guid.NewGuid().ToString();
                _mysqlHelper.dbClient.Insertable<AlarmAllCfgEntity>(entity).ExecuteCommand();
            }
        }

        public void DIAlarmAllcfg(List<AlarmAllCfgEntity> alarmAll)
        {
            //_mysqlHelper.dbClient.Deleteable<AlarmAllCfgEntity>(alarmAll);          
            //foreach (AlarmAllCfgEntity entity in alarmAll)
            //{
            //    entity.cid = Guid.NewGuid().ToString();
            //    _mysqlHelper.dbClient.Insertable<AlarmAllCfgEntity>(entity).ExecuteCommand();
            //}                  

            var result = _mysqlHelper.dbClient.Ado.UseTran(() =>
            {
                _mysqlHelper.dbClient.DbMaintenance.TruncateTable<AlarmAllCfgEntity>();
                _mysqlHelper.dbClient.Insertable(alarmAll).ExecuteCommand();
                //_mysqlHelper.dbClient.Fastest<AlarmAllCfgEntity>().BulkCopy(alarmAll);
            });

            if (!result.IsSuccess)
            {
                // ⚠️ 异常日志或抛出错误
                Console.WriteLine("事务失败: " + result.ErrorMessage);
                throw new Exception("DIAlarmAllcfg报警配置写入失败", result.ErrorException);
            }

        }

        public void DIAlarm(List<AlarmEntity> alarm1)
        {
           

            var result = _mysqlHelper.dbClient.Ado.UseTran(() =>
            {
                _mysqlHelper.dbClient.DbMaintenance.TruncateTable<AlarmEntity>();
                _mysqlHelper.dbClient.Insertable(alarm1).ExecuteCommand();
                //_mysqlHelper.dbClient.Fastest<AlarmEntity>().BulkCopy(alarm1);
            });

            if (!result.IsSuccess)
            {
                // ⚠️ 异常日志或抛出错误
                Console.WriteLine("事务失败: " + result.ErrorMessage);
                throw new Exception("DIAlarm报警配置写入失败" + result.ErrorMessage, result.ErrorException);
            }
        }

        public void DIThresholdAlarm(List<ThresholdalarmEntity> alarm2)
        {

            if (alarm2 == null || alarm2.Count == 0)
            {
                Console.WriteLine("警告：传入数据为空，跳过写入");
                return;
            }

            var result = _mysqlHelper.dbClient.Ado.UseTran(() =>
            {
                _mysqlHelper.dbClient.DbMaintenance.TruncateTable<ThresholdalarmEntity>();
                _mysqlHelper.dbClient.Insertable(alarm2).ExecuteCommand();
                //_mysqlHelper.dbClient.Fastest<ThresholdalarmEntity>().BulkCopy(alarm2);
            });

            if (!result.IsSuccess)
            {
                // ⚠️ 异常日志或抛出错误
                Console.WriteLine("事务失败: " + result.ErrorMessage);
                throw new Exception("DIThresholdAlarm报警配置写入失败" + result.ErrorMessage, result.ErrorException);
            }
        }

        public void DIAlarmCfgExtAlarm(List<AlarmCfgExtEntity> alarm3)
        {
            //_mysqlHelper.dbClient.DbMaintenance.TruncateTable<AlarmCfgExtEntity>();
            //_mysqlHelper.dbClient.Fastest<AlarmCfgExtEntity>().BulkCopy(alarm3);
            if (alarm3 == null || alarm3.Count == 0)
            {
                Console.WriteLine("警告：传入数据为空，跳过写入");
                return;
            }
            var result = _mysqlHelper.dbClient.Ado.UseTran(() =>
            {
                _mysqlHelper.dbClient.DbMaintenance.TruncateTable<AlarmCfgExtEntity>(); // 清空表
                _mysqlHelper.dbClient.Insertable(alarm3).ExecuteCommand();
                //_mysqlHelper.dbClient.Fastest<AlarmCfgExtEntity>().BulkCopy(alarm3);    // 批量插入
            });

            if (!result.IsSuccess)
            {
                // ⚠️ 异常日志或抛出错误
                Console.WriteLine("事务失败: " + result.ErrorMessage);
                throw new Exception("DIAlarmCfgExtAlarm报警配置写入失败" + result.ErrorMessage, result.ErrorException);
            }
        }


    }

}
