using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.TcpTool.Common
{
    internal class SendingQueuePool
    {
        private readonly int m_capacity = 50000;
        /// <summary>
        /// 重用池原数据
        /// </summary>
        private ConcurrentStack<PackageData> m_pool;

        /// <summary>
        /// 将对象池初始化为指定的大小
        /// </summary>
        /// <param name="capacity">最大数量该池可以容纳的SocketAsyncEventArgs对象</param>
        internal SendingQueuePool(int capacity)
        {
            m_pool = new ConcurrentStack<PackageData>();
            for (int i = 0; i < capacity; i++)
            {
                PackageData args = new PackageData();
                m_pool.Push(args);
            }
        }

        /// <summary>
        /// 将一个SocketAsyncEventArgs实例添加到池中
        /// </summary>
        /// <param name="item">SocketAsyncEventArgs实例添加到缓存池</param>
        private void Push(PackageData item)
        {
            if (item == null)
            {
                throw new ArgumentNullException("添加到SendingQueuePool的项目不能为空");
            }
            //lock (m_pool)
            //{
            if (m_pool.Count <= m_capacity)
                m_pool.Push(item);
            //}
        }

        /// <summary>
        /// 从池中移除一个SocketAsyncEventArgs实例并返回从缓存池中移除的对象
        /// </summary>
        /// <returns></returns>
        public PackageData SafePop()
        {
            //lock (m_pool)
            //{
            if (m_pool.TryPop(out PackageData item))
            {
                return item;
            }

            else
            {
                return new PackageData();

            }
            //}
        }

        /// <summary>
        /// 池中的SocketAsyncEventArgs实例的数量
        /// </summary>
        public int Count
        {
            get { return m_pool.Count; }
        }


        public void ReleaseSendingQueue(PackageData sending)
        {
            if (sending != null)
            {
                //lock (sending)
                //{
                // 如果 PackageData 使用了缓冲区或其他资源，需要显式释放它们
                // 例如：如果数据存储在 byte[] 中，可以使用 ArrayPool 来归还它们
                //if (sending.data != null)
                //{
                    // 如果使用 ArrayPool，归还 byte[] 缓冲区
                    //ArrayPool<byte>.Shared.Return(sending.data, clearArray: true);
                    sending.data = null;  // 确保不再持有对原始数据的引用
                    sending.length = 0;
                    sending.offset = 0;
                    sending.connectId = -1;
                    sending.remoteEndPoint = null;
                //}
                // 释放 PackageData 对象
                Push(sending);
                //}

            }
        }
    }
}
