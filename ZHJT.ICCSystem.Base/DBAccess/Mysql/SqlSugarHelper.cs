using SqlSugar;
using System;
using System.Collections.Generic;
using System.Configuration;
using ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity;
using ZHJT.ICCSystem.Base.DBAccess.Mysql.EventArgs;
using DbType = SqlSugar.DbType;


namespace ZHJT.ICCSystem.Base.DBAccess.Mysql
{

    public static class SqlSugarHelper
    {
        private static SqlSugarScope _dbs;

        //private static ISqlSugarClient _hostoryDataDb;

        //private static SimpleClient<GrowthDataEntity> _growthDataClient;

        private static SimpleClient<AlarmEntity> _alarmClient;

        private static SimpleClient<DeviceGroupEntity> _deviceGroupClient;

        private static SimpleClient<DeviceEntity> _deviceClient;

        private static SimpleClient<VariableEntity> _variableClient;

        //private static SimpleClient<DeviceTypeEntity> _deviceTypeClient;

        //private static SimpleClient<WorkshopEntity> _workshopClient;

        private static SimpleClient<ThresholdalarmEntity> _thresholdAlarmClient;

        private static SimpleClient<DiameterWeightEntity> _diameterWeightClient;

        private static SimpleClient<LotInfoEntity> _lotInfoClient;

        //private static SimpleClient<HistoryGroupEntity> _historyGroupClient;

        //private static SimpleClient<HistoryGroupHeaderEntity> _historyGroupHeaderClient;

        private static SimpleClient<ParamConfigGroupHeaderEntity> _paramConfigGroupHeaderClient;

        private static SimpleClient<DevicerealPullCrystalDetailEntity> _devicerealPullCrystalDetailClient;

        private static SimpleClient<StationEntity> _stationClient;

        //private static SimpleClient<WorkTimeNodeEntity> _worktimeNodeClient;

        //private static SimpleClient<WorkTimeRecord> _worktimeRecordClient;

        //private static SimpleClient<AlarmLogEntity> _alarmLogClient;

        //private static SimpleClient<AlarmTypeEntity> _alarmTypeClient;

        //public static SimpleClient<GrowthDescription> _growthDescriptionClient;

        //public static SimpleClient<CcdImageEntity> _ccdImageClient;

        public static SimpleClient<FeedItemInfo> _FeedItemInfoClient;

        public static SimpleClient<FeedInfo> _FeedInfoClient;

        public static SimpleClient<BodyGrowthInfo> _BodyGrowthInfoClient;

        public static SimpleClient<BodyGrowthItem> _BodyGrowthItemClient;

        public static string DefaultDbAddress { get; set; } = "127.0.0.1";


        public static SqlSugarScope DbS
        {
            get
            {
                if (_dbs == null)
                {
                    _dbs = new SqlSugarScope(new List<ConnectionConfig>
                    {
                        new ConnectionConfig
                        {
                            ConfigId = 0,
                            //ConnectionString = string.Format("server={0};port=3306;user=jcDbAdmin;password=Admin404@jsjd; database=db_mcsgf;Allow User Variables=true;", DefaultDbAddress), 
                            //ConnectionString = string.Format("server=10.178.60.99;user=jks1;database=jktest;port=3306;password=Jk_test123;SslMode=None;", DefaultDbAddress),
                            ConnectionString =  ConfigurationManager.AppSettings["MysqlConnStr"],
                            DbType = DbType.MySql,
                            IsAutoCloseConnection = true,
                            InitKeyType = InitKeyType.Attribute
                        },
                        new ConnectionConfig
                        {
                            ConfigId = 1,
                            ConnectionString = string.Format("server={0};port=3306;user=jcDbAdmin;password=Admin404@jsjd; database=db_mcsgf_historydata;Allow User Variables=true;", DefaultDbAddress),
                            DbType = DbType.MySql,
                            IsAutoCloseConnection = true,
                            InitKeyType = InitKeyType.Attribute
                        }
                    }, delegate (SqlSugarClient db)
                    {
                        db.Aop.OnLogExecuting = delegate (string sql, SugarParameter[] pars)
                        {
                            OnLogExecuting(new SqlLogEventArgs(sql, pars));
                        };
                        db.Ado.IsDisableMasterSlaveSeparation = true;
                        db.Aop.OnError = delegate (SqlSugarException ex)
                        {
                            OnOnError(new SqlErrorEventArgs(ex));
                        };
                    });
                }
                return _dbs;
            }
        }

