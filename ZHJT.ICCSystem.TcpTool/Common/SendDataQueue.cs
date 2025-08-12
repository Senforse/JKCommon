using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.TcpTool.Common
{
    internal class SendDataQueue : ProductConsumeQueue<PackageData>
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(SendDataQueue));

        private Action<PackageData> action;
        public SendDataQueue() : base() { }

        public SendDataQueue( Action<PackageData> item,int boundedCapacity = 1000) : base(boundedCapacity) { this.action = item; }
      


    }
}
