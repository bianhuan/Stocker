using Proj.Log;
using Secs4Net;

namespace Proj.API.Helpers
{
    public class SecsMessageProcessor
    {
        private readonly SemiClient _client;
        private readonly Logger _logger = Logger.Instance;
        // 配置项目预处理(每个)
        public event Action<SecsItemConfig>? PreBuildSingleSecsItem;
        // 配置项目后处理(每个)
        public event Action<Item>? PostBuildSingleSecsItem;

        // 配置项目预处理(如果返回值为null,则使用参数重新和配置模板构造消息,否则直接使用返回值)
        public event Func<SecsMessageProcessor, SecsMessageConfig, Item?>? PreBuildSecsItem;
        // 配置项目后处理
        public event Action<SecsMessageProcessor, SecsMessage>? PostBuildSecsItem;

        public SecsMessageProcessor(SemiClient client)
        {
            _client = client ?? throw new ArgumentNullException(nameof(client));
        }

        public async Task<MessageProcessResult> ProcessMessageAsync(SecsMessageConfig config)
        {
            var result = new MessageProcessResult();

            try
            {
                var message = BuildSecsMessage(config);
                if (message == null)
                {
                    result.Success = false;
                    result.ErrorMessage = "无法构建SECS消息";
                    return result;
                }

                if (config.UseAsync)
                {
                    await ProcessAsyncMessage(config, message, result);
                }
                else
                {
                    await ProcessSyncMessage(config, message, result);
                }

                var logTemplate = !string.IsNullOrEmpty(config.LogMessageTemplate) 
                    ? config.LogMessageTemplate 
                    : "{0}结果: {1}";
                
                result.LogMessage = string.Format(logTemplate, config.Display, 
                    result.ResponseMessage?.SecsItem?.ToString() ?? "无响应");

                _logger.Info(result.LogMessage);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.ErrorMessage = ex.Message;
                _logger.Error($"处理消息 {config.Display} 时发生错误: {ex.Message}");
            }

            return result;
        }

        private async Task ProcessSyncMessage(SecsMessageConfig config, SecsMessage message, MessageProcessResult result)
        {
            if (config.WaitForReply)
            {
                result.ResponseMessage = await _client.SendMessage(message);
                result.Success = result.ResponseMessage != null;
            }
            else
            {
                await _client.SendMessage(message);
                result.Success = true;
            }
        }

        private async Task ProcessAsyncMessage(SecsMessageConfig config, SecsMessage message, MessageProcessResult result)
        {
            await Task.Factory.StartNew(async () =>
            {
                try
                {
                    result.ResponseMessage = await _client.SendMessage(message);
                    result.Success = result.ResponseMessage != null;
                }
                catch (Exception ex)
                {
                    result.Success = false;
                    result.ErrorMessage = ex.Message;
                    _logger.Error($"异步处理消息失败: {ex.Message}");
                }
            }).ContinueWith(task =>
            {
                if (task.IsFaulted)
                {
                    result.Success = false;
                    result.ErrorMessage = task.Exception?.GetBaseException().Message ?? "异步任务失败";
                    _logger.Error($"异步任务失败: {result.ErrorMessage}");
                }
            });
        }

        private SecsMessage? BuildSecsMessage(SecsMessageConfig config)
        {
            try
            {
                var message = new SecsMessage(config.Stream, config.Function);

                var ret = PreBuildSecsItem?.Invoke(this, config);
                if (ret != null)
                {
                    // 返回值不为null,直接使用返回值
                    message.SecsItem = ret;
                }
                else
                {
                    // 返回值为null,使用配置项构建
                    if (config.Items.Count > 0)
                    {
                        message.SecsItem = BuildSecsItem(config.Items);
                    }
                } 
                PostBuildSecsItem?.Invoke(this, message);
                return message;
            }
            catch (Exception ex)
            {
                _logger.Error($"构建SECS消息时发生错误: {ex.Message}");
                return null;
            }
        }