        public static ISqlSugarClient Db
        {
            get
            {
                return DbS.GetConnectionScope(0);
            }
        }

        //public static ISqlSugarClient Db_HistoryData
        //{
        //    get
        //    {
        //        if (_hostoryDataDb == null)
        //        {
        //            _hostoryDataDb = DbS.GetConnectionScope(1);
        //            _hostoryDataDb.CodeFirst.SplitTables().InitTables<HistoryDataSplitTable>();
        //        }
        //        return _hostoryDataDb;
        //    }
        //}

        //public static SimpleClient<GrowthDataEntity> GrowthDataClient
        //{
        //    get
        //    {
        //        return _growthDataClient ?? (_growthDataClient = new SimpleClient<GrowthDataEntity>(Db));
        //    }
        //}

        public static SimpleClient<AlarmEntity> AlarmClient
        {
            get
            {
                if (_alarmClient == null)
                {
                    _alarmClient = new SimpleClient<AlarmEntity>(Db);
                }
                return _alarmClient;
            }
        }

        public static SimpleClient<DeviceGroupEntity> DeviceGroupClient
        {
            get
            {
                return _deviceGroupClient ?? (_deviceGroupClient = new SimpleClient<DeviceGroupEntity>(Db));
            }
        }

        public static SimpleClient<DeviceEntity> DeviceClient
        {
            get
            {
                if (_deviceClient == null)
                {
                    _deviceClient = new SimpleClient<DeviceEntity>(Db);
                }
                return _deviceClient;
            }
        }

        //public static SimpleClient<VariableEntity> VariableClient
        //{
        //    get
        //    {
        //        return _variableClient ?? (_variableClient = new SimpleClient<VariableEntity>(Db));
        //    }
        //}

        //public static SimpleClient<DeviceTypeEntity> DeviceTypeClient
        //{
        //    get
        //    {
        //        return _deviceTypeClient ?? (_deviceTypeClient = new SimpleClient<DeviceTypeEntity>(Db));
        //    }
        //}

        //public static SimpleClient<WorkshopEntity> WorkShopClient
        //{
        //    get
        //    {
        //        return _workshopClient ?? (_workshopClient = new SimpleClient<WorkshopEntity>(Db));
        //    }
        //}

        public static SimpleClient<ThresholdalarmEntity> ThresholdAlarmClient
        {
            get
            {
                return _thresholdAlarmClient ?? (_thresholdAlarmClient = new SimpleClient<ThresholdalarmEntity>(Db));
            }
        }

        public static SimpleClient<DiameterWeightEntity> DiameterWeightClient
        {
            get
            {
                return _diameterWeightClient ?? (_diameterWeightClient = new SimpleClient<DiameterWeightEntity>(Db));
            }
        }

        public static SimpleClient<LotInfoEntity> LotInfoClient
        {
            get
            {
                return _lotInfoClient ?? (_lotInfoClient = new SimpleClient<LotInfoEntity>(Db));
            }
        }

        //public static SimpleClient<HistoryGroupEntity> HistoryGroupClient
        //{
        //    get
        //    {
        //        if (_historyGroupClient == null)
        //        {
        //            _historyGroupClient = new SimpleClient<HistoryGroupEntity>(Db);
        //        }
        //        return _historyGroupClient;
        //    }
        //}

        //public static SimpleClient<HistoryGroupHeaderEntity> HistoryGroupHeaderClient
        //{
        //    get
        //    {
        //        return _historyGroupHeaderClient ?? (_historyGroupHeaderClient = new SimpleClient<HistoryGroupHeaderEntity>(Db));
        //    }
        //}

        public static SimpleClient<ParamConfigGroupHeaderEntity> ParamConfigGroupHeaderClient
        {
            get
            {
                return _paramConfigGroupHeaderClient ?? (_paramConfigGroupHeaderClient = new SimpleClient<ParamConfigGroupHeaderEntity>(Db));
            }
        }

        public static SimpleClient<DevicerealPullCrystalDetailEntity> DevicerealPullCrystalDetailClient
        {
            get
            {
                if (_devicerealPullCrystalDetailClient == null)
                {
                    _devicerealPullCrystalDetailClient = new SimpleClient<DevicerealPullCrystalDetailEntity>(Db);
                }
                return _devicerealPullCrystalDetailClient;
            }
        }

