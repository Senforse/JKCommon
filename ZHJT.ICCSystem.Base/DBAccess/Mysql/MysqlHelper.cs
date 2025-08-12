using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using log4net;
using SqlSugar;
using ZHJT.ICCSystem.Base.DBAccess.Mysql.Client;

namespace ZHJT.ICCSystem.Base.DBAccess.Mysql
{
    public class MysqlHelper<T> where T : class, new()  //限定T为引用类型
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(MysqlHelper<T>));

        private string defaultconn = ConfigurationManager.AppSettings["MysqlConnStr"];
        //private string defaultconn = "server=10.178.60.99;user=jks1;database=jktest;port=3306;password=Jk_test123";
        private static readonly object lockHelper = new object();
        public  SqlSugarClient dbClient { get; private set; }
        public MysqlHelper()
        {
            try
            {
                //string MysqlConnStr = ConfigurationManager.AppSettings["MysqlConnStr"];
                //if (!string.IsNullOrEmpty(MysqlConnStr))
                //{
                //    defaultconn = MysqlConnStr;
                //}

                //dbClient = new SqlSugarClient(new ConnectionConfig()
                //{

                //    ConnectionString = defaultconn, // 数据库连接字符串
                //    DbType = DbType.MySql, // 数据库类型
                //    IsAutoCloseConnection = true, // 自动关闭数据库连接
                //    InitKeyType = InitKeyType.Attribute // 从实体特性中读取主键自增列信息 InitKeyType.SystemTable
                //});

                dbClient = DbClient.Instance;
            }
            catch (Exception ex)
            {

               log.Fatal($"与数据库建立链接时发生异常 {ex}");
            }
            
        }
        public MysqlHelper(string connstr)
        {

            if (string.IsNullOrEmpty(connstr))
            {
                connstr = defaultconn;
            }
            defaultconn = connstr;
            dbClient = new SqlSugarClient(new ConnectionConfig()
            {
                
                ConnectionString = connstr, // 数据库连接字符串
                DbType = DbType.MySql, // 数据库类型
                IsAutoCloseConnection = true, // 自动关闭数据库连接
                InitKeyType = InitKeyType.Attribute // 从实体特性中读取主键自增列信息 InitKeyType.SystemTable
            });
        }

        public List<T> TbQuery()
        {
            try
            {
                using (var db = new SqlSugarClient(new ConnectionConfig()
                {
                    ConnectionString = defaultconn, // 数据库连接字符串
                    DbType = DbType.MySql, // 数据库类型
                    IsAutoCloseConnection = true, // 自动关闭数据库连接
                    InitKeyType = InitKeyType.Attribute // 从实体特性中读取主键自增列信息 InitKeyType.SystemTable
                }))
                {
                    return db.Queryable<T>().ToList();
                }
                //return dbClient.Queryable<T>().ToList();
            }
            catch (Exception ex)
            {
                log.Fatal(ex);
                return new List<T>();

            }

        }

        public int TbInsert(T obj, string connstr = null)
        {
            lock (lockHelper)
            {
                try
                {
                    using (var db = new SqlSugarClient(new ConnectionConfig()
                    {
                        ConnectionString = connstr?? defaultconn, // 数据库连接字符串
                        DbType = DbType.MySql, // 数据库类型
                        IsAutoCloseConnection = true, // 自动关闭数据库连接
                        InitKeyType = InitKeyType.Attribute // 从实体特性中读取主键自增列信息 InitKeyType.SystemTable
                    }))
                    {
                        return db.Insertable(obj).ExecuteCommand();
                    }
                    //return dbClient.Insertable(obj).ExecuteCommand();
                }
                catch (Exception ex)
                {

                    log.Fatal(ex);
                    return -1;
                }
            }
            
        }

        public int TbUpdate(T obj, string connstr = null)
        {
            lock (lockHelper)
            {
                try
                {

                    return dbClient.Updateable(obj).ExecuteCommand();
                }
                catch (Exception ex)
                {
                    log.Fatal(ex);
                    return -1;
                }
            }
        }



        ////插入
        //Db.Insertable(new Student() { SchoolId = 1, DisplayName = "jack" }).ExecuteCommand();

        ////更新
        //Db.Updateable(new Student() { Uid = 1, SchoolId = 2, DisplayName = "jack2" }).ExecuteCommand();

        ////删除
        //Db.Deleteable<Student>().Where(it => it.Uid == 1).ExecuteCommand();

        //public async Task<bool> AddAsync(TEntity model)
        //{
        //    var i = await Task.Run(() => db.Insertable(model).ExecuteCommand());
        //    //返回的i是long类型,这里你可以根据你的业务需要进行处理
        //    return i > 0;
        //}

    }
}
