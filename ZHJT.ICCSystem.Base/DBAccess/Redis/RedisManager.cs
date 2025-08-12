using log4net;
using StackExchange.Redis;
using System.Configuration;


namespace ZHJT.ICCSystem.Base.DBAccess.Redis

{
    public class RedisManager
    {
        //private static readonly TxtLogListener log = new TxtLogListener(PublicData.DefaultLogPath, "RedisManager");
        private static readonly ILog log = LogManager.GetLogger(typeof(RedisManager));

        private readonly static object instanceObj = new object();
        public RedisClient _redisClient;
        public ConnectionMultiplexer _redisConnect;
        private static RedisManager _instance;

        private string def_connect_str;
        private int def_db;
        private string def_pw;

        public static RedisManager instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (instanceObj)
                    {
                        if (_instance == null)
                        {
                            _instance = new RedisManager();
                        }
                    }
                }
                return _instance;
            }
        }

        private RedisManager()
        {
            string redisServerAddr = ConfigurationManager.AppSettings["redisServer"];
            string redisPw = ConfigurationManager.AppSettings["redisPw"];
            string redisDB = ConfigurationManager.AppSettings["redisDB"];
            if (redisDB == null)
            {
                redisDB = "15";
            }
            _redisClient = RedisClient.instance;
            connectRedis(redisServerAddr, redisPw, int.Parse(redisDB));
        }

        public void connectRedis(string connStr, string pw, int db)
        {
            def_connect_str = connStr;
            def_pw = pw;
            def_db = db;
            _redisConnect = _redisClient.ConnectRedis(db, connStr, pw);
        }
        public void ReconnectRedis(string connStr, string pw, int db)
        {
            if (_redisConnect != null)
            {
                DisconnectRedis();
            }
            _redisConnect = _redisClient.ConnectRedis(db, connStr, pw);
        }
        public void ReconnectRedis()
        {

            if (_redisConnect != null)
            {
                DisconnectRedis();
            }
            _redisConnect = _redisClient.ConnectRedis(def_db, def_connect_str, def_pw);
        }


        public void DisconnectRedis()
        {
            if (_redisConnect != null)
            {
                _redisConnect.Close();
                _redisConnect.Dispose();
            }

        }

    }
}