        public static SimpleClient<StationEntity> StationClient
        {
            get
            {
                return _stationClient ?? (_stationClient = new SimpleClient<StationEntity>(Db));
            }
        }

        //public static SimpleClient<WorkTimeNodeEntity> WorktimeNodeClient
        //{
        //    get
        //    {
        //        return _worktimeNodeClient ?? (_worktimeNodeClient = new SimpleClient<WorkTimeNodeEntity>(Db));
        //    }
        //}

        //public static SimpleClient<WorkTimeRecord> WorktimeRecordClient
        //{
        //    get
        //    {
        //        return _worktimeRecordClient ?? (_worktimeRecordClient = new SimpleClient<WorkTimeRecord>(Db));
        //    }
        //}

        //public static SimpleClient<AlarmLogEntity> AlarmLogClient
        //{
        //    get
        //    {
        //        if (_alarmLogClient == null)
        //        {
        //            Db.CodeFirst.InitTables<AlarmLogEntity>();
        //            _alarmLogClient = new SimpleClient<AlarmLogEntity>(Db);
        //        }
        //        return _alarmLogClient;
        //    }
        //}

        //public static SimpleClient<AlarmTypeEntity> AlarmTypeClient
        //{
        //    get
        //    {
        //        if (_alarmTypeClient == null)
        //        {
        //            Db.CodeFirst.InitTables<AlarmTypeEntity>();
        //            _alarmTypeClient = new SimpleClient<AlarmTypeEntity>(Db);
        //        }
        //        return _alarmTypeClient;
        //    }
        //}

        //public static SimpleClient<GrowthDescription> GrowthDescriptionClient
        //{
        //    get
        //    {
        //        if (_growthDescriptionClient == null)
        //        {
        //            _growthDescriptionClient = new SimpleClient<GrowthDescription>(Db);
        //        }
        //        return _growthDescriptionClient;
        //    }
        //}

        //public static SimpleClient<CcdImageEntity> CcdImageClient
        //{
        //    get
        //    {
        //        if (_ccdImageClient == null)
        //        {
        //            Db.CodeFirst.InitTables<CcdImageEntity>();
        //            _ccdImageClient = new SimpleClient<CcdImageEntity>(Db);
        //        }
        //        return _ccdImageClient;
        //    }
        //}

        public static SimpleClient<FeedItemInfo> FeedItemInfoClient
        {
            get
            {
                if (_FeedItemInfoClient == null)
                {
                    Db.CodeFirst.InitTables<FeedItemInfo>();
                    _FeedItemInfoClient = new SimpleClient<FeedItemInfo>(Db);
                }
                return _FeedItemInfoClient;
            }
        }

        public static SimpleClient<FeedInfo> FeedInfoClient
        {
            get
            {
                if (_FeedInfoClient == null)
                {
                    Db.CodeFirst.InitTables<FeedInfo>();
                    _FeedInfoClient = new SimpleClient<FeedInfo>(Db);
                }
                return _FeedInfoClient;
            }
        }

        public static SimpleClient<BodyGrowthInfo> BodyGrowthInfoClient
        {
            get
            {
                if (_BodyGrowthInfoClient == null)
                {
                    Db.CodeFirst.InitTables<BodyGrowthInfo>();
                    _BodyGrowthInfoClient = new SimpleClient<BodyGrowthInfo>(Db);
                }
                return _BodyGrowthInfoClient;
            }
        }

        public static SimpleClient<BodyGrowthItem> BodyGrowthItemClient
        {
            get
            {
                if (_BodyGrowthItemClient == null)
                {
                    Db.CodeFirst.InitTables<BodyGrowthItem>();
                    _BodyGrowthItemClient = new SimpleClient<BodyGrowthItem>(Db);
                }
                return _BodyGrowthItemClient;
            }
        }

        public static event EventHandler<SqlLogEventArgs> LogExecuting;

        public static event EventHandler<SqlErrorEventArgs> OnError;

        private static void OnLogExecuting(SqlLogEventArgs e)
        {
            Console.WriteLine(e.Sql);
            EventHandler<SqlLogEventArgs> logExecuting = SqlSugarHelper.LogExecuting;
            if (logExecuting != null)
            {
                logExecuting(null, e);
            }
        }

        private static void OnOnError(SqlErrorEventArgs e)
        {
            Console.WriteLine(e.Message);
            EventHandler<SqlErrorEventArgs> onError = SqlSugarHelper.OnError;
            if (onError != null)
            {
                onError(null, e);
            }
        }
    }
}
