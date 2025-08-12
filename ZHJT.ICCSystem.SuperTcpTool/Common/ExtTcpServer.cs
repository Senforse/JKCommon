using SuperSocket.SocketBase.Config;
using SuperSocket.SocketBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZHJT.ICCSystem.SuperTcpTool.TcpServer;
using System.Data.Common;

using System.Collections.Concurrent;

using log4net;

namespace ZHJT.ICCSystem.SuperTcpTool.Common
{
    public class ExtTcpServer
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(ExtTcpServer));

        private ServerConfig Dconfig;
        private WednesDayServer appServer;
        public ConcurrentDictionary<string ,int> sessionDict = new ConcurrentDictionary<string, int>();
        private static int connectId = 0;

        public event Action<WednesDaySession> appSessionConnected;
        public event Action<WednesDaySession, string> appSessionClosed;
        public event Action<WednesDaySession, WednesDayRequestInfo> appNewRequestReceived;


        public ExtTcpServer(int maxConnections, int maxReqLength, int port)
        {
            InitializeServer(maxConnections, maxReqLength, port);
            appServer = new WednesDayServer(SessionConnected, SessionClosed);

            //移除请求处理方法的注册，因为它和命令不能同时被支持：
            appServer.NewRequestReceived -= OnReceived;
            appServer.NewRequestReceived += OnReceived;

            appServer.Setup(Dconfig);
            appServer.Start();

            //if (!appServer.Start())
            //{
            //    //txbReceive.AppendText("初始化服务失败" + '\n');
            //    return false;
            //}
            //return true;
        }

        public void InitializeServer(int maxConnections, int maxReqLength, int port)
        {

            Dconfig = new ServerConfig()
            {
                Name = "SuperSocketServer",
                ServerTypeName = "SuperSocketServer",
                ClearIdleSession = false, //60秒执行一次清理90秒没数据传送的连接
                ClearIdleSessionInterval = 60,
                IdleSessionTimeOut = 90,
                MaxRequestLength = maxReqLength, // 10000, //最大包长度
                Ip = "Any",
                Port = port,
                MaxConnectionNumber = maxConnections,//10000,//最大允许的客户端连接数目
            };

        }

        private void SessionConnected(WednesDaySession appSession)
        {
            sessionDict.TryAdd(appSession.SessionID, connectId++);

            if (appSessionConnected != null)
            {
                appSessionConnected(appSession);
            }
        }


        private void SessionClosed(WednesDaySession appSession, CloseReason reason)
        {
            sessionDict.TryRemove(appSession.SessionID,out int value);

            if (appSessionClosed != null)
            {
                appSessionClosed(appSession, reason.ToString());
            }
        }

        private void OnReceived(WednesDaySession appSession, WednesDayRequestInfo appRequestInfo)
        {
            if (appNewRequestReceived != null)
            {
                appNewRequestReceived(appSession, appRequestInfo);

            }
        }

        protected bool sendData(int connectId, byte[] msg)
        {
            if (appServer != null && appServer.State == ServerState.Running && msg.Length > 0)
            {
                string sid = sessionDict.FirstOrDefault(x => x.Value == connectId).Key;
                if (string.IsNullOrEmpty(sid))
                {
                    log.Error($"发送失败，找不到对应{connectId}的连接");
                    return false;
                }

                var session = appServer.GetSessionByID(sid);
                if (session.Connected)
                {

                    session.Send(msg, 0, msg.Length);
                }

                return true;
            }
            return false;
        }

        public bool SessionConnected(string sessionID)
        {
            return appServer.GetSessionByID(sessionID).Connected;
        }


        public int GetSessionConnectId(string sessionID)
        {
            int connectId = 0;
            sessionDict.TryGetValue(sessionID, out connectId);
            return connectId;
        }
    }
}
