using System;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices.JavaScript;

namespace NetWasm
{
    /// <summary>
    /// 字符串辅助类，提供常用字符串操作方法
    /// </summary>
    public static partial class StringHelper
    {
        /// <summary>
        /// 反转字符串
        /// </summary>
        [JSExport]
        public static string Reverse(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;
            
            return new string(input.Reverse().ToArray());
        }

        /// <summary>
        /// 转换为大写
        /// </summary>
        [JSExport]
        public static string ToUpperCase(string input)
        {
            return input?.ToUpper() ?? string.Empty;
        }

        /// <summary>
        /// 转换为小写
        /// </summary>
        [JSExport]
        public static string ToLowerCase(string input)
        {
            return input?.ToLower() ?? string.Empty;
        }

        /// <summary>
        /// 去除首尾空格
        /// </summary>
        [JSExport]
        public static string Trim(string input)
        {
            return input?.Trim() ?? string.Empty;
        }

        /// <summary>
        /// 计算字符串长度
        /// </summary>
        [JSExport]
        public static int GetLength(string input)
        {
            return input?.Length ?? 0;
        }

        /// <summary>
        /// 检查字符串是否为空或null
        /// </summary>
        [JSExport]
        public static bool IsNullOrEmpty(string input)
        {
            return string.IsNullOrEmpty(input);
        }

        /// <summary>
        /// 检查字符串是否包含指定子字符串
        /// </summary>
        [JSExport]
        public static bool Contains(string input, string substring)
        {
            if (string.IsNullOrEmpty(input) || string.IsNullOrEmpty(substring))
                return false;
            
            return input.Contains(substring);
        }

        /// <summary>
        /// 替换字符串中的指定内容
        /// </summary>
        [JSExport]
        public static string Replace(string input, string oldValue, string newValue)
        {
            if (string.IsNullOrEmpty(input) || string.IsNullOrEmpty(oldValue))
                return input ?? string.Empty;
            
            return input.Replace(oldValue, newValue ?? string.Empty);
        }

        /// <summary>
        /// 截取字符串
        /// </summary>
        [JSExport]
        public static string Substring(string input, int startIndex, int length)
        {
            if (string.IsNullOrEmpty(input) || startIndex < 0 || startIndex >= input.Length)
                return string.Empty;
            
            if (startIndex + length > input.Length)
                length = input.Length - startIndex;
            
            return input.Substring(startIndex, length);
        }

        /// <summary>
        /// 连接字符串数组
        /// </summary>
        [JSExport]
        public static string Join(string separator, string[] values)
        {
            if (values == null || values.Length == 0)
                return string.Empty;
            
            return string.Join(separator ?? string.Empty, values);
        }
    }
}