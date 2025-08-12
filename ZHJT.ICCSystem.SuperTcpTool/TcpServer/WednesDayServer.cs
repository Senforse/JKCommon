using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SuperSocket.SocketBase;
using SuperSocket.SocketBase.Config;
using SuperSocket.SocketBase.Protocol;

namespace ZHJT.ICCSystem.SuperTcpTool.TcpServer
{
    public class WednesDayServer :AppServer<WednesDaySession,WednesDayRequestInfo>
    {
     
        public WednesDayServer()
            : base(new DefaultReceiveFilterFactory<WednesDayFilter, WednesDayRequestInfo>()) 
        {
        }
        public WednesDayServer(SessionHandler<WednesDaySession> NewSessionConnected, SessionHandler<WednesDaySession, CloseReason> SessionClosed)
    : base(new DefaultReceiveFilterFactory<WednesDayFilter, WednesDayRequestInfo>())
        {
            this.NewSessionConnected += NewSessionConnected;
            this.SessionClosed += SessionClosed;
        }



        protected override void OnStarted()
        {
            Console.WriteLine("The server started!");
        }
        protected override void OnStopped()
        {
            Console.WriteLine("The server stopped!");
        }





        //void MyServer_NewSessionConnected(WednesDaySession session)
        //{
        //    //连接成功
        //    Console.WriteLine("New session connected: " + session.SessionID);
        //}

        //void MyServer_SessionClosed(WednesDaySession session, CloseReason value)
        //{
           
        //    //连接断开
        //    Console.WriteLine("Session closed: " + session.SessionID + ", reason: " + value);
        //}
    }
}
