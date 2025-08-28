using System;

namespace NetWasm
{
    /// <summary>
    /// 字符串辅助类测试
    /// </summary>
    public static class StringHelperTest
    {
        /// <summary>
        /// 运行所有字符串辅助类测试
        /// </summary>
        public static void RunAllTests()
        {
            Console.WriteLine("\n=== 字符串辅助类测试 ===");
            
            TestReverse();
            TestCaseConversion();
            TestTrim();
            TestLength();
            TestNullOrEmpty();
            TestContains();
            TestReplace();
            TestSubstring();
            TestJoin();
            
            Console.WriteLine("=== 字符串测试完成 ===");
        }

        /// <summary>
        /// 测试字符串反转
        /// </summary>
        private static void TestReverse()
        {
            Console.WriteLine("\n--- 测试字符串反转 ---");
            
            string test1 = "Hello World";
            string result1 = StringHelper.Reverse(test1);
            Console.WriteLine($"原字符串: {test1}");
            Console.WriteLine($"反转结果: {result1}");
            Console.WriteLine($"预期结果: dlroW olleH");
            Console.WriteLine($"测试结果: {(result1 == "dlroW olleH" ? "通过" : "失败")}");
            
            // 测试空字符串
            string result2 = StringHelper.Reverse("");
            Console.WriteLine($"空字符串反转: '{result2}' (应为空)");
        }

        /// <summary>
        /// 测试大小写转换
        /// </summary>
        private static void TestCaseConversion()
        {
            Console.WriteLine("\n--- 测试大小写转换 ---");
            
            string test = "Hello World";
            string upper = StringHelper.ToUpperCase(test);
            string lower = StringHelper.ToLowerCase(test);
            
            Console.WriteLine($"原字符串: {test}");
            Console.WriteLine($"转大写: {upper}");
            Console.WriteLine($"转小写: {lower}");
            Console.WriteLine($"大写测试: {(upper == "HELLO WORLD" ? "通过" : "失败")}");
            Console.WriteLine($"小写测试: {(lower == "hello world" ? "通过" : "失败")}");
        }

        /// <summary>
        /// 测试去除空格
        /// </summary>
        private static void TestTrim()
        {
            Console.WriteLine("\n--- 测试去除空格 ---");
            
            string test = "  Hello World  ";
            string result = StringHelper.Trim(test);
            
            Console.WriteLine($"原字符串: '{test}'");
            Console.WriteLine($"去除空格: '{result}'");
            Console.WriteLine($"测试结果: {(result == "Hello World" ? "通过" : "失败")}");
        }

        /// <summary>
        /// 测试字符串长度
        /// </summary>
        private static void TestLength()
        {
            Console.WriteLine("\n--- 测试字符串长度 ---");
            
            string test = "Hello";
            int length = StringHelper.GetLength(test);
            
            Console.WriteLine($"字符串: {test}");
            Console.WriteLine($"长度: {length}");
            Console.WriteLine($"测试结果: {(length == 5 ? "通过" : "失败")}");
            
            // 测试null
            int nullLength = StringHelper.GetLength(null);
            Console.WriteLine($"null长度: {nullLength} (应为0)");
        }

        /// <summary>
        /// 测试空值检查
        /// </summary>
        private static void TestNullOrEmpty()
        {
            Console.WriteLine("\n--- 测试空值检查 ---");
            
            bool test1 = StringHelper.IsNullOrEmpty(null);
            bool test2 = StringHelper.IsNullOrEmpty("");
            bool test3 = StringHelper.IsNullOrEmpty("Hello");
            
            Console.WriteLine($"null检查: {test1} (应为true)");
            Console.WriteLine($"空字符串检查: {test2} (应为true)");
            Console.WriteLine($"非空字符串检查: {test3} (应为false)");
        }

        /// <summary>
        /// 测试包含检查
        /// </summary>
        private static void TestContains()
        {
            Console.WriteLine("\n--- 测试包含检查 ---");
            
            string text = "Hello World";
            bool contains1 = StringHelper.Contains(text, "World");
            bool contains2 = StringHelper.Contains(text, "xyz");
            
            Console.WriteLine($"'{text}' 包含 'World': {contains1} (应为true)");
            Console.WriteLine($"'{text}' 包含 'xyz': {contains2} (应为false)");
        }

        /// <summary>
        /// 测试字符串替换
        /// </summary>
        private static void TestReplace()
        {
            Console.WriteLine("\n--- 测试字符串替换 ---");
            
            string text = "Hello World";
            string result = StringHelper.Replace(text, "World", "C#");
            
            Console.WriteLine($"原字符串: {text}");
            Console.WriteLine($"替换结果: {result}");
            Console.WriteLine($"测试结果: {(result == "Hello C#" ? "通过" : "失败")}");
        }

        /// <summary>
        /// 测试字符串截取
        /// </summary>
        private static void TestSubstring()
        {
            Console.WriteLine("\n--- 测试字符串截取 ---");
            
            string text = "Hello World";
            string result = StringHelper.Substring(text, 6, 5);
            
            Console.WriteLine($"原字符串: {text}");
            Console.WriteLine($"截取结果: {result}");
            Console.WriteLine($"测试结果: {(result == "World" ? "通过" : "失败")}");
        }

        /// <summary>
        /// 测试字符串连接
        /// </summary>
        private static void TestJoin()
        {
            Console.WriteLine("\n--- 测试字符串连接 ---");
            
            string[] words = { "Hello", "Beautiful", "World" };
            string result = StringHelper.Join(" ", words);
            
            Console.WriteLine($"字符串数组: [{string.Join(", ", words)}]");
            Console.WriteLine($"连接结果: {result}");
            Console.WriteLine($"测试结果: {(result == "Hello Beautiful World" ? "通过" : "失败")}");
        }
    }
}