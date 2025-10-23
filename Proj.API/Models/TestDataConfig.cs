using System.Text.Json;
using System.Text.Json.Serialization;

namespace Proj.API.Models
{
    /// <summary>
    /// 测试数据配置类
    /// 用于从 test-data-config.json 文件加载配置数据
    /// </summary>
    public class TestDataConfig
    {
        /// <summary>
        /// 状态变量列表
        /// </summary>
        [JsonPropertyName("StatusVariables")]
        public List<StatusVariableConfig> StatusVariables { get; set; } = new();

        /// <summary>
        /// 数据变量列表
        /// </summary>
        [JsonPropertyName("DataVariables")]
        public List<DataVariableConfig> DataVariables { get; set; } = new();

        /// <summary>
        /// 设备常数列表
        /// </summary>
        [JsonPropertyName("EquipmentConstants")]
        public List<EquipmentConstantConfig> EquipmentConstants { get; set; } = new();

        /// <summary>
        /// 事件列表
        /// </summary>
        [JsonPropertyName("Events")]
        public List<EventConfig> Events { get; set; } = new();
        /// <summary>
        /// 事件列表
        /// </summary>
        [JsonPropertyName("Reports")]
        public List<ReportConfig> Reports { get; set; } = new();
        
        /// <summary>
        /// 从JSON文件加载配置
        /// </summary>
        /// <param name="configFilePath">配置文件路径</param>
        /// <returns>配置对象</returns>
        public static TestDataConfig LoadFromFile(string configFilePath)
        {
            try
            {
                if (!File.Exists(configFilePath))
                {
                    Console.WriteLine($"[TestDataConfig] 配置文件不存在: {configFilePath}");
                    return new TestDataConfig();
                }

                var jsonContent = File.ReadAllText(configFilePath);
                var config = JsonSerializer.Deserialize<TestDataConfig>(jsonContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    ReadCommentHandling = JsonCommentHandling.Skip,
                    AllowTrailingCommas = true
                });

                Console.WriteLine($"[TestDataConfig] 成功加载配置文件: {configFilePath}");
                Console.WriteLine($"[TestDataConfig] StatusVariables: {config?.StatusVariables.Count ?? 0}");
                Console.WriteLine($"[TestDataConfig] DataVariables: {config?.DataVariables.Count ?? 0}");
                Console.WriteLine($"[TestDataConfig] EquipmentConstants: {config?.EquipmentConstants.Count ?? 0}");
                Console.WriteLine($"[TestDataConfig] Events: {config?.Events.Count ?? 0}");

                return config ?? new TestDataConfig();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[TestDataConfig] 配置文件加载失败: {ex.Message}");
                return new TestDataConfig();
            }
        }
    }

    /// <summary>
    /// 状态变量配置
    /// </summary>
    public class StatusVariableConfig
    {
        [JsonPropertyName("Id")]
        public uint Id { get; set; }

        [JsonPropertyName("Name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("Description")]
        public string Description { get; set; } = string.Empty;

        [JsonPropertyName("DataType")]
        public string DataType { get; set; } = string.Empty;

        [JsonPropertyName("DefaultValue")]
        public JsonElement DefaultValue { get; set; }
    }

    /// <summary>
    /// 数据变量配置
    /// </summary>
    public class DataVariableConfig
    {
        [JsonPropertyName("Id")]
        public uint Id { get; set; }

        [JsonPropertyName("Name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("Description")]
        public string Description { get; set; } = string.Empty;

        [JsonPropertyName("DataType")]
        public string DataType { get; set; } = string.Empty;

        [JsonPropertyName("DefaultValue")]
        public JsonElement DefaultValue { get; set; }
    }

    /// <summary>
    /// 设备常数配置
    /// </summary>
    public class EquipmentConstantConfig
    {
        [JsonPropertyName("Id")]
        public uint Id { get; set; }

        [JsonPropertyName("Name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("Description")]
        public string Description { get; set; } = string.Empty;

        [JsonPropertyName("DataType")]
        public string DataType { get; set; } = string.Empty;

        [JsonPropertyName("DefaultValue")]
        public JsonElement DefaultValue { get; set; }

        [JsonPropertyName("MinValue")]
        public JsonElement MinValue { get; set; }

        [JsonPropertyName("MaxValue")]
        public JsonElement MaxValue { get; set; }
    }

    /// <summary>
    /// 事件配置
    /// </summary>
    public class EventConfig
    {
        [JsonPropertyName("Id")]
        public uint Id { get; set; }

        [JsonPropertyName("Name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("Description")]
        public string Description { get; set; } = string.Empty;

        [JsonPropertyName("IsEnabled")]
        public bool IsEnabled { get; set; } = false;

        [JsonPropertyName("ReportIds")]
        public List<uint> ReportIds { get; set; } = new List<uint> { };

    }
    /// <summary>
    /// 上报配置
    /// </summary>
    public class ReportConfig
    {
        [JsonPropertyName("Id")]
        public uint Id { get; set; }

        [JsonPropertyName("Name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("Description")]
        public string Description { get; set; } = string.Empty;

        [JsonPropertyName("VariableIds")]
        public List<uint> VariableIds { get; set; } = new List<uint> { };
    }
}
