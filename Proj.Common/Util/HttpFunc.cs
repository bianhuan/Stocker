using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using static System.Net.WebRequestMethods;

namespace Proj.Common.Util
{
    public class ServerFunc
    {
        public const string ShowToast= "ShowToast";// 显示消息通知
        public const string UpdateData = "UpdateData";// 更新数据
    }
    /// <summary>
    /// HTTP 功能类，用于替代 WCF 服务调用
    /// </summary>
    public class HttpFunc
    {
        private static readonly string DefaultBaseUrl = "http://localhost:9900";
        private static readonly int DefaultTimeoutSeconds = 30;
        // JSON 序列化选项，推荐使用 JsonSerializerDefaults.Web，它通常是 camelCase 且大小写不敏感
        private static readonly JsonSerializerOptions _jsonSerializerOptions = new(JsonSerializerDefaults.Web)
        {
            PropertyNameCaseInsensitive = true // 确保反序列化时大小写不敏感
        };
        #region Post
        /// <summary>
        /// 异步发送 POST 消息
        /// </summary>
        /// <param name="func">功能名称</param>
        /// <param name="data">参数数据</param>
        /// <param name="webApi">API 端点</param>
        /// <param name="url">基础 URL</param>
        /// <returns>响应内容</returns>
        public static async Task<string> PostAsync(string func, Dictionary<string, object> data, string webApi = "/api/stocker/message", string url = "")
        {
            try
            {
                using (HttpClient httpClient = new HttpClient())
                {
                    // 设置基础地址和超时
                    string baseUrl = string.IsNullOrEmpty(url) ? DefaultBaseUrl : url;
                    httpClient.BaseAddress = new Uri(baseUrl);
                    httpClient.Timeout = TimeSpan.FromSeconds(DefaultTimeoutSeconds);

                    var request = new
                    {
                        Function = func,
                        Parameters = data
                    };

                    var json = JsonSerializer.Serialize(request);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    var response = await httpClient.PostAsync(webApi, content);
                    response.EnsureSuccessStatusCode(); // 确保成功状态码

                    return await response.Content.ReadAsStringAsync();
                }
            }
            catch (Exception ex)
            {
                // 记录日志并重新抛出带上下文的异常
                Proj.Log.Logger.Instance.ExceptionLog($"HttpFunc.PostAsync error - Function: {func}, URL: {url}{webApi}, Error: {ex.Message}");
                throw new Exception($"HTTP POST 请求失败: {func}", ex);
            }
        }

        /// <summary>
        /// 同步发送 POST 消息（用于替代 WCFService.Instance.ServerSendMessage）
        /// </summary>
        /// <param name="func">功能名称</param>
        /// <param name="data">参数数据</param>
        /// <param name="webApi">API 端点</param>
        /// <param name="url">基础 URL</param>
        /// <returns>响应内容</returns>
        public static string Post(string func, Dictionary<string, object> data, string webApi = "/api/stocker/message", string url = "")
        {
            try
            {
                // 使用 Task.Run 避免死锁问题
                return Task.Run(async () => await PostAsync(func, data, webApi, url)).Result;
            }
            catch (Exception ex)
            {
                // 记录日志并重新抛出带上下文的异常
                Proj.Log.Logger.Instance.ExceptionLog($"HttpFunc.Post error - Function: {func}, URL: {url}{webApi}, Error: {ex.Message}");
                throw new Exception($"HTTP POST 同步请求失败: {func}", ex);
            }
        }

        /// <summary>
        /// 发送消息给客户端（兼容 WCFService.Instance.ServerSendMessage 接口）
        /// </summary>
        /// <param name="function">功能名称</param>
        /// <param name="parameters">参数字典</param>
        /// <returns>是否发送成功</returns>
        public static bool ServerSendMessage(string function, Dictionary<string, object> parameters)
        {
            try
            {
                string response = Post(function, parameters);
                return !string.IsNullOrEmpty(response);
            }
            catch (Exception ex)
            {
                Proj.Log.Logger.Instance.ExceptionLog($"HttpFunc.ServerSendMessage error - Function: {function}, Error: {ex.Message}");
                return false;
            }
        }

        // ====================================================================================
        // 专门用于调用 BroadcastMessage 的方法
        // ====================================================================================

