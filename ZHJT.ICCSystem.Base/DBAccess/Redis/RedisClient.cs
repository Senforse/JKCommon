using log4net;
//using MySqlX.XDevAPI.Common;
using StackExchange.Redis;
using System;
using System.Diagnostics;
using System.IO;
using System.Threading;

namespace ZHJT.ICCSystem.Base.DBAccess.Redis
{
    public class RedisClient
    {
        //private static readonly TxtLogListener log = new TxtLogListener(PublicData.DefaultLogPath, "RedisClient");
        private readonly static ILog log = LogManager.GetLogger(typeof(RedisClient));

        // 配置Redis连接字符串，例如: localhost:6379  
        public string redisConnectionString = "localhost:6379";
        public IDatabase dbClient;
        public ISubscriber subScriber;
        public ISubscriber Subscriber => subScriber;
        public IDatabase Db => dbClient;


        private static RedisClient _instance;
        private static readonly object instanceObj = new object();
        public static RedisClient DefaultClient => instance;
        public static RedisClient instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (instanceObj)
                    {
                        if (_instance == null)
                        {
                            _instance = new RedisClient();
                        }
                    }
                }
                return _instance;
            }
        }

        public ConnectionMultiplexer ConnectRedis(int dbno, string conn, string pw)
        {
            ConnectionMultiplexer redis;
            //var configurationOptions = ConfigurationOptions.Parse("localhost:6379,password=mySecretPassword");
            try
            {
                redisConnectionString = string.IsNullOrEmpty(conn) ? redisConnectionString : conn;
                if (!string.IsNullOrEmpty(pw))
                {
                    redisConnectionString = redisConnectionString + ",password=" + pw;
                }

                var configurationOptions = ConfigurationOptions.Parse(redisConnectionString);
                configurationOptions.AbortOnConnectFail = false; // 连接失败时不中止，后台重试

                // 创建ConnectionMultiplexer实例，这是与Redis服务器的连接  
                //ConnectionMultiplexer redis = ConnectionMultiplexer.Connect(redisConnectionString);
                //Console.WriteLine($"thread {Thread.CurrentThread.ManagedThreadId}---调用堆栈{Environment.StackTrace}");
                redis = ConnectionMultiplexer.Connect(configurationOptions);

                // 获取数据库对象，通常使用0号数据库  
                dbClient = redis.GetDatabase(dbno);
                subScriber = redis.GetSubscriber();

                redis.ConnectionRestored += Redis_ConnectionRestored;
                redis.InternalError += Redis_InternalError;

                // 现在你可以使用db对象执行Redis命令了  
                //string value = db.StringGet("mykey");
                log.Info("Redis is connected !");

                return redis;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.StackTrace);
                //netstat - ano > C:\netstat.log
                ProcessStartInfo startInfo = new ProcessStartInfo("netstat", "/ano")
                {
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using (Process process = Process.Start(startInfo))
                {
                    using (StreamReader reader = process.StandardOutput)
                    {
                        string result = reader.ReadToEnd();
                        Console.WriteLine(result);
                        log.Fatal("连接Redis失败！" + result, ex);
                    }
                }


                return null;
            }

        }

        public void DisconnectRedis(ConnectionMultiplexer redis)
        {
            if (redis != null)
            {

                redis.Close();
                redis.Dispose();
                log.Info("Redis is Disconnected !");
            }

        }
        private void Redis_InternalError(object sender, InternalErrorEventArgs e)
        {
            log.Error($"内部错误 Redis {e.EndPoint} InternalError !", e.Exception);
        }

        private void Redis_ConnectionRestored(object sender, ConnectionFailedEventArgs e)
        {
            log.Warn("连接恢复 Redis connection is restored ! ConnectionType " + e.ConnectionType);


        }
    }
}
