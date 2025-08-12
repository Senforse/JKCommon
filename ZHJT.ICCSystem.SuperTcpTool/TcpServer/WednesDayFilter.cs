using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SuperSocket.Facility.Protocol;

namespace ZHJT.ICCSystem.SuperTcpTool.TcpServer
{
    internal class WednesDayFilter : FixedHeaderReceiveFilter<WednesDayRequestInfo>
    {
        //前四个字节为包头长度（headerSize）
        public WednesDayFilter() : base(4)
        {
        }

        //解析消息中长度
        protected override int GetBodyLengthFromHeader(byte[] header, int offset, int length)
        {
            var bodyLength = (int)header[offset + 2] * 256 + (int)header[offset + 3];
            return bodyLength;
        }

        //解析收到的数据
        protected override WednesDayRequestInfo ResolveRequestInfo(ArraySegment<byte> header, byte[] bodyBuffer, int offset, int length)
        {
            if (bodyBuffer == null) return null;

            var body = bodyBuffer.Skip(offset).Take(length).ToArray();

            var info = new WednesDayRequestInfo(header.ToArray(), body);
            return info;
        }
    }
}
