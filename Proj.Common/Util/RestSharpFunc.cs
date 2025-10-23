using RestSharp;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using Proj.Common.Models;

namespace Proj.Common.Util
{
    /// <summary>
    /// RestSharp HTTP 功能类，用于替代 WCF 服务调用
    /// 提供与 HttpFunc 相同的功能，但使用 RestSharp 库实现
    /// </summary>
    public class RestSharpFunc
    {
        private static readonly string DefaultBaseUrl = "http://localhost:9900";
        private static readonly int DefaultTimeoutSeconds = 30;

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
                // 设置基础地址
                string baseUrl = string.IsNullOrEmpty(url) ? DefaultBaseUrl : url;
                
                // 创建 RestClient
                var options = new RestClientOptions(baseUrl)
                {
                    MaxTimeout = (int)TimeSpan.FromSeconds(DefaultTimeoutSeconds).TotalSeconds,
                };
                using var client = new RestClient(options);

                // 创建请求
                var request = new RestRequest(webApi, Method.Post);
                
                // 构建请求体
                var requestBody = new
                {
                    Function = func,
                    Parameters = data
                };

                // 添加 JSON 内容
                request.AddJsonBody(requestBody);
                request.AddHeader("Content-Type", "application/json");

                // 发送请求
                var response = await client.ExecuteAsync(request);

                // 检查响应状态
                if (!response.IsSuccessful)
                {
                    throw new Exception($"HTTP 请求失败: {response.StatusCode} - {response.ErrorMessage}");
                }

