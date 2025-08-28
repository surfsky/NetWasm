using System.Diagnostics;
using System.Runtime.InteropServices.JavaScript;

namespace NetWasm;

public static class Program
{
    /**程序入口点 */
    public static void Main()
    {
        ulong sum = 0;
        
        // 预热运行，计算前1000个斐波那契数
        foreach (var i in Fibonacci().Take(1000))
        {
            sum += i;
        }
        
        // 重置并开始性能测试
        sum = 0;
        var sw = Stopwatch.StartNew();
        
        // 计算前100000个斐波那契数并统计耗时
        foreach (var i in Fibonacci().Take(100000))
        {
            sum += i;
        }
        
        sw.Stop();
        Console.WriteLine($"Result:{sum}, Timespan:{sw.ElapsedTicks} Ticks");
        
        Console.WriteLine();
        
        // 测试WASI日期功能
        WasiDateTest.TestCurrentDate();
        WasiDateTest.TestPerformanceTiming();
        
        // 运行字符串辅助类测试
        StringHelperTest.RunAllTests();
    }
    
    /**生成斐波那契数列 */
    private static IEnumerable<ulong> Fibonacci()
    {
        ulong current = 1, next = 1;
        
        while (true)
        {
            yield return current;
            next = current + (current = next);
        }
    }
}