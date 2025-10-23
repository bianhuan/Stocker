using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Proj.Common.Models
{
    /// <summary>
    /// 统一的 API 响应格式
    /// </summary>
    /// <typeparam name="T">数据类型</typeparam>
    public class ApiResponse<T>
    {
        /// <summary>
        /// 是否成功
        /// </summary>
        [JsonPropertyName("success")]
        public bool Success { get; set; }

        /// <summary>
        /// 响应数据
        /// </summary>
        [JsonPropertyName("data")]
        public T? Data { get; set; }

        /// <summary>
        /// 错误消息
        /// </summary>
        [JsonPropertyName("errorMessage")]
        public string? ErrorMessage { get; set; }

        /// <summary>
        /// 时间戳
        /// </summary>
        [JsonPropertyName("timestamp")]
        public DateTimeOffset Timestamp { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public ApiResponse()
        {
            Timestamp = DateTimeOffset.Now;
        }

        /// <summary>
        /// 成功响应构造函数
        /// </summary>
        /// <param name="data">响应数据</param>
        public ApiResponse(T data) : this()
        {
            Success = true;
            Data = data;
            ErrorMessage = null;
        }

        /// <summary>
        /// 失败响应构造函数
        /// </summary>
        /// <param name="errorMessage">错误消息</param>
        public ApiResponse(string errorMessage) : this()
        {
            Success = false;
            Data = default(T);
            ErrorMessage = errorMessage;
        }

        /// <summary>
        /// 创建成功响应
        /// </summary>
        /// <param name="data">响应数据</param>
        /// <returns>成功响应</returns>
        public static ApiResponse<T> CreateSuccess(T data)
        {
            return new ApiResponse<T>(data);
        }

        /// <summary>
        /// 创建失败响应
        /// </summary>
        /// <param name="errorMessage">错误消息</param>
        /// <returns>失败响应</returns>
        public static ApiResponse<T> CreateFailure(string errorMessage)
        {
            return new ApiResponse<T>(errorMessage);
        }

        /// <summary>
        /// 判断是否成功
        /// </summary>
        public bool IsSuccess => Success;

        /// <summary>
        /// 判断是否失败
        /// </summary>
        public bool IsFailure => !Success;

        /// <summary>
        /// 转换为字符串
        /// </summary>
        /// <returns>JSON 字符串</returns>
        public override string ToString()
        {
            return JsonSerializer.Serialize(this, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = false
            });
        }
    }

    /// <summary>
    /// 无泛型的 API 响应格式（用于不需要返回数据的场景）
    /// </summary>
    public class ApiResponse : ApiResponse<object>
    {
        /// <summary>
        /// 默认构造函数
        /// </summary>
        public ApiResponse() : base() { }

        /// <summary>
        /// 成功响应构造函数
        /// </summary>
        /// <param name="data">响应数据</param>
        public ApiResponse(object data) : base(data) { }

        /// <summary>
        /// 失败响应构造函数
        /// </summary>
        /// <param name="errorMessage">错误消息</param>
        public ApiResponse(string errorMessage) : base(errorMessage) { }

        /// <summary>
        /// 创建成功响应（无数据）
        /// </summary>
        /// <returns>成功响应</returns>
        public static ApiResponse CreateSuccess()
        {
            return new ApiResponse(true);
        }

        /// <summary>
        /// 创建成功响应（带数据）
        /// </summary>
        /// <param name="data">响应数据</param>
        /// <returns>成功响应</returns>
        public static new ApiResponse CreateSuccess(object data)
        {
            return new ApiResponse(data);
        }

        /// <summary>
        /// 创建失败响应
        /// </summary>
        /// <param name="errorMessage">错误消息</param>
        /// <returns>失败响应</returns>
        public static new ApiResponse CreateFailure(string errorMessage)
        {
            return new ApiResponse(errorMessage);
        }
    }
}
