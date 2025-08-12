using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using log4net;

namespace ZHJT.ICCSystem.TcpTool.Common
{
    public class ProductConsumeQueue<T> : IDisposable
    {
        private readonly static ILog log = LogManager.GetLogger(typeof(ProductConsumeQueue<T>));

        private readonly BlockingCollection<T> _queue;
        private CancellationTokenSource _cts = new CancellationTokenSource();
        private int capacity = 1000;
        private readonly int _maxRetryCount = 3;
        private readonly int _retryDelayMs = 1000;
        //private Action<T> _foo;
        private Task _consumerTask;
        private DateTime _lastConsumeTime;
        private int timeoutMilliseconds = 1500;

        public ProductConsumeQueue() : this(1000) { }

        public ProductConsumeQueue(int boundedCapacity = 1000)
        {
            _queue = new BlockingCollection<T>(boundedCapacity);
            capacity = boundedCapacity;

        }
        public ProductConsumeQueue(Action<T> foo, int boundedCapacity = 1000)
        {
            _queue = new BlockingCollection<T>(boundedCapacity);
            capacity = boundedCapacity;
            //_foo = foo;
            Start(foo);
            StartWatchdog(TimeSpan.FromSeconds(10), foo);
        }


        public void Add(T item)
        {
            _queue.Add(item, _cts.Token);

        }

        public T Take()
        {
            return _queue.Take();
        }

        public bool TryTake(out T item, int millisecondsTimeout = 1000)
        {
            return _queue.TryTake(out item, millisecondsTimeout, _cts.Token);
        }

        public bool TryAdd(T item, int millisecondsTimeout = 1000)
        {
            return _queue.TryAdd(item, millisecondsTimeout, _cts.Token);
        }

        public int QueueCount
        {
            get { return _queue.Count; }
        }
        public void Start(Action<T> ConsumeFunc)
        {
            // 使用 GetConsumingEnumerable 自动阻塞并在 CompleteAdding 后退出循环


            _consumerTask = Task.Factory.StartNew(() =>
            {

                try
                {
                    foreach (var item in _queue.GetConsumingEnumerable(_cts.Token))
                    {
                        try
                        {
                            _lastConsumeTime = DateTime.UtcNow;  // 更新时间戳
                            ConsumeFunc(item);

                            //Thread thread = new Thread(() =>
                            //{
                            //    try
                            //    {
                            //        ConsumeFunc(item);
                            //    }
                            //    catch (ThreadAbortException ex)
                            //    {
                            //        Thread.ResetAbort(); // 取消异常传播
                            //        log.Fatal($"消费任务被强制中断: {ex.Message}");
                            //    }
                            //    catch (Exception ex)
                            //    {
                            //        log.Fatal($"消费任务异常: {ex}");
                            //    }
                            //});

                            //thread.IsBackground = true;
                            //thread.Start();

                            //bool completed = thread.Join(timeoutMilliseconds);
                            //if (!completed)
                            //{
                            //    log.Error($"消费超时 > {timeoutMilliseconds}ms，强制中止");
                            //    thread.Abort(); // 强制中止
                            //}

                        }
                        catch (Exception ex)
                        {
                            log.Fatal($"{typeof(T)} ProductConsumeQueue ConsumeFunc 异常{ex.Message},{ex.StackTrace}");

                        }

                    }

                }
                catch (OperationCanceledException ex)
                {
                    log.Fatal($"{typeof(T)} ProductConsumeQueue停止",ex);
                }
                catch (Exception ex)
                {

                    log.Fatal($"{typeof(T)} ProductConsumeQueue处理数据异常: {ex}");
                }


            }, _cts.Token, TaskCreationOptions.LongRunning | TaskCreationOptions.DenyChildAttach, TaskScheduler.Default);
        }

        private Timer _watchdogTimer;

        public void StartWatchdog(TimeSpan interval, Action<T> consumeFunc)
        {
            _watchdogTimer = new Timer(_ =>
            {
                try
                {
                    if (_consumerTask == null || _consumerTask.IsCompleted || _consumerTask.IsCanceled || _consumerTask.IsFaulted)
                    {
                        log.Warn($"{typeof(T)} 消费者任务异常退出，准备重启。");

                        // 重启消费线程
                        _cts = new CancellationTokenSource();
                        Start(consumeFunc);
                    }
                    //else
                    //{
                    //    // 检查是否长时间未消费（队列可能卡住）
                    //    var idle = DateTime.UtcNow - _lastConsumeTime;
                    //    if (idle > TimeSpan.FromMinutes(5))
                    //    {
                    //        log.Warn($"{typeof(T)} 消费任务已空闲 {idle.TotalSeconds} 秒，可能已卡死");
                    //    }
                    //}
                }
                catch (Exception ex)
                {
                    log.Fatal($"监控消费任务时发生异常：{ex.Message}", ex);
                }

            }, null, TimeSpan.Zero, interval);
        }


        public void Stop()
        {
            // 触发取消，通知生产者停止
            _cts.Cancel();
            // 通知消费者不再添加数据
            _queue.CompleteAdding();

            // 等待所有任务完成
            //try
            //{
            //    Task.WaitAll(_producers.Concat(_consumers).ToArray());
            //}
            //catch (AggregateException)
            //{
            //    // 忽略取消引发的异常
            //}
        }
        public void Dispose()
        {
            Stop();
        }

        //public abstract void ConsumeFunc(T item);
        public Task GetConusmeTask()
        {
            return _consumerTask;
        }
    }
}
