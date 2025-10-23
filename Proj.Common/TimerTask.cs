using Proj.Log;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proj.Common
{
    public class TimerTask
    {
        public static ConcurrentDictionary<Guid, TimerTask> AllTimers = new ConcurrentDictionary<Guid, TimerTask>();
        private System.Threading.Timer? timer = null;
        private int interval; // in milliseconds
        private Action taskAction;
        public int RunCount { get; private set; } = 0;
        public int MaxRunCount { get; set; } = -1;
        private bool IsRunning { get; set; } = false;
        public Guid Guid { get; set; } = Guid.NewGuid();

        public static TimerTask AddTask(int interval, Action action, bool startImmediately = true)
        {
            var timerTask = new TimerTask(interval, action);
            if (startImmediately)
            {
                timerTask.Start();
            }
            AllTimers.AddOrUpdate(timerTask.Guid, timerTask, (key, oldValue) => timerTask);
            return timerTask;
        }
        public TimerTask(int interval, Action action)
        {
            this.interval = interval;
            this.taskAction = action;
            AllTimers[Guid] = this;
        }
        public void Start()
        {
            if (timer == null)
            {
                timer = new System.Threading.Timer(TimerCallback, null, 0, interval);
            }
            IsRunning = true;
        }
        public void Stop()
        {
            if (timer != null)
            {
                timer.Dispose();
                timer = null;
            }
            IsRunning = false;
            AllTimers.TryRemove(Guid, out _);
        }

        /// <summary>
        /// 执行定时任务的回调方法
        /// </summary>
        /// <param name="state"></param>
        private void TimerCallback(object state)
        {
            try
            {
                if (RunCount >= MaxRunCount && MaxRunCount != -1)
                {
                    Logger.Instance.Info($"MaxRunCount({MaxRunCount}) reached,stop.");
                    Stop();
                }

                Logger.Instance.Info($"TimerTask {Guid} executing action.");
                taskAction?.Invoke();
                RunCount++;
            }
            catch (Exception ex)
            {
                Logger.Instance.Error($"TimerTask {Guid} encountered an error: {ex.Message}\n{ex.StackTrace}");
            }
            finally
            {
                Logger.Instance.Info($"TimerTask {Guid} completed action execution. Total runs: {RunCount}.");
            }
        }
    }
}
