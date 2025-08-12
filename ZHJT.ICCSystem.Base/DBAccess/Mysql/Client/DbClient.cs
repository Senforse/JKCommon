using SqlSugar;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.Base.DBAccess.Mysql.Client
{
    public static class DbClient
    {
        // 单例 SqlSugarClient
        private static readonly Lazy<SqlSugarClient> _db = new Lazy<SqlSugarClient>(() =>
        {
            string defaultconn = "server=10.178.60.99;user=jks1;database=jktest;port=3306;password=Jk_test123";
            string MysqlConnStr = ConfigurationManager.AppSettings["MysqlConnStr"];
            if (!string.IsNullOrEmpty(MysqlConnStr))
            {
                defaultconn = MysqlConnStr;
            }

            var db = new SqlSugarClient(new ConnectionConfig
            {

                ConnectionString = defaultconn, // 连接字符串
                DbType = DbType.MySql, // 数据库类型
                IsAutoCloseConnection = true, // 自动关闭连接
                InitKeyType = InitKeyType.Attribute // 启用实体映射
                
            });

            // 配置日志打印（可选）
            //db.Aop.OnLogExecuting = (sql, pars) =>
            //{
            //    Console.WriteLine(sql); // 输出 SQL
            //};

            return db;
        });

        // 提供 SqlSugarClient 实例
        public static SqlSugarClient Instance => _db.Value;


    }
}
