
using System;
using System.Collections.Generic;

namespace ZHJT.ICCSystem.Protol.Common
{
    // 协议格式 示例：55 dataLen data AA
    // 含义		中文含义	占用字节
    // head		数据头  		1		
    // dataLen	数据长度		4
    // data		数据			N
    // tail		数据尾		1

    public class PackageFormat
    {
        // 接收数据
        private readonly List<Byte> pkgData = new List<Byte>();
        static public readonly int pkgMinLen = 7;
        static public readonly int pkgHeadLen = 6;

        // 构造函数
        public PackageFormat()
        {
        }

        ~PackageFormat()
        {
            pkgData.Clear();
        }

        public int GetMinLen()
        {
            return pkgMinLen;
        }

        // 添加数据
        public void AddData(Byte[] bData)
        {
            pkgData.AddRange(new List<Byte>(bData));
        }

        // 清空数据
        public void ClearData()
        {
            pkgData.Clear();
        }

        // 删除数据
        public void DeleteData(int nCount)
        {
            pkgData.RemoveRange(0, nCount);
        }

        // 获取数据大小
        public int GetSize()
        {
            return pkgData.Count;
        }

        // 获取索引数据
        public Byte GetData(int nPos)
        {
            return pkgData[nPos];
        }

        // 获取数据帧地址
        public Byte[] GetData(int nPos, int nCount)
        {
            return pkgData.GetRange(nPos + pkgHeadLen, nCount).ToArray();   
        }

        public Byte[] GetFrameData()
        {
            return pkgData.GetRange(pkgHeadLen, GetFrameDataLen()).ToArray();
        }

        // 获取数据帧数据长度
        public int GetFrameDataLen()
        {
            if(pkgData.Count == 0)
            {
                return 0;
            }

            int n1 = GetData(1) << 24;
            int n2 = GetData(2) << 16;
            int n3 = GetData(3) << 8;
            int n4 = GetData(4);

            return n1 + n2 + n3 + n4;
        }

        //获取长度位校验值
        public byte GetCheckSum()
        {
            int n1 = GetData(1);
            int n2 = GetData(2);
            int n3 = GetData(3);
            int n4 = GetData(4);

            int iSum = n1 + n2 + n3 + n4;
            iSum %= 0x100;
            return (byte)(iSum);
        }
        // 获取数据帧长度
        public int GetFrameLen()
        {
            return GetFrameDataLen() + pkgMinLen;
        }

        // 去除冗余数据
        public void RemoveRedundance()
        {
            while (pkgData.Count != 0 && pkgData[0] != 0x55)
            {
                pkgData.RemoveAt(0);
                //continue;
            }
        }

        // 是否有完整包数据
        public bool HaveHolePackage()
        {
            // 去除冗余数据
            RemoveRedundance();

            // 是否大于最小尺寸
            if ( GetSize() < pkgMinLen )
            {
                return false;
            }

            //数据长度校验位
            if (GetCheckSum() != GetData(5))
            {
                pkgData.RemoveRange(0, 6);
                return false;
            }

            // 数据长度是否合法
            if ( GetSize() < GetFrameLen())
            {
                return false;
            }
         

            // 数据尾是否正确
            if ( GetData(GetSize() - 1)!= 0xAA)
            {
                return false;
            }

            return true;
        }

        public void DeleteFrame()
        {
            if( pkgData.Count == 0 )
            {
                return;
            }

            DeleteData(GetFrameLen());
        }
    }
}
