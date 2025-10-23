using Proj.Log;
using System.Xml.Linq;

namespace Proj.API.Helpers
{
    public class SecsConfigReader
    {
        private readonly Logger _logger = Logger.Instance;
        private readonly string _configFilePath;

        public SecsConfigReader(string configFilePath = @"SemiClient\semi.xml")
        {
            _configFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, configFilePath);
        }

        public SecsMessageConfigCollection LoadConfigurations()
        {
            var collection = new SecsMessageConfigCollection();

            try
            {
                if (!File.Exists(_configFilePath))
                {
                    _logger.Error($"配置文件不存在: {_configFilePath}");
                    return collection;
                }

                var doc = XDocument.Load(_configFilePath);
                var semiRoot = doc.Root;

                if (semiRoot == null)
                {
                    _logger.Error("XML根节点为空");
                    return collection;
                }

                foreach (var element in semiRoot.Elements())
                {
                    var config = ParseMessageConfig(element);
                    if (config != null)
                    {
                        collection.Messages.Add(config);
                    }
                }

                _logger.Info($"成功加载 {collection.Messages.Count} 个消息配置");
            }
            catch (Exception ex)
            {
                _logger.Error($"加载配置文件时发生错误: {ex.Message}");
            }

            return collection;
        }

        private SecsMessageConfig? ParseMessageConfig(XElement element)
        {
            try
            {
                var display = element.Attribute("Display")?.Value;
                if (string.IsNullOrEmpty(display))
                {
                    return null;
                }

                var config = new SecsMessageConfig
                {
                    Display = display,
                    Description = element.Name.LocalName
                };

                var messageElement = element.Elements().FirstOrDefault();
                if (messageElement != null)
                {
                    config.MessageType = messageElement.Name.LocalName;
                    ParseStreamAndFunction(config.MessageType, config);
                }

                return config;
            }
            catch (Exception ex)
            {
                _logger.Error($"解析消息配置时发生错误: {ex.Message}");
                return null;
            }
        }

        private void ParseStreamAndFunction(string messageType, SecsMessageConfig config)
        {
            try
            {
                if (messageType.StartsWith("S") && messageType.Contains("F"))
                {
                    var parts = messageType.Substring(1).Split('F');
                    if (parts.Length == 2)
                    {
                        if (byte.TryParse(parts[0], out byte stream))
                        {
                            config.Stream = stream;
                        }
                        if (byte.TryParse(parts[1], out byte function))
                        {
                            config.Function = function;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Error($"解析Stream和Function时发生错误: {ex.Message}");
            }
        }

        public SecsMessageConfigCollection LoadEnhancedConfigurations(string enhancedConfigPath = @"SemiClient\semi-enhanced.xml")
        {
            var collection = new SecsMessageConfigCollection();
            var fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, enhancedConfigPath);

            try
            {
                if (!File.Exists(fullPath))
                {
                    _logger.Warning($"增强配置文件不存在: {fullPath}，使用默认配置");
                    return LoadDefaultConfigurations();
                }

                var doc = XDocument.Load(fullPath);
                var root = doc.Root;

                if (root == null)
                {
                    _logger.Error("增强配置文件XML根节点为空");
                    return collection;
                }

                foreach (var messageElement in root.Elements("Message"))
                {
                    var config = ParseEnhancedMessageConfig(messageElement);
                    if (config != null)
                    {
                        collection.Messages.Add(config);
                    }
                }

                _logger.Info($"成功加载 {collection.Messages.Count} 个增强消息配置");
            }
            catch (Exception ex)
            {
                _logger.Error($"加载增强配置文件时发生错误: {ex.Message}");
                return LoadDefaultConfigurations();
            }

            return collection;
        }

        private SecsMessageConfig? ParseEnhancedMessageConfig(XElement element)
        {
            try
            {
                var config = new SecsMessageConfig
                {
                    Display = element.Attribute("Display")?.Value ?? "",
                    MessageType = element.Attribute("Type")?.Value ?? "",
                    Stream = byte.Parse(element.Attribute("Stream")?.Value ?? "0"),
                    Function = byte.Parse(element.Attribute("Function")?.Value ?? "0"),
                    WaitForReply = bool.Parse(element.Attribute("WaitForReply")?.Value ?? "true"),
                    UseAsync = bool.Parse(element.Attribute("UseAsync")?.Value ?? "false"),
                    LogMessageTemplate = element.Attribute("LogTemplate")?.Value ?? "{0}结果: {1}",
                    Description = element.Attribute("Description")?.Value ?? ""
                };

                var itemsElement = element.Element("Items");
                if (itemsElement != null)
                {
                    config.Items = ParseSecsItems(itemsElement.Elements("Item")).ToList();
                }

                return config;
            }
            catch (Exception ex)
            {
                _logger.Error($"解析增强消息配置时发生错误: {ex.Message}");
                return null;
            }
        }

        private IEnumerable<SecsItemConfig> ParseSecsItems(IEnumerable<XElement> itemElements)
        {
            foreach (var itemElement in itemElements)
            {
                var item = new SecsItemConfig
                {
                    ItemType = itemElement.Attribute("Type")?.Value ?? "",
                    Value = itemElement.Attribute("Value")?.Value ?? "",
                    Description = itemElement.Attribute("Description")?.Value ?? ""
                };

                if (int.TryParse(itemElement.Attribute("Length")?.Value, out int length))
                {
                    item.Length = length;
                }

                var subItemsElement = itemElement.Element("SubItems");
                if (subItemsElement != null)
                {
                    item.SubItems = ParseSecsItems(subItemsElement.Elements("Item")).ToList();
                }

                yield return item;
            }
        }

        private SecsMessageConfigCollection LoadDefaultConfigurations()
        {
            return new SecsMessageConfigCollection();
        }
    }
}
