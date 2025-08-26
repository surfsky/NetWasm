using System;
using System.Runtime.InteropServices;

namespace NetWasm
{
    /// <summary>
    /// WASI日期测试类
    /// </summary>
    public class WasiDateTest
    {
        /// <summary>
        /// 测试获取当前日期和时间
        /// </summary>
        public static void TestCurrentDate()
        {
            Console.WriteLine("=== WASI 日期时间测试 ===");
            
            // 获取当前UTC时间
            DateTime utcNow = DateTime.UtcNow;
            Console.WriteLine($"UTC时间: {utcNow:yyyy-MM-dd HH:mm:ss}");
            
            // 获取本地时间
            DateTime localNow = DateTime.Now;
            Console.WriteLine($"本地时间: {localNow:yyyy-MM-dd HH:mm:ss}");
            
            // 获取时间戳
            long timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            Console.WriteLine($"Unix时间戳: {timestamp}");
            
            // 获取毫秒时间戳
            long timestampMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            Console.WriteLine($"Unix毫秒时间戳: {timestampMs}");
            
            // 测试日期格式化
            Console.WriteLine($"格式化日期: {utcNow:dddd, MMMM dd, yyyy}");
            Console.WriteLine($"ISO 8601格式: {utcNow:yyyy-MM-ddTHH:mm:ssZ}");
            
            // 测试日期计算
            DateTime tomorrow = utcNow.AddDays(1);
            Console.WriteLine($"明天日期: {tomorrow:yyyy-MM-dd}");
            
            // 获取当前年月日
            Console.WriteLine($"当前年份: {utcNow.Year}");
            Console.WriteLine($"当前月份: {utcNow.Month}");
            Console.WriteLine($"当前日期: {utcNow.Day}");
            Console.WriteLine($"星期几: {utcNow.DayOfWeek}");
            
            Console.WriteLine("=== 测试完成 ===");
        }
        
        /// <summary>
        /// 测试性能计时
        /// </summary>
        public static void TestPerformanceTiming()
        {
            Console.WriteLine("\n=== 性能计时测试 ===");
            
            var startTime = DateTime.UtcNow;
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            
            // 模拟一些计算工作
            int sum = 0;
            for (int i = 0; i < 1000000; i++)
            {
                sum += i;
            }
            
            stopwatch.Stop();
            var endTime = DateTime.UtcNow;
            
            Console.WriteLine($"计算结果: {sum}");
            Console.WriteLine($"开始时间: {startTime:HH:mm:ss.fff}");
            Console.WriteLine($"结束时间: {endTime:HH:mm:ss.fff}");
            Console.WriteLine($"耗时(DateTime): {(endTime - startTime).TotalMilliseconds:F3} ms");
            Console.WriteLine($"耗时(Stopwatch): {stopwatch.ElapsedMilliseconds} ms");
            Console.WriteLine($"耗时(Ticks): {stopwatch.ElapsedTicks} ticks");
        }
    }
}