                return response.Content ?? string.Empty;
            }
            catch (Exception ex)
            {
                // 记录日志并重新抛出带上下文的异常
                Proj.Log.Logger.Instance.ExceptionLog($"RestSharpFunc.PostAsync error - Function: {func}, URL: {url}{webApi}, Error: {ex.Message}");
                throw new Exception($"RestSharp POST 请求失败: {func}", ex);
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
                // 设置基础地址
                string baseUrl = string.IsNullOrEmpty(url) ? DefaultBaseUrl : url;

                // 创建 RestClient
                var options = new RestClientOptions(baseUrl)
                {

                    MaxTimeout = (int)TimeSpan.FromSeconds(DefaultTimeoutSeconds).TotalSeconds
                };
                using var client = new RestClient(options);

                // 创建请求
                var request = new RestRequest(webApi, Method.Post);
                
                // 构建请求体
                var requestBody = new
                {
                    Function = func,
                    Parameters = data
                };

                // 添加 JSON 内容
                request.AddJsonBody(requestBody);
                request.AddHeader("Content-Type", "application/json");

                // 发送同步请求
                var response = client.Execute(request);

                // 检查响应状态
                if (!response.IsSuccessful)
                {
                    throw new Exception($"HTTP 请求失败: {response.StatusCode} - {response.ErrorMessage}");
                }

                return response.Content ?? string.Empty;
            }
            catch (Exception ex)
            {
                // 记录日志并重新抛出带上下文的异常
                Proj.Log.Logger.Instance.ExceptionLog($"RestSharpFunc.Post error - Function: {func}, URL: {url}{webApi}, Error: {ex.Message}");
                throw new Exception($"RestSharp POST 同步请求失败: {func}", ex);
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
                Proj.Log.Logger.Instance.ExceptionLog($"RestSharpFunc.ServerSendMessage error - Function: {function}, Error: {ex.Message}");
                return false;
            }
        }

        #endregion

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
                // 设置基础地址
                string baseUrl = string.IsNullOrEmpty(url) ? DefaultBaseUrl : url;
                
                // 创建 RestClient
                var options = new RestClientOptions(baseUrl)
                {
                    MaxTimeout = (int)TimeSpan.FromSeconds(DefaultTimeoutSeconds).TotalSeconds
                };
                using var client = new RestClient(options);

                // 创建请求
                var request = new RestRequest(webApi, Method.Get);

                // 发送请求
                var response = await client.ExecuteAsync(request);

                // 检查响应状态
                if (!response.IsSuccessful)
                {
                    throw new Exception($"HTTP 请求失败: {response.StatusCode} - {response.ErrorMessage}");
                }

                return response.Content ?? string.Empty;
            }
            catch (Exception ex)
            {
                // 记录日志并重新抛出带上下文的异常
                Proj.Log.Logger.Instance.ExceptionLog($"RestSharpFunc.GetAsync error - URL: {url}{webApi}, Error: {ex.Message}");
                throw new Exception($"RestSharp GET 请求失败: {webApi}", ex);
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
                // 设置基础地址
                string baseUrl = string.IsNullOrEmpty(url) ? DefaultBaseUrl : url;
                
                // 创建 RestClient
                var options = new RestClientOptions(baseUrl)
                {
                    MaxTimeout = (int)TimeSpan.FromSeconds(DefaultTimeoutSeconds).TotalSeconds
                };
                using var client = new RestClient(options);

                // 创建请求
                var request = new RestRequest(webApi, Method.Get);

                // 发送同步请求
                var response = client.Execute(request);

                // 检查响应状态
                if (!response.IsSuccessful)
                {
                    throw new Exception($"HTTP 请求失败: {response.StatusCode} - {response.ErrorMessage}");
                }

                return response.Content ?? string.Empty;
            }
            catch (Exception ex)
            {
                // 记录日志并重新抛出带上下文的异常
                Proj.Log.Logger.Instance.ExceptionLog($"RestSharpFunc.Get error - URL: {url}{webApi}, Error: {ex.Message}");
                throw new Exception($"RestSharp GET 同步请求失败: {webApi}", ex);
            }
        }

        #endregion

        #region 高级功能

        /// <summary>
        /// 异步发送带自定义头部的 POST 请求
        /// </summary>
        /// <param name="func">功能名称</param>
        /// <param name="data">参数数据</param>
        /// <param name="headers">自定义头部</param>
        /// <param name="webApi">API 端点</param>
        /// <param name="url">基础 URL</param>
        /// <returns>响应内容</returns>
        public static async Task<string> PostWithHeadersAsync(string func, Dictionary<string, object> data,
            Dictionary<string, string> headers, string webApi = "/api/stocker/message", string url = "")
        {
            try
            {
                string baseUrl = string.IsNullOrEmpty(url) ? DefaultBaseUrl : url;

                var options = new RestClientOptions(baseUrl)
                {
                    MaxTimeout = (int)TimeSpan.FromSeconds(DefaultTimeoutSeconds).TotalSeconds
                };
                using var client = new RestClient(options);

                var request = new RestRequest(webApi, Method.Post);

                // 添加自定义头部
                if (headers != null)
                {
                    foreach (var header in headers)
                    {
                        request.AddHeader(header.Key, header.Value);
                    }
                }

                var requestBody = new
                {
                    Function = func,
                    Parameters = data
                };

                request.AddJsonBody(requestBody);
                request.AddHeader("Content-Type", "application/json");

                var response = await client.ExecuteAsync(request);

                if (!response.IsSuccessful)
                {
                    throw new Exception($"HTTP 请求失败: {response.StatusCode} - {response.ErrorMessage}");
                }

                return response.Content ?? string.Empty;
            }
            catch (Exception ex)
            {
                Proj.Log.Logger.Instance.ExceptionLog($"RestSharpFunc.PostWithHeadersAsync error - Function: {func}, URL: {url}{webApi}, Error: {ex.Message}");
                throw new Exception($"RestSharp POST 带头部请求失败: {func}", ex);
            }
        }

        /// <summary>
        /// 异步发送带认证的 POST 请求
        /// </summary>
        /// <param name="func">功能名称</param>
        /// <param name="data">参数数据</param>
        /// <param name="bearerToken">Bearer Token</param>
        /// <param name="webApi">API 端点</param>
        /// <param name="url">基础 URL</param>
        /// <returns>响应内容</returns>
        public static async Task<string> PostWithAuthAsync(string func, Dictionary<string, object> data,
            string bearerToken, string webApi = "/api/stocker/message", string url = "")
        {
            try
            {
                string baseUrl = string.IsNullOrEmpty(url) ? DefaultBaseUrl : url;

                var options = new RestClientOptions(baseUrl)
                {
                    MaxTimeout = (int)TimeSpan.FromSeconds(DefaultTimeoutSeconds).TotalSeconds
                };
                using var client = new RestClient(options);

                var request = new RestRequest(webApi, Method.Post);

                // 添加认证头部
                if (!string.IsNullOrEmpty(bearerToken))
                {
                    request.AddHeader("Authorization", $"Bearer {bearerToken}");
                }

                var requestBody = new
                {
                    Function = func,
                    Parameters = data
                };

                request.AddJsonBody(requestBody);
                request.AddHeader("Content-Type", "application/json");

                var response = await client.ExecuteAsync(request);

                if (!response.IsSuccessful)
                {
                    throw new Exception($"HTTP 请求失败: {response.StatusCode} - {response.ErrorMessage}");
                }

                return response.Content ?? string.Empty;
            }
            catch (Exception ex)
            {
                Proj.Log.Logger.Instance.ExceptionLog($"RestSharpFunc.PostWithAuthAsync error - Function: {func}, URL: {url}{webApi}, Error: {ex.Message}");
                throw new Exception($"RestSharp POST 认证请求失败: {func}", ex);
            }
        }

        /// <summary>
        /// 异步发送带重试机制的 POST 请求
        /// </summary>
        /// <param name="func">功能名称</param>
        /// <param name="data">参数数据</param>
        /// <param name="maxRetries">最大重试次数</param>
        /// <param name="retryDelayMs">重试延迟（毫秒）</param>
        /// <param name="webApi">API 端点</param>
        /// <param name="url">基础 URL</param>
        /// <returns>响应内容</returns>
        public static async Task<string> PostWithRetryAsync(string func, Dictionary<string, object> data,
            int maxRetries = 3, int retryDelayMs = 1000, string webApi = "/api/stocker/message", string url = "")
        {
            Exception lastException = null;

            for (int attempt = 0; attempt <= maxRetries; attempt++)
            {
                try
                {
                    return await PostAsync(func, data, webApi, url);
                }
                catch (Exception ex)
                {
                    lastException = ex;

                    if (attempt < maxRetries)
                    {
                        Proj.Log.Logger.Instance.Warning($"RestSharpFunc.PostWithRetryAsync 重试 {attempt + 1}/{maxRetries} - Function: {func}, Error: {ex.Message}");
                        await Task.Delay(retryDelayMs);
                    }
                }
            }

            Proj.Log.Logger.Instance.ExceptionLog($"RestSharpFunc.PostWithRetryAsync 所有重试失败 - Function: {func}, URL: {url}{webApi}, Error: {lastException?.Message}");
            throw new Exception($"RestSharp POST 重试请求失败: {func} (重试 {maxRetries} 次)", lastException);
        }

        /// <summary>
        /// 获取详细的响应信息（包括状态码、头部等）
        /// </summary>
        /// <param name="func">功能名称</param>
        /// <param name="data">参数数据</param>
        /// <param name="webApi">API 端点</param>
        /// <param name="url">基础 URL</param>
        /// <returns>RestResponse 对象</returns>
        public static async Task<RestResponse> PostDetailedAsync(string func, Dictionary<string, object> data,
            string webApi = "/api/stocker/message", string url = "")
        {
            try
            {
                string baseUrl = string.IsNullOrEmpty(url) ? DefaultBaseUrl : url;

                var options = new RestClientOptions(baseUrl)
                {
                    MaxTimeout = (int)TimeSpan.FromSeconds(DefaultTimeoutSeconds).TotalSeconds
                };
                using var client = new RestClient(options);

                var request = new RestRequest(webApi, Method.Post);

                var requestBody = new
                {
                    Function = func,
                    Parameters = data
                };

                request.AddJsonBody(requestBody);
                request.AddHeader("Content-Type", "application/json");

                var response = await client.ExecuteAsync(request);
                return response;
            }
            catch (Exception ex)
            {
                Proj.Log.Logger.Instance.ExceptionLog($"RestSharpFunc.PostDetailedAsync error - Function: {func}, URL: {url}{webApi}, Error: {ex.Message}");
                throw new Exception($"RestSharp POST 详细请求失败: {func}", ex);
            }
        }

        #endregion

        #region 工具方法

        /// <summary>
        /// 创建配置好的 RestClient
        /// </summary>
        /// <param name="baseUrl">基础 URL</param>
        /// <param name="timeoutSeconds">超时时间（秒）</param>
        /// <returns>配置好的 RestClient</returns>
        public static RestClient CreateClient(string baseUrl = "", int timeoutSeconds = 30)
        {
            string url = string.IsNullOrEmpty(baseUrl) ? DefaultBaseUrl : baseUrl;

            var options = new RestClientOptions(url)
            {
                MaxTimeout = (int)TimeSpan.FromSeconds(timeoutSeconds).TotalSeconds
            };

            return new RestClient(options);
        }

        /// <summary>
        /// 检查服务是否可用
        /// </summary>
        /// <param name="url">基础 URL</param>
        /// <param name="healthCheckApi">健康检查端点</param>
        /// <returns>是否可用</returns>
        public static async Task<bool> IsServiceAvailableAsync(string url = "", string healthCheckApi = "/api/health")
        {
            try
            {
                await GetAsync(healthCheckApi, url);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 验证 API 响应是否成功
        /// </summary>
        /// <param name="response">API 响应对象</param>
        /// <param name="logPrefix">日志前缀</param>
        /// <returns>是否成功</returns>
        public static bool ValidateApiResponse(ApiResponse response, string logPrefix = "")
        {
            if (response == null)
            {
                Proj.Log.Logger.Instance.Warning($"{logPrefix} API响应为空");
                return false;
            }

            if (response.IsFailure)
            {
                Proj.Log.Logger.Instance.Warning($"{logPrefix} API调用失败: {response.ErrorMessage}");
                return false;
            }

            return true;
        }

        /// <summary>
        /// 验证泛型 API 响应是否成功
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="response">API 响应对象</param>
        /// <param name="logPrefix">日志前缀</param>
        /// <returns>是否成功</returns>
        public static bool ValidateApiResponse<T>(ApiResponse<T> response, string logPrefix = "")
        {
            if (response == null)
            {
                Proj.Log.Logger.Instance.Warning($"{logPrefix} API响应为空");
                return false;
            }

            if (response.IsFailure)
            {
                Proj.Log.Logger.Instance.Warning($"{logPrefix} API调用失败: {response.ErrorMessage}");
                return false;
            }

            return true;
        }

        #endregion

        #region 统一返回格式处理

        /// <summary>
        /// 解析统一的 API 响应格式
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="jsonResponse">JSON 响应字符串</param>
        /// <returns>解析后的 API 响应对象</returns>
        public static ApiResponse<T> ParseApiResponse<T>(string jsonResponse)
        {
            try
            {
                if (string.IsNullOrEmpty(jsonResponse))
                {
                    return ApiResponse<T>.CreateFailure("响应内容为空");
                }

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };

                var response = JsonSerializer.Deserialize<ApiResponse<T>>(jsonResponse, options);
                return response ?? ApiResponse<T>.CreateFailure("JSON 反序列化失败");
            }
            catch (JsonException ex)
            {
                Proj.Log.Logger.Instance.ExceptionLog($"RestSharpFunc.ParseApiResponse JSON解析失败: {ex.Message}, Response: {jsonResponse}");
                return ApiResponse<T>.CreateFailure($"JSON 解析失败: {ex.Message}");
            }
            catch (Exception ex)
            {
                Proj.Log.Logger.Instance.ExceptionLog($"RestSharpFunc.ParseApiResponse 解析失败: {ex.Message}, Response: {jsonResponse}");
                return ApiResponse<T>.CreateFailure($"响应解析失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 解析无泛型的 API 响应格式
        /// </summary>
        /// <param name="jsonResponse">JSON 响应字符串</param>
        /// <returns>解析后的 API 响应对象</returns>
        //public static ApiResponse ParseApiResponse(string jsonResponse)
        //{
        //    return ParseApiResponse<object>(jsonResponse).Data;
        //}

        /// <summary>
        /// 异步发送 POST 请求并解析统一返回格式
        /// </summary>
        /// <typeparam name="T">期望的数据类型</typeparam>
        /// <param name="func">功能名称</param>
        /// <param name="data">参数数据</param>
        /// <param name="webApi">API 端点</param>
        /// <param name="url">基础 URL</param>
        /// <returns>解析后的 API 响应对象</returns>
        public static async Task<ApiResponse<T>> PostApiAsync<T>(string func, Dictionary<string, object> data,
            string webApi = "/api/stocker/message", string url = "")
        {
            try
            {
                string jsonResponse = await PostAsync(func, data, webApi, url);
                return ParseApiResponse<T>(jsonResponse);
            }
            catch (Exception ex)
            {
                Proj.Log.Logger.Instance.ExceptionLog($"RestSharpFunc.PostApiAsync 请求失败: {ex.Message}");
                return ApiResponse<T>.CreateFailure($"请求失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 同步发送 POST 请求并解析统一返回格式
        /// </summary>
        /// <typeparam name="T">期望的数据类型</typeparam>
        /// <param name="func">功能名称</param>
        /// <param name="data">参数数据</param>
        /// <param name="webApi">API 端点</param>
        /// <param name="url">基础 URL</param>
        /// <returns>解析后的 API 响应对象</returns>
        public static ApiResponse<T> PostApi<T>(string func, Dictionary<string, object> data,
            string webApi = "/api/stocker/message", string url = "")
        {
            try
            {
                string jsonResponse = Post(func, data, webApi, url);
                return ParseApiResponse<T>(jsonResponse);
            }
            catch (Exception ex)
            {
                Proj.Log.Logger.Instance.ExceptionLog($"RestSharpFunc.PostApi 请求失败: {ex.Message}");
                return ApiResponse<T>.CreateFailure($"请求失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 异步发送 POST 请求并解析统一返回格式（无泛型）
        /// </summary>
        /// <param name="func">功能名称</param>
        /// <param name="data">参数数据</param>
        /// <param name="webApi">API 端点</param>
        /// <param name="url">基础 URL</param>
        /// <returns>解析后的 API 响应对象</returns>
        //public static async Task<ApiResponse> PostApiAsync(string func, Dictionary<string, object> data,
        //    string webApi = "/api/stocker/message", string url = "")
        //{
        //    try
        //    {
        //        string jsonResponse = await PostAsync(func, data, webApi, url);
        //        return ParseApiResponse(jsonResponse);
        //    }
        //    catch (Exception ex)
        //    {
        //        Proj.Log.Logger.Instance.ExceptionLog($"RestSharpFunc.PostApiAsync 请求失败: {ex.Message}");
        //        return ApiResponse.CreateFailure($"请求失败: {ex.Message}");
        //    }
        //}

        /// <summary>
        /// 同步发送 POST 请求并解析统一返回格式（无泛型）
        /// </summary>
        /// <param name="func">功能名称</param>
        /// <param name="data">参数数据</param>
        /// <param name="webApi">API 端点</param>
        /// <param name="url">基础 URL</param>
        /// <returns>解析后的 API 响应对象</returns>
        //public static ApiResponse PostApi(string func, Dictionary<string, object> data,
        //    string webApi = "/api/stocker/message", string url = "")
        //{
        //    try
        //    {
        //        string jsonResponse = Post(func, data, webApi, url);
        //        return ParseApiResponse(jsonResponse);
        //    }
        //    catch (Exception ex)
        //    {
        //        Proj.Log.Logger.Instance.ExceptionLog($"RestSharpFunc.PostApi 请求失败: {ex.Message}");
        //        return ApiResponse.CreateFailure($"请求失败: {ex.Message}");
        //    }
        //}

        /// <summary>
        /// 异步发送 GET 请求并解析统一返回格式
        /// </summary>
        /// <typeparam name="T">期望的数据类型</typeparam>
        /// <param name="webApi">API 端点</param>
        /// <param name="url">基础 URL</param>
        /// <returns>解析后的 API 响应对象</returns>
        public static async Task<ApiResponse<T>> GetApiAsync<T>(string webApi = "/api/stocker/test", string url = "")
        {
            try
            {
                string jsonResponse = await GetAsync(webApi, url);
                return ParseApiResponse<T>(jsonResponse);
            }
            catch (Exception ex)
            {
                Proj.Log.Logger.Instance.ExceptionLog($"RestSharpFunc.GetApiAsync 请求失败: {ex.Message}");
                return ApiResponse<T>.CreateFailure($"请求失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 同步发送 GET 请求并解析统一返回格式
        /// </summary>
        /// <typeparam name="T">期望的数据类型</typeparam>
        /// <param name="webApi">API 端点</param>
        /// <param name="url">基础 URL</param>
        /// <returns>解析后的 API 响应对象</returns>
        public static ApiResponse<T> GetApi<T>(string webApi = "/api/stocker/test", string url = "")
        {
            try
            {
                string jsonResponse = Get(webApi, url);
                return ParseApiResponse<T>(jsonResponse);
            }
            catch (Exception ex)
            {
                Proj.Log.Logger.Instance.ExceptionLog($"RestSharpFunc.GetApi 请求失败: {ex.Message}");
                return ApiResponse<T>.CreateFailure($"请求失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 带重试机制的 API 请求
        /// </summary>
        /// <typeparam name="T">期望的数据类型</typeparam>
        /// <param name="func">功能名称</param>
        /// <param name="data">参数数据</param>
        /// <param name="maxRetries">最大重试次数</param>
        /// <param name="retryDelayMs">重试延迟（毫秒）</param>
        /// <param name="webApi">API 端点</param>
        /// <param name="url">基础 URL</param>
        /// <returns>解析后的 API 响应对象</returns>
        public static async Task<ApiResponse<T>> PostApiWithRetryAsync<T>(string func, Dictionary<string, object> data,
            int maxRetries = 3, int retryDelayMs = 1000, string webApi = "/api/stocker/message", string url = "")
        {
            ApiResponse<T> lastResponse = null;

            for (int attempt = 0; attempt <= maxRetries; attempt++)
            {
                try
                {
                    var response = await PostApiAsync<T>(func, data, webApi, url);

                    // 如果成功，直接返回
                    if (response.IsSuccess)
                    {
                        return response;
                    }

                    lastResponse = response;

                    if (attempt < maxRetries)
                    {
                        Proj.Log.Logger.Instance.Warning($"RestSharpFunc.PostApiWithRetryAsync 重试 {attempt + 1}/{maxRetries} - Function: {func}, Error: {response.ErrorMessage}");
                        await Task.Delay(retryDelayMs);
                    }
                }
                catch (Exception ex)
                {
                    lastResponse = ApiResponse<T>.CreateFailure($"请求异常: {ex.Message}");

                    if (attempt < maxRetries)
                    {
                        Proj.Log.Logger.Instance.Warning($"RestSharpFunc.PostApiWithRetryAsync 重试 {attempt + 1}/{maxRetries} - Function: {func}, Exception: {ex.Message}");
                        await Task.Delay(retryDelayMs);
                    }
                }
            }

            Proj.Log.Logger.Instance.ExceptionLog($"RestSharpFunc.PostApiWithRetryAsync 所有重试失败 - Function: {func}, URL: {url}{webApi}");
            return lastResponse ?? ApiResponse<T>.CreateFailure($"重试请求失败: {func} (重试 {maxRetries} 次)");
        }

        /// <summary>
        /// 优化的服务端发送消息方法（兼容 WCF 接口，返回详细结果）
        /// </summary>
        /// <param name="function">功能名称</param>
        /// <param name="parameters">参数字典</param>
        /// <returns>API 响应结果</returns>
        //public static ApiResponse ServerSendMessageApi(string function, Dictionary<string, object> parameters)
        //{
        //    try
        //    {
        //        return PostApi(function, parameters);
        //    }
        //    catch (Exception ex)
        //    {
        //        Proj.Log.Logger.Instance.ExceptionLog($"RestSharpFunc.ServerSendMessageApi error - Function: {function}, Error: {ex.Message}");
        //        return ApiResponse.CreateFailure($"发送消息失败: {ex.Message}");
        //    }
        //}

        #endregion
    }
}
