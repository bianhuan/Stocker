using System;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks;

namespace Proj.API.Helpers
{

    public class HttpPostHelper
    {
        private static readonly HttpClient _httpClient = new HttpClient();

        public static async Task<string> PostAsync(string url, string jsonBody)
        {
            var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
            HttpResponseMessage response = await _httpClient.PostAsync(url, content);

            response.EnsureSuccessStatusCode(); // 如果非 200 会抛异常
            return await response.Content.ReadAsStringAsync();
        }
    }
    public class ClientMessageRequest
    {
        /// <summary>
        /// 功能名称
        /// </summary>
        [Required]
        public string Function { get; set; } = string.Empty;

        /// <summary>
        /// 参数字典
        /// </summary>
        public Dictionary<string, object> Parameters { get; set; } = new();
    }
}
