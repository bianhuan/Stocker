# RestSharpFunc vs HttpFunc 对比说明

## 概述

`RestSharpFunc` 是基于 RestSharp 库实现的 HTTP 工具类，提供与 `HttpFunc` 相同的功能，但具有更多高级特性和更好的性能。

## 功能对比

### 基本功能（完全兼容）

| 功能 | HttpFunc | RestSharpFunc | 说明 |
|------|----------|---------------|------|
| 异步 POST | ✅ | ✅ | `PostAsync()` |
| 同步 POST | ✅ | ✅ | `Post()` |
| 异步 GET | ✅ | ✅ | `GetAsync()` |
| 同步 GET | ✅ | ✅ | `Get()` |
| WCF 兼容接口 | ✅ | ✅ | `ServerSendMessage()` |
| 错误处理 | ✅ | ✅ | 异常处理和日志记录 |
| 超时设置 | ✅ | ✅ | 默认 30 秒 |

### 高级功能（RestSharpFunc 独有）

| 功能 | HttpFunc | RestSharpFunc | 说明 |
|------|----------|---------------|------|
| 自定义头部 | ❌ | ✅ | `PostWithHeadersAsync()` |
| Bearer Token 认证 | ❌ | ✅ | `PostWithAuthAsync()` |
| 重试机制 | ❌ | ✅ | `PostWithRetryAsync()` |
| 详细响应信息 | ❌ | ✅ | `PostDetailedAsync()` |
| 服务可用性检查 | ❌ | ✅ | `IsServiceAvailableAsync()` |
| 自定义客户端创建 | ❌ | ✅ | `CreateClient()` |
| 统一返回格式解析 | ❌ | ✅ | `PostApiAsync<T>()`, `ParseApiResponse<T>()` |
| 响应验证 | ❌ | ✅ | `ValidateApiResponse()` |

## 使用示例

### 基本用法（与 HttpFunc 完全兼容）

```csharp
// 替换 HttpFunc 为 RestSharpFunc，其他代码无需修改
var parameters = new Dictionary<string, object>
{
    { "carrierId", "CARR001" },
    { "sourceLocation", "PORT01" },
    { "destLocation", "SHELF01" }
};

// 异步调用
string response = await RestSharpFunc.PostAsync("TransferCarrier", parameters);

// 同步调用
string syncResponse = RestSharpFunc.Post("TransferCarrier", parameters);

// WCF 兼容调用
bool success = RestSharpFunc.ServerSendMessage("TransferCarrier", parameters);
```

### 高级用法

#### 1. 带自定义头部的请求

```csharp
var headers = new Dictionary<string, string>
{
    { "X-Client-Version", "1.0.0" },
    { "X-Request-ID", Guid.NewGuid().ToString() }
};

string response = await RestSharpFunc.PostWithHeadersAsync("PostEvent", parameters, headers);
```

#### 2. 带认证的请求

```csharp
string bearerToken = "your-jwt-token";
string response = await RestSharpFunc.PostWithAuthAsync("PostAlarm", parameters, bearerToken);
```

#### 3. 带重试机制的请求

```csharp
// 最多重试 3 次，每次间隔 2 秒
string response = await RestSharpFunc.PostWithRetryAsync("ExecuteCommand", parameters, 
    maxRetries: 3, retryDelayMs: 2000);
```

#### 4. 获取详细响应信息

```csharp
var response = await RestSharpFunc.PostDetailedAsync("ExecuteQuery", parameters);
Console.WriteLine($"状态码: {response.StatusCode}");
Console.WriteLine($"响应时间: {response.ResponseTime}");
Console.WriteLine($"内容: {response.Content}");
```

#### 5. 服务可用性检查

```csharp
bool isAvailable = await RestSharpFunc.IsServiceAvailableAsync();
if (!isAvailable)
{
    Console.WriteLine("服务不可用，请检查连接");
}
```

#### 6. 统一返回格式处理

