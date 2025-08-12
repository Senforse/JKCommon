using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.Base.DBAccess.Redis
{
    public class RedisService
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(RedisService));
        private static readonly string UI_POINTS_KEY_PREFIX = "UIPoints";

        private RedisManager redisManager;


        private static RedisService _instance;
        private static readonly object lockobj = new object();
        public static RedisService instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (lockobj)
                    {
                        if (_instance == null)
                        {

                            _instance = new RedisService();
                        }
                    }
                }

                return _instance;
            }
        }
        private RedisService()
        {
            redisManager = RedisManager.instance;
        }

        public Dictionary<int, object> GetUIPointsDataFromRedis(int deviceId)
        {


            Dictionary<int, object> keyValuePairs =

            redisManager._redisClient.dbClient.HashGetAll(UI_POINTS_KEY_PREFIX + deviceId.ToString()).ToDictionary(x => int.Parse(x.Name), x => (object)x.Value);

            return keyValuePairs;
        }

    }
}