        private Item? BuildSecsItem(List<SecsItemConfig> itemConfigs)
        {
            Item? result = null;
            try
            {

                if (itemConfigs.Count == 0)
                    return null;

                if (itemConfigs.Count == 1)
                {
                    return BuildSingleSecsItem(itemConfigs[0]);
                }

                var items = new List<Item>();
                foreach (var itemConfig in itemConfigs)
                {
                    var item = BuildSingleSecsItem(itemConfig);
                    if (item != null)
                    {
                        items.Add(item);
                    }
                }

                result = Item.L(items.ToArray());
                
                return result;
            }
            catch (Exception ex)
            {
                Logger.Instance.Error($"构建SECS数据项时发生错误: {ex.Message}");
                return null;
            }
            finally
            {
            }
        }

        private Item? BuildSingleSecsItem(SecsItemConfig itemConfig)
        {
            Item? result = null;
            try
            {
                PreBuildSingleSecsItem?.Invoke(itemConfig);
                switch (itemConfig.ItemType.ToUpper())
                {
                    case "A":
                        result= Item.A(itemConfig.Value);
                        break;
                    case "U4":
                        if (uint.TryParse(itemConfig.Value, out uint u4Value))
                            result= Item.U4(u4Value);
                        break;
                    case "U2":
                        if (ushort.TryParse(itemConfig.Value, out ushort u2Value))
                            result= Item.U2(u2Value);
                        break;
                    case "U1":
                        if (byte.TryParse(itemConfig.Value, out byte u1Value))
                            result= Item.U1(u1Value);
                        break;
                    case "I4":
                        if (int.TryParse(itemConfig.Value, out int i4Value))
                            result= Item.I4(i4Value);
                        break;
                    case "I2":
                        if (short.TryParse(itemConfig.Value, out short i2Value))
                            result = Item.I2(i2Value);
                        break;
                    case "I1":
                        if (sbyte.TryParse(itemConfig.Value, out sbyte i1Value))
                            result = Item.I1(i1Value);
                        break;
                    case "F4":
                        if (float.TryParse(itemConfig.Value, out float f4Value))
                            result = Item.F4(f4Value);
                        break;
                    case "F8":
                        if (double.TryParse(itemConfig.Value, out double f8Value))
                            result = Item.F8(f8Value);
                        break;
                    case "L":
                        if (itemConfig.SubItems.Count > 0)
                        {
                            var subItems = new List<Item>();
                            foreach (var subItemConfig in itemConfig.SubItems)
                            {
                                var subItem = BuildSingleSecsItem(subItemConfig);
                                if (subItem != null)
                                {
                                    subItems.Add(subItem);
                                }
                            }
                            result = Item.L(subItems.ToArray());
                        }
                        else
                            result = Item.L();
                        break;
                    case "BINARY":
                    case "B":
                        if (!string.IsNullOrEmpty(itemConfig.Value))
                        {
                            // 尝试解析为单字节
                            if (byte.TryParse(itemConfig.Value, out byte byteValue))
                            {
                                result = Item.B(byteValue);
                            }
                            else
                            {
                                try
                                {
                                    // 尝试解析为Base64字符串
                                    var bytes = Convert.FromBase64String(itemConfig.Value);
                                    if (bytes.Length == 1)
                                    {
                                        result = Item.B(bytes[0]);
                                    }
                                    else
                                    {
                                        // 如果是多个字节，构建一个字节数组
                                        var byteItems = bytes.Select(b => Item.B(b)).ToArray();
                                        result = Item.L(byteItems);
                                    }
                                }
                                catch
                                {
                                    if (itemConfig.Value.Length == 2 &&
                                        byte.TryParse(itemConfig.Value, System.Globalization.NumberStyles.HexNumber, null, out byte hexValue))
                                    {
                                        result = Item.B(hexValue);
                                    }
                                }
                            }
                        }
                        else
                            result = Item.B(0);
                        break;
                    default:
                        _logger.Warning($"不支持的数据项类型: {itemConfig.ItemType}");
                        break;
                }
                return result;
            }
            catch (Exception ex)
            {
                _logger.Error($"构建数据项时发生错误: {ex.Message}");
                return null;
            }
            finally
            {
                PostBuildSingleSecsItem?.Invoke(result);
            }
        }
    }
}