```csharp
// 统一的返回格式：{"success":true,"data":true,"errorMessage":null,"timestamp":"2025-08-11T16:51:22.264807+08:00"}

// 使用泛型方法，自动解析数据类型
var response = await RestSharpFunc.PostApiAsync<bool>("TransferCarrier", parameters);
if (response.IsSuccess)
{
    Console.WriteLine($"操作成功: {response.Data}");
    Console.WriteLine($"时间戳: {response.Timestamp}");
}
else
{
    Console.WriteLine($"操作失败: {response.ErrorMessage}");
}

// 验证响应
if (RestSharpFunc.ValidateApiResponse(response, "[TransferCarrier]"))
{
    // 处理成功逻辑
}

// 解析复杂数据类型
var carrierResponse = await RestSharpFunc.PostApiAsync<CarrierInfo>("GetCarrierInfo", parameters);
if (carrierResponse.IsSuccess && carrierResponse.Data != null)
{
    Console.WriteLine($"载具ID: {carrierResponse.Data.Id}");
}

// 带重试的 API 调用
var retryResponse = await RestSharpFunc.PostApiWithRetryAsync<bool>("CriticalOperation", parameters, 3, 1000);
```

## 性能优势

### RestSharp 相对于 HttpClient 的优势

1. **更简洁的 API**：RestSharp 提供更直观的 API，减少样板代码
2. **内置序列化**：自动处理 JSON 序列化/反序列化
3. **更好的错误处理**：提供更详细的错误信息和状态码
4. **内置重试机制**：可以轻松实现重试逻辑
5. **更灵活的配置**：支持更多的配置选项

### 内存管理

- RestSharp 自动管理 HttpClient 实例的生命周期
- 避免了 HttpClient 的常见陷阱（如端口耗尽）
- 更好的连接池管理

## 迁移指南

### 从 HttpFunc 迁移到 RestSharpFunc

1. **安装 RestSharp NuGet 包**：
   ```xml
   <PackageReference Include="RestSharp" Version="110.2.0" />
   ```

2. **替换命名空间引用**：
   ```csharp
   // 原来
   using Proj.Common.Util.HttpFunc;
   
   // 现在
   using Proj.Common.Util.RestSharpFunc;
   ```

3. **替换方法调用**：
   ```csharp
   // 原来
   string response = await HttpFunc.PostAsync("function", parameters);
   
   // 现在
   string response = await RestSharpFunc.PostAsync("function", parameters);
   ```

### 渐进式迁移

可以在同一个项目中同时使用 HttpFunc 和 RestSharpFunc：

```csharp
// 对于基本功能，继续使用 HttpFunc
string basicResponse = await HttpFunc.PostAsync("basic", parameters);

// 对于需要高级功能的场景，使用 RestSharpFunc
string advancedResponse = await RestSharpFunc.PostWithRetryAsync("advanced", parameters, 3, 1000);
```

## 最佳实践

### 1. 错误处理

```csharp
try
{
    string response = await RestSharpFunc.PostAsync("function", parameters);
    // 处理成功响应
}
catch (Exception ex)
{
    // RestSharpFunc 会自动记录日志
    // 这里只需要处理业务逻辑
    Console.WriteLine($"请求失败: {ex.Message}");
}
```

### 2. 超时设置

```csharp
// 对于长时间运行的操作，使用自定义超时
using var client = RestSharpFunc.CreateClient("http://localhost:9900", timeoutSeconds: 120);
```

### 3. 重试策略

```csharp
// 对于关键操作，使用重试机制
string response = await RestSharpFunc.PostWithRetryAsync("critical-operation", parameters, 
    maxRetries: 5, retryDelayMs: 2000);
```

### 4. 服务健康检查

```csharp
// 在发送重要请求前检查服务可用性
if (await RestSharpFunc.IsServiceAvailableAsync())
{
    string response = await RestSharpFunc.PostAsync("function", parameters);
}
else
{
    // 处理服务不可用的情况
}
```

## 统一返回格式说明

### 返回格式定义

所有 API 返回统一的 JSON 格式：