        /// <summary>
        /// 异步调用 Controller 中的 BroadcastMessage 方法，向所有客户端发送消息。
        /// </summary>
        /// <param name="function">功能名称</param>
        /// <param name="parameters">参数字典</param>
        /// <param name="url">可选：指定基础 URL，如果为空则使用 DefaultBaseUrl</param>
        /// <returns>一个 ServiceResponse<bool> 对象，指示发送结果。</returns>
        public static async Task<ServiceResponse<bool>> CallBroadcastMessageAsync(
            string function, Dictionary<string, object> parameters, string url = "")
        {
            // 构建 ServerMessage 对象，与 Controller 期望的参数一致
            var message = new ServerMessage
            {
                Function = function,
                Parameters = parameters,
                Timestamp = DateTime.Now // 或者 DateTime.UtcNow
            };

            // 根据你的 Controller 定义 [HttpPost("broadcast")]
            // 假设 Controller 类是 [Route("api/message")]
            // 那么 PostAsync 的 webApi 参数应该只传 "broadcast"
            // 如果你的 Controller 类没有 [Route]，或者 [Route] 包含了完整路径，
            // 则 webApi 可能需要设为 "/api/message/broadcast"
            const string broadcastRelativePath = "/api/stocker/broadcast"; // 对应 [HttpPost("broadcast")]

            try
            {
                // 调用你提供的 PostAsync 方法
                string responseContent = await PostAsync(function, parameters, $"{broadcastRelativePath}", url);

                // 反序列化响应内容为 ServiceResponse<bool>
                var serviceResponse = JsonSerializer.Deserialize<ServiceResponse<bool>>(responseContent, _jsonSerializerOptions);

                // 如果反序列化失败，或者 serviceResponse 为空，则创建一个错误响应
                if (serviceResponse == null)
                {
                    Proj.Log.Logger.Instance.ExceptionLog($"CallBroadcastMessageAsync: Failed to deserialize response for function '{function}'. Response: {responseContent}");
                    //return ServiceResponse<bool>.CreateError("Failed to parse server response.");
                    throw new ApplicationException("Failed to parse server response.");
                }

                return serviceResponse;
            }
            catch (Exception ex)
            {
                // PostAsync 内部已经记录了更详细的日志，这里只返回一个错误响应
                Proj.Log.Logger.Instance.ExceptionLog($"CallBroadcastMessageAsync failed for function '{function}': {ex.Message}");
                //return ServiceResponse<bool>.CreateError($"Failed to call broadcast message API: {ex.Message}");
                throw new ApplicationException($"Failed to call broadcast message API: {ex.Message}");
            }
        }

        #endregion
        /// <summary>
        /// 服务端响应模型（假设你的 Controller 返回 ServiceResponse<bool>）
        /// </summary>
        public class ServiceResponse<T>
        {
            public bool Success { get; set; }
            public T? Data { get; set; }          // 或 Result/Value，请根据实际情况调整
            public string? Message { get; set; }
        }
        /// <summary>
        /// 服务端向客户端发送消息的模型
        /// </summary>
        public class ServerMessage
        {
            /// <summary>
            /// 功能名称
            /// </summary>
            public string Function { get; set; } = string.Empty;

            /// <summary>
            /// 参数字典
            /// </summary>
            public Dictionary<string, object> Parameters { get; set; } = new();

            /// <summary>
            /// 时间戳
            /// </summary>
            public DateTime Timestamp { get; set; } = DateTime.UtcNow; // 建议使用 UTC
        }
        #region Get
        /// <summary>
        /// 异步发送 GET 请求
        /// </summary>
        /// <param name="webApi">API 端点</param>
        /// <param name="url">基础 URL</param>
        /// <returns>响应内容</returns>
        public static async Task<string> GetAsync(string webApi = "/api/stocker/test", string url = "")
        {
            try
            {
                using (HttpClient httpClient = new HttpClient())
                {
                    // 设置基础地址和超时
                    string baseUrl = string.IsNullOrEmpty(url) ? DefaultBaseUrl : url;
                    httpClient.BaseAddress = new Uri(baseUrl);
                    httpClient.Timeout = TimeSpan.FromSeconds(DefaultTimeoutSeconds);

                    var response = await httpClient.GetAsync(webApi);
                    response.EnsureSuccessStatusCode(); // 确保成功状态码

                    return await response.Content.ReadAsStringAsync();
                }
            }
            catch (Exception ex)
            {
                // 记录日志并重新抛出带上下文的异常
                Proj.Log.Logger.Instance.ExceptionLog($"HttpFunc.GetAsync error - URL: {url}{webApi}, Error: {ex.Message}");
                throw new Exception($"HTTP GET 请求失败: {webApi}", ex);
            }
        }

        /// <summary>
        /// 同步发送 GET 请求
        /// </summary>
        /// <param name="webApi">API 端点</param>
        /// <param name="url">基础 URL</param>
        /// <returns>响应内容</returns>
        public static string Get(string webApi = "/api/stocker/test", string url = "")
        {
            try
            {
                // 使用 Task.Run 避免死锁问题
                return Task.Run(async () => await GetAsync(webApi, url)).Result;
            }
            catch (Exception ex)
            {
                // 记录日志并重新抛出带上下文的异常
                Proj.Log.Logger.Instance.ExceptionLog($"HttpFunc.Get error - URL: {url}{webApi}, Error: {ex.Message}");
                throw new Exception($"HTTP GET 同步请求失败: {webApi}", ex);
            }
        }
        #endregion
    }
}
