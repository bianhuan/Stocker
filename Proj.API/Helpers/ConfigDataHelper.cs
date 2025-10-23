using System.Text.Json;
using Proj.API.Models;
using Proj.HostComm;
using Secs4Net;

namespace Proj.API.Helpers
{
    /// <summary>
    /// 配置数据辅助类
    /// 用于处理配置数据的转换和默认值设置
    /// </summary>
    public static class ConfigDataHelper
    {
        /// <summary>
        /// 将数据类型字符串转换为 SecsFormat
        /// </summary>
        /// <param name="dataType">数据类型字符串</param>
        /// <returns>SecsFormat 枚举值</returns>
        public static SecsFormat ParseDataType(string dataType)
        {
            return dataType.ToUpperInvariant() switch
            {
                "A" => SecsFormat.ASCII,
                "L" => SecsFormat.List,
                "U1" => SecsFormat.U1,
                "U2" => SecsFormat.U2,
                "U4" => SecsFormat.U4,
                "I1" => SecsFormat.I1,
                "I2" => SecsFormat.I2,
                "I4" => SecsFormat.I4,
                "F4" => SecsFormat.F4,
                "F8" => SecsFormat.F8,
                "B" => SecsFormat.Binary,
                "BOOLEAN" => SecsFormat.Boolean,
                _ => SecsFormat.ASCII
            };
        }

        /// <summary>
        /// 从 JsonElement 获取默认值
        /// </summary>
        /// <param name="jsonElement">JSON 元素</param>
        /// <param name="dataType">数据类型</param>
        /// <returns>转换后的默认值</returns>
        public static object GetDefaultValue(JsonElement jsonElement, string dataType)
        {
            try
            {
                return dataType.ToUpperInvariant() switch
                {
                    "A" => jsonElement.ValueKind == JsonValueKind.String ? jsonElement.GetString() ?? "" : "",
                    "L" => new List<object>(), // 列表类型返回空列表
                    "U1" => jsonElement.ValueKind == JsonValueKind.Number ? (byte)jsonElement.GetUInt32() : (byte)0,
                    "U2" => jsonElement.ValueKind == JsonValueKind.Number ? (ushort)jsonElement.GetUInt32() : (ushort)0,
                    "U4" => jsonElement.ValueKind == JsonValueKind.Number ? jsonElement.GetUInt32() : 0u,
                    "I1" => jsonElement.ValueKind == JsonValueKind.Number ? (sbyte)jsonElement.GetInt32() : (sbyte)0,
                    "I2" => jsonElement.ValueKind == JsonValueKind.Number ? (short)jsonElement.GetInt32() : (short)0,
                    "I4" => jsonElement.ValueKind == JsonValueKind.Number ? jsonElement.GetInt32() : 0,
                    "F4" => jsonElement.ValueKind == JsonValueKind.Number ? jsonElement.GetSingle() : 0.0f,
                    "F8" => jsonElement.ValueKind == JsonValueKind.Number ? jsonElement.GetDouble() : 0.0,
                    "B" => jsonElement.ValueKind == JsonValueKind.Number ? (byte)jsonElement.GetUInt32() : (byte)0,
                    "BOOLEAN" => jsonElement.ValueKind == JsonValueKind.True || 
                                (jsonElement.ValueKind == JsonValueKind.False ? false : 
                                 jsonElement.ValueKind == JsonValueKind.Number ? jsonElement.GetInt32() != 0 : false),
                    _ => jsonElement.ValueKind == JsonValueKind.String ? jsonElement.GetString() ?? "" : ""
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ConfigDataHelper] 获取默认值失败: {ex.Message}, DataType: {dataType}");
                return GetDefaultValueForType(dataType);
            }
        }

        /// <summary>
        /// 根据数据类型获取默认值
        /// </summary>
        /// <param name="dataType">数据类型</param>
        /// <returns>默认值</returns>
        private static object GetDefaultValueForType(string dataType)
        {
            return dataType.ToUpperInvariant() switch
            {
                "A" => "",
                "L" => new List<object>(),
                "U1" => (byte)0,
                "U2" => (ushort)0,
                "U4" => 0u,
                "I1" => (sbyte)0,
                "I2" => (short)0,
                "I4" => 0,
                "F4" => 0.0f,
                "F8" => 0.0,
                "B" => (byte)0,
                "BOOLEAN" => false,
                _ => ""
            };
        }

        /// <summary>
        /// 将状态变量配置转换为 SVItem
        /// </summary>
        /// <param name="config">状态变量配置</param>
        /// <returns>SVItem 对象</returns>
        public static SVItem ToSVItem(StatusVariableConfig config)
        {
            var value = GetDefaultValue(config.DefaultValue, config.DataType);
            
            // 特殊处理时钟变量
            if (config.Name == "Clock" && config.DataType.ToUpperInvariant() == "A")
            {
                value = DateTime.Now.ToString("yyyyMMddHHmmss");
            }

            return new SVItem(config.Id, config.Name, value);
        }

        /// <summary>
        /// 将数据变量配置转换为 DVItem
        /// </summary>
        /// <param name="config">数据变量配置</param>
        /// <returns>DVItem 对象</returns>
        public static DVItem ToDVItem(DataVariableConfig config)
        {
            var value = GetDefaultValue(config.DefaultValue, config.DataType);
            
            // 特殊处理时钟变量
            if (config.Name == "Clock" && config.DataType.ToUpperInvariant() == "A")
            {
                value = DateTime.Now.ToString("yyyyMMddHHmmss");
            }

            return new DVItem(config.Id, config.Name, value);
        }

        /// <summary>
        /// 将设备常数配置转换为 ECItem
        /// </summary>
        /// <param name="config">设备常数配置</param>
        /// <returns>ECItem 对象</returns>
        public static ECItem ToECItem(EquipmentConstantConfig config)
        {
            var value = GetDefaultValue(config.DefaultValue, config.DataType);
            var minValue = GetDefaultValue(config.MinValue, config.DataType);
            var maxValue = GetDefaultValue(config.MaxValue, config.DataType);

            return new ECItem(config.Id, config.Name, value)
            {
                MinValue = minValue,
                MaxValue = maxValue
            };
        }

        /// <summary>
        /// 将事件配置转换为 EventItem
        /// </summary>
        /// <param name="config">事件配置</param>
        /// <returns>EventItem 对象</returns>
        public static EventItem ToEventItem(EventConfig config)
        {
            return new EventItem(config.Id, config.Name, config.IsEnabled, config.Description,config.ReportIds);
        }

    }
}
