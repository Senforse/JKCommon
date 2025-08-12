using Google.Protobuf;
using System;
using System.Buffers;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ZHJT.ICCSystem.Protol.Common;

namespace ZHJT.ICCSystem.Protol
{
    public class PackageBuild_Base
    {
        /// <summary>
        /// 创建数据包
        /// </summary>
        /// <param name="pkgGuid">数据包guid</param>
        /// <param name="userGuid">用户guid</param>
        /// <param name="opt">数据包类型</param>
        /// <param name="message">数据包内容</param>
        /// <returns></returns>
        //public static byte[] BuildPackage(string pkgGuid, string userGuid, PkgOpt opt, IMessage message)
        //{

        //    Package package = new Package();

        //    package.Guid = System.Guid.NewGuid().ToString();
        //    package.UserGuid = ByteString.CopyFromUtf8( userGuid );
        //    package.Opt = opt;

        //    // 设置数据
        //    switch (opt)
        //    {
        //        case PkgOpt.Sys:
        //            package.Sys = ((PkgSys)message);
        //            break;
        //        case PkgOpt.SysConf:
        //            package.SysConf = ((PkgSysConf)message);
        //            break;
        //        case PkgOpt.Callback:
        //            package.Callback = ((PkgCallBack)message);
        //            break;
        //        case PkgOpt.Publish:
        //            package.Publish = ((PkgPublish)message);
        //            break;
        //        case PkgOpt.RunConfig:
        //            package.RunConf = ((PkgRunConf)message);
        //            break;
        //        default:
        //            return null; 
        //    }

        //    byte[] bytesPackage = package.ToByteArray();
        //    // 创建数据内存块---总是报错
        //    byte[] newData = new byte[bytesPackage.Length + 6];

        //    // 头部标识
        //    newData[0] = 0x55;
        //    newData[bytesPackage.Length + 6 - 1] = 0xAA;

        //    // 网络字节序数据长度
        //    byte[] dataLenHost = BitConverterExtend.GetBytes_Network(bytesPackage.Length);
        //    // 拷贝网络字节序数据长度
        //    //Buffer.BlockCopy(newData, 1, dataLenHost, 0, dataLenHost.Length);
        //    Buffer.BlockCopy(dataLenHost, 0, newData, 1, dataLenHost.Length);

        //    // 拷贝数据包数据
        //    Buffer.BlockCopy(bytesPackage, 0, newData, 5, bytesPackage.Length);

        //    return newData;
        //}

        // 校验和  返回一个字节
        public static byte CheckSum(byte[] buf, int start, int end)
        {
            int iSum = 0;
            for (int i = start; i <= end; i++)
            {
                iSum += buf[i];
            }

            iSum %= 0x100;   //也可以&0xff
            return (byte)iSum;
        }


        public static byte[] BuildPackage(string pkgGuid, string userGuid,  PkgOpt opt, IMessage message)
        {
            Package package = new Package
            {
                Guid = pkgGuid,
                UserGuid = userGuid,
                Opt = opt
            };

            // 赋值操作
            switch (opt)
            {
                case PkgOpt.Sys:
                    package.Sys = (PkgSys)message;
                    break;
                case PkgOpt.SysConf:
                    package.SysConf = (PkgSysConf)message;
                    break;
                case PkgOpt.Operate:
                    package.Operate = (PkgOperate)message;
                    break;
                case PkgOpt.Publish:
                    package.Publish = (PkgPublish)message;
                    break;
                case PkgOpt.RunConfig:
                    package.RunConf = (PkgRunConf)message;
                    break;
                default:
                    return null;
            }

            byte[] bytesPackage = package.ToByteArray();
            int totalLength = bytesPackage.Length + 7;

            // 使用 ArrayPool 分配数组
            byte[] newData = ArrayPool<byte>.Shared.Rent(totalLength);

            try
            {
                // 填充数组
                newData[0] = 0x55;
                newData[totalLength - 1] = 0xAA;

                byte[] dataLenHost = BitConverterExtend.GetBytes_Network(bytesPackage.Length);
                Buffer.BlockCopy(dataLenHost, 0, newData, 1, dataLenHost.Length);

                // 计算校验和
                newData[5] = CheckSum(newData, 1, 4);

                // 拷贝信息数据
                Buffer.BlockCopy(bytesPackage, 0, newData, 6, bytesPackage.Length);

                // 仅返回实际使用的部分
                byte[] result = new byte[totalLength];
                Array.Copy(newData, result, totalLength);
                return result;
            }
            finally
            {
                // 释放数组回缓冲池
                ArrayPool<byte>.Shared.Return(newData);
            }
        }
    }
}





