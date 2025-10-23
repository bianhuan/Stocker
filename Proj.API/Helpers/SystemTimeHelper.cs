using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Proj.API.Helpers
{
    public static class SystemTimeHelper
    {
        [StructLayout(LayoutKind.Sequential)]
        public struct SYSTEMTIME
        {
            public ushort Year;
            public ushort Month;
            public ushort DayOfWeek;
            public ushort Day;
            public ushort Hour;
            public ushort Minute;
            public ushort Second;
            public ushort Milliseconds;
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool SetSystemTime(ref SYSTEMTIME st);

        public static bool SetTime(DateTime localTime)
        {
            try
            {
                // 转换为 UTC
                DateTime utc = localTime.ToUniversalTime();

                SYSTEMTIME st = new SYSTEMTIME
                {
                    Year = (ushort)utc.Year,
                    Month = (ushort)utc.Month,
                    Day = (ushort)utc.Day,
                    Hour = (ushort)utc.Hour,
                    Minute = (ushort)utc.Minute,
                    Second = (ushort)utc.Second,
                    Milliseconds = (ushort)utc.Millisecond
                };

                return SetSystemTime(ref st);
            }
            catch
            {
                return false;
            }
        }





    }
}
