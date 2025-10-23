// 文件名: DictionaryExtensions.cs
// 作用: 为 Dictionary<string, object> 添加 ToJsonStr 扩展方法

using System.Text.Json;
using System.Text.Json.Serialization;

namespace Proj.Common.Extensions
{
    /// <summary>
    /// Dictionary&lt;string, object&gt; 的 JSON 序列化扩展。
    /// </summary>
    public static class DictionaryExtensions
    {
        // 公共的 Json 序列化选项（可根据需求自行修改）
        private static readonly JsonSerializerOptions DefaultOptions = new JsonSerializerOptions
        {
            // 需要美化输出时请把 WriteIndented 设为 true
            WriteIndented = false,

            // 采用 camelCase 命名（可改成 null 使用属性原始名字）
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,

            // 当值为 null 时省略字段
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        /// <summary>
        /// 将字典序列化为 JSON 字符串。
        /// </summary>
        /// <param name="dict">要序列化的字典实例。</param>
        /// <param name="indented">是否使用缩进（美化）格式。</param>
        /// <returns>对应的 JSON 文本。</returns>
        /// <exception cref="ArgumentNullException">当 <paramref name="dict"/> 为 null 时抛出。</exception>
        public static string ToJsonStr(this Dictionary<string, object> dict, bool indented = false)
        {
            if (dict == null)
                throw new ArgumentNullException(nameof(dict));

            // 如果需要缩进则基于默认选项创建一个副本并修改属性
            var options = indented ? new JsonSerializerOptions(DefaultOptions) { WriteIndented = true }: DefaultOptions;

            // System.Text.Json 会在运行时自动处理基本类型、数组、列表以及可序列化的自定义对象
            return JsonSerializer.Serialize(dict, options);
        }
    }
}