```json
{
  "success": true,
  "data": true,
  "errorMessage": null,
  "timestamp": "2025-08-11T16:51:22.264807+08:00"
}
```

### 字段说明

| 字段 | 类型 | 说明 |
|------|------|------|
| `success` | boolean | 操作是否成功，true=成功，false=失败 |
| `data` | T | 返回的数据，类型根据具体 API 而定 |
| `errorMessage` | string | 错误消息，成功时为 null |
| `timestamp` | string | 操作时间戳，ISO 8601 格式 |

### ApiResponse 类

```csharp
public class ApiResponse<T>
{
    public bool Success { get; set; }
    public T? Data { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTimeOffset Timestamp { get; set; }

    // 便捷属性
    public bool IsSuccess => Success;
    public bool IsFailure => !Success;

    // 静态工厂方法
    public static ApiResponse<T> CreateSuccess(T data);
    public static ApiResponse<T> CreateFailure(string errorMessage);
}
```

### 使用方法

#### 1. 基本用法

```csharp
// 发送请求并自动解析
var response = await RestSharpFunc.PostApiAsync<bool>("TransferCarrier", parameters);

// 检查结果
if (response.IsSuccess)
{
    Console.WriteLine($"传输成功: {response.Data}");
}
else
{
    Console.WriteLine($"传输失败: {response.ErrorMessage}");
}
```

#### 2. 复杂数据类型

```csharp
// 定义数据模型
public class CarrierInfo
{
    public string Id { get; set; }
    public string Status { get; set; }
    public string Location { get; set; }
}

// 使用泛型解析
var response = await RestSharpFunc.PostApiAsync<CarrierInfo>("GetCarrierInfo", parameters);
if (response.IsSuccess && response.Data != null)
{
    Console.WriteLine($"载具 {response.Data.Id} 状态: {response.Data.Status}");
}
```

#### 3. 响应验证

```csharp
var response = await RestSharpFunc.PostApiAsync<bool>("Operation", parameters);

// 使用内置验证方法
if (RestSharpFunc.ValidateApiResponse(response, "[Operation]"))
{
    // 验证通过，处理成功逻辑
    ProcessSuccess(response.Data);
}
else
{
    // 验证失败，已自动记录日志
    HandleFailure();
}
```

#### 4. 手动解析 JSON

```csharp
string jsonResponse = await RestSharpFunc.PostAsync("GetData", parameters);
var apiResponse = RestSharpFunc.ParseApiResponse<MyDataType>(jsonResponse);

if (apiResponse.IsSuccess)
{
    // 处理数据
}
```

### 新增 API 方法

| 方法 | 说明 | 返回类型 |
|------|------|----------|
| `PostApiAsync<T>()` | 异步 POST 请求，返回强类型结果 | `ApiResponse<T>` |
| `PostApi<T>()` | 同步 POST 请求，返回强类型结果 | `ApiResponse<T>` |
| `GetApiAsync<T>()` | 异步 GET 请求，返回强类型结果 | `ApiResponse<T>` |
| `GetApi<T>()` | 同步 GET 请求，返回强类型结果 | `ApiResponse<T>` |
| `PostApiWithRetryAsync<T>()` | 带重试的异步 POST 请求 | `ApiResponse<T>` |
| `ParseApiResponse<T>()` | 解析 JSON 为 ApiResponse | `ApiResponse<T>` |
| `ValidateApiResponse()` | 验证响应是否成功 | `bool` |
| `ServerSendMessageApi()` | 优化的服务端消息发送 | `ApiResponse` |

## 总结

`RestSharpFunc` 提供了与 `HttpFunc` 完全兼容的 API，同时增加了许多高级功能，特别是统一返回格式的自动解析和处理。建议在新项目中使用 `RestSharpFunc`，现有项目可以渐进式迁移。

主要优势：
- ✅ 完全向后兼容
- ✅ 统一返回格式自动解析
- ✅ 强类型数据支持
- ✅ 更丰富的功能
- ✅ 更好的性能
- ✅ 更简洁的代码
- ✅ 更强的扩展性
