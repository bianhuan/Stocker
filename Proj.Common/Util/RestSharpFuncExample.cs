using RestSharp;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Proj.Common.Models;

namespace Proj.Common.Util
{
    /// <summary>
    /// RestSharpFunc 使用示例和测试类
    /// </summary>
    public class RestSharpFuncExample
    {
        /// <summary>
        /// 基本 POST 请求示例
        /// </summary>
        public static async Task BasicPostExample()
        {
            try
            {
                var parameters = new Dictionary<string, object>
                {
                    { "carrierId", "CARR001" },
                    { "sourceLocation", "PORT01" },
                    { "destLocation", "SHELF01" },
                    { "priority", 1 }
                };

                // 异步调用
                string response = await RestSharpFunc.PostAsync("TransferCarrier", parameters);
                Console.WriteLine($"异步响应: {response}");

                // 同步调用
                string syncResponse = RestSharpFunc.Post("TransferCarrier", parameters);
                Console.WriteLine($"同步响应: {syncResponse}");

                // 兼容 WCF 接口调用
                bool success = RestSharpFunc.ServerSendMessage("TransferCarrier", parameters);
                Console.WriteLine($"发送成功: {success}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"基本 POST 请求失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 基本 GET 请求示例
        /// </summary>
        public static async Task BasicGetExample()
        {
            try
            {
                // 异步调用
                string response = await RestSharpFunc.GetAsync("/api/stocker/status");
                Console.WriteLine($"异步 GET 响应: {response}");

                // 同步调用
                string syncResponse = RestSharpFunc.Get("/api/stocker/status");
                Console.WriteLine($"同步 GET 响应: {syncResponse}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"基本 GET 请求失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 带自定义头部的请求示例
        /// </summary>
        public static async Task CustomHeadersExample()
        {
            try
            {
                var parameters = new Dictionary<string, object>
                {
                    { "eventId", 101 },
                    { "eventData", "Transfer completed" }
                };

                var headers = new Dictionary<string, string>
                {
                    { "X-Client-Version", "1.0.0" },
                    { "X-Request-ID", Guid.NewGuid().ToString() },
                    { "X-Timestamp", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss.fffZ") }
                };

                string response = await RestSharpFunc.PostWithHeadersAsync("PostEvent", parameters, headers);
                Console.WriteLine($"带头部的响应: {response}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"自定义头部请求失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 带认证的请求示例
        /// </summary>
        public static async Task AuthenticationExample()
        {
            try
            {
                var parameters = new Dictionary<string, object>
                {
                    { "alarmId", 1001 },
                    { "alarmText", "Temperature High" },
                    { "isSet", true }
                };

                string bearerToken = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."; // 示例 token

                string response = await RestSharpFunc.PostWithAuthAsync("PostAlarm", parameters, bearerToken);
                Console.WriteLine($"认证请求响应: {response}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"认证请求失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 带重试机制的请求示例
        /// </summary>
        public static async Task RetryExample()
        {
            try
            {
                var parameters = new Dictionary<string, object>
                {
                    { "command", "SCAN" },
                    { "zone", "ZONE01" }
                };

                // 最多重试 3 次，每次间隔 2 秒
                string response = await RestSharpFunc.PostWithRetryAsync("ExecuteCommand", parameters, 
                    maxRetries: 3, retryDelayMs: 2000);
                Console.WriteLine($"重试请求响应: {response}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"重试请求失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 详细响应信息示例
        /// </summary>
        public static async Task DetailedResponseExample()
        {
            try
            {
                var parameters = new Dictionary<string, object>
                {
                    { "query", "SELECT * FROM carriers" }
                };

                var response = await RestSharpFunc.PostDetailedAsync("ExecuteQuery", parameters);
                
                Console.WriteLine($"状态码: {response.StatusCode}");
                Console.WriteLine($"内容长度: {response.ContentLength}");
                Console.WriteLine($"内容类型: {response.ContentType}");
                Console.WriteLine($"响应内容: {response.Content}");

                // 检查响应头
                foreach (var header in response.Headers)
                {
                    Console.WriteLine($"头部 {header.Name}: {header.Value}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"详细响应请求失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 服务可用性检查示例
        /// </summary>
        public static async Task ServiceAvailabilityExample()
        {
            try
            {
                bool isAvailable = await RestSharpFunc.IsServiceAvailableAsync();
                Console.WriteLine($"默认服务可用性: {isAvailable}");

                bool isCustomServiceAvailable = await RestSharpFunc.IsServiceAvailableAsync("http://localhost:8080", "/health");
                Console.WriteLine($"自定义服务可用性: {isCustomServiceAvailable}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"服务可用性检查失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 自定义 RestClient 使用示例
        /// </summary>
        public static async Task CustomClientExample()
        {
            try
            {
                using var client = RestSharpFunc.CreateClient("http://localhost:9900", 60);
                
                var request = new RestSharp.RestRequest("/api/custom/endpoint", RestSharp.Method.Post);
                request.AddBody(new { message = "Hello from custom client" });
                var response = await client.ExecuteAsync(request);
                Console.WriteLine($"自定义客户端响应: {response.Content}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"自定义客户端请求失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 统一返回格式处理示例
        /// </summary>
        public static async Task ApiResponseExample()
        {
            try
            {
                var parameters = new Dictionary<string, object>
                {
                    { "carrierId", "CARR001" },
                    { "sourceLocation", "PORT01" },
                    { "destLocation", "SHELF01" }
                };

                // 1. 使用泛型方法，期望返回 bool 类型数据
                var boolResponse = await RestSharpFunc.PostApiAsync<bool>("TransferCarrier", parameters);
                if (boolResponse.IsSuccess)
                {
                    Console.WriteLine($"传输成功: {boolResponse.Data}");
                    Console.WriteLine($"时间戳: {boolResponse.Timestamp}");
                }
                else
                {
                    Console.WriteLine($"传输失败: {boolResponse.ErrorMessage}");
                }

                // 2. 使用无泛型方法
                //var response = await RestSharpFunc.PostApiAsync("GetCarrierInfo", parameters);
                //if (RestSharpFunc.ValidateApiResponse(response, "[GetCarrierInfo]"))
                //{
                //    Console.WriteLine($"获取载具信息成功: {response.Data}");
                //}

                // 3. 同步调用
                var syncResponse = RestSharpFunc.PostApi<string>("GetStatus", parameters);
                if (syncResponse.IsSuccess)
                {
                    Console.WriteLine($"状态: {syncResponse.Data}");
                }

                // 4. 带重试的 API 调用
                var retryResponse = await RestSharpFunc.PostApiWithRetryAsync<bool>("CriticalOperation", parameters, 3, 1000);
                if (retryResponse.IsSuccess)
                {
                    Console.WriteLine($"关键操作成功: {retryResponse.Data}");
                }

                // 5. 优化的服务端发送消息
                //var serverResponse = RestSharpFunc.ServerSendMessageApi("NotifyClient", parameters);
                //if (serverResponse.IsSuccess)
                //{
                //    Console.WriteLine("通知客户端成功");
                //}
                //else
                //{
                //    Console.WriteLine($"通知客户端失败: {serverResponse.ErrorMessage}");
                //}

                // 6. GET 请求示例
                var getResponse = await RestSharpFunc.GetApiAsync<List<string>>("/api/stocker/carriers");
                if (getResponse.IsSuccess && getResponse.Data != null)
                {
                    Console.WriteLine($"获取到 {getResponse.Data.Count} 个载具");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"统一返回格式示例失败: {ex.Message}");
            }
        }

        /// <summary>
        /// JSON 解析示例
        /// </summary>
        public static void JsonParsingExample()
        {
            try
            {
                // 模拟服务器返回的 JSON 字符串
                string successJson = "{\"success\":true,\"data\":true,\"errorMessage\":null,\"timestamp\":\"2025-08-11T16:51:22.264807+08:00\"}";
                string failureJson = "{\"success\":false,\"data\":null,\"errorMessage\":\"操作失败\",\"timestamp\":\"2025-08-11T16:51:22.264807+08:00\"}";

                // 解析成功响应
                var successResponse = RestSharpFunc.ParseApiResponse<bool>(successJson);
                Console.WriteLine($"成功响应 - Success: {successResponse.Success}, Data: {successResponse.Data}");

                // 解析失败响应
                var failureResponse = RestSharpFunc.ParseApiResponse<bool>(failureJson);
                Console.WriteLine($"失败响应 - Success: {failureResponse.Success}, Error: {failureResponse.ErrorMessage}");

                // 解析复杂数据类型
                string complexJson = "{\"success\":true,\"data\":{\"id\":\"CARR001\",\"status\":\"Ready\"},\"errorMessage\":null,\"timestamp\":\"2025-08-11T16:51:22.264807+08:00\"}";
                var complexResponse = RestSharpFunc.ParseApiResponse<Dictionary<string, object>>(complexJson);
                if (complexResponse.IsSuccess && complexResponse.Data != null)
                {
                    Console.WriteLine($"复杂数据解析成功，包含 {complexResponse.Data.Count} 个字段");
                }

                // 验证响应
                if (RestSharpFunc.ValidateApiResponse(successResponse, "[测试]"))
                {
                    Console.WriteLine("响应验证通过");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"JSON 解析示例失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 运行所有示例
        /// </summary>
        public static async Task RunAllExamples()
        {
            Console.WriteLine("=== RestSharpFunc 使用示例 ===\n");

            Console.WriteLine("1. 基本 POST 请求示例:");
            await BasicPostExample();
            Console.WriteLine();

            Console.WriteLine("2. 基本 GET 请求示例:");
            await BasicGetExample();
            Console.WriteLine();

            Console.WriteLine("3. 自定义头部请求示例:");
            await CustomHeadersExample();
            Console.WriteLine();

            Console.WriteLine("4. 认证请求示例:");
            await AuthenticationExample();
            Console.WriteLine();

            Console.WriteLine("5. 重试机制示例:");
            await RetryExample();
            Console.WriteLine();

            Console.WriteLine("6. 详细响应信息示例:");
            await DetailedResponseExample();
            Console.WriteLine();

            Console.WriteLine("7. 服务可用性检查示例:");
            await ServiceAvailabilityExample();
            Console.WriteLine();

            Console.WriteLine("8. 自定义客户端示例:");
            await CustomClientExample();
            Console.WriteLine();

            Console.WriteLine("9. 统一返回格式处理示例:");
            await ApiResponseExample();
            Console.WriteLine();

            Console.WriteLine("10. JSON 解析示例:");
            JsonParsingExample();
            Console.WriteLine();

            Console.WriteLine("=== 所有示例执行完成 ===");
        }
    }
}
