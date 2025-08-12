using SuperSocket.SocketBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.SuperTcpTool.TcpServer
{
    public  class WednesDaySession : AppSession<WednesDaySession, WednesDayRequestInfo>
    {
        public int sessionID { set; get; }
    }
}
