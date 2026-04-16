using LjdCSSampleApp;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace 昆山曼赫电子科技
{
    internal class MESApiClient鸿海
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl; // MES服务基础地址

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="mesBaseUrl">MES服务基础地址（如http://192.168.1.100:8080）</param>
        public MESApiClient鸿海(string mesBaseUrl)
        {
            // 确保BaseUrl包含协议前缀
            string trimmedUrl = mesBaseUrl.TrimEnd('/');
            if (!trimmedUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) && !trimmedUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                _baseUrl = "http://" + trimmedUrl;
            }
            else
            {
                _baseUrl = trimmedUrl;
            }
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
            _httpClient.Timeout = TimeSpan.FromSeconds(100); // 超时时间
        }

        #region 核心：多语言提示文本（纯传统switch，兼容C#7.3，对接全局Language）
        /// <summary>
        /// 根据全局变量Parameters.systemParam._Language获取多语言提示文本
        /// 纯传统嵌套switch，无C#8.0+语法，兼容7.3及以下
        /// </summary>
        /// <param name="textKey">文本标识关键字</param>
        /// <returns>对应语言的提示模板（带{0}占位符）</returns>
        private string GetLangText(string textKey)
        {
            // 初始化返回值为关键字（兜底）
            string result = textKey;

            // 第一层：判断全局语言（无额外定义，直接对接Parameters.systemParam._Language）
            switch (Parameters.systemParam._Language)
            {
                case "英语":
                    // 第二层：传统switch匹配文本关键字，无递归模式
                    switch (textKey)
                    {
                        case "HttpError": result = "HTTP request exception: {0}"; break;
                        case "JsonError": result = "JSON serialization/deserialization exception: {0}"; break;
                        case "UnknownError": result = "Unknown exception: {0}"; break;
                        case "MesSnFail": result = "MES interface returns failure: {0}"; break;
                        case "MesRouteFail": result = "{0}"; break;
                        case "MesMachineFail": result = "MES returns failure: {0}"; break;
                    }
                    break;

                case "繁体中文":
                    switch (textKey)
                    {
                        case "HttpError": result = "HTTP請求異常：{0}"; break;
                        case "JsonError": result = "JSON序列化/反序列化異常：{0}"; break;
                        case "UnknownError": result = "未知異常：{0}"; break;
                        case "MesSnFail": result = "MES介面返回失敗：{0}"; break;
                        case "MesRouteFail": result = "{0}"; break;
                        case "MesMachineFail": result = "MES返回失敗：{0}"; break;
                    }
                    break;

                case "泰语":
                    switch (textKey)
                    {
                        case "HttpError": result = "ข้อยกเว้นการร้องขอ HTTP：{0}"; break;
                        case "JsonError": result = "ข้อยกเว้นการอนุกรม/ถอดอนุกรม JSON：{0}"; break;
                        case "UnknownError": result = "ข้อยกเว้นที่ไม่รู้จัก：{0}"; break;
                        case "MesSnFail": result = "อินเทอร์เฟซ MES ส่งกลับความล้มเหลว：{0}"; break;
                        case "MesRouteFail": result = "{0}"; break;
                        case "MesMachineFail": result = "MES ส่งกลับความล้มเหลว：{0}"; break;
                    }
                    break;

                case "越语":
                    switch (textKey)
                    {
                        case "HttpError": result = "Lỗi yêu cầu HTTP：{0}"; break;
                        case "JsonError": result = "Lỗi tuần tự hóa/giải tuần tự hóa JSON：{0}"; break;
                        case "UnknownError": result = "Lỗi không xác định：{0}"; break;
                        case "MesSnFail": result = "Giao diện MES trả về thất bại：{0}"; break;
                        case "MesRouteFail": result = "{0}"; break;
                        case "MesMachineFail": result = "MES trả về thất bại：{0}"; break;
                    }
                    break;

                default: // 默认简体中文（兼容未匹配的语言值）
                    switch (textKey)
                    {
                        case "HttpError": result = "HTTP请求异常：{0}"; break;
                        case "JsonError": result = "JSON序列化/反序列化异常：{0}"; break;
                        case "UnknownError": result = "未知异常：{0}"; break;
                        case "MesSnFail": result = "MES接口返回失败：{0}"; break;
                        case "MesRouteFail": result = "{0}"; break;
                        case "MesMachineFail": result = "MES返回失败：{0}"; break;
                    }
                    break;
            }

            return result;
        }
        #endregion

        /// <summary>
        /// 上传SN数据到MES
        /// </summary>
        /// <param name="api">API接口路径</param>
        /// <param name="request">请求参数</param>
        /// <returns>响应结果+多语言错误信息</returns>
        public async Task<(MESUpdateSnResponse Response, string ErrorMsg)> UploadSnDataAsync(string api, MESUpdateSnRequest request)
        {
            try
            {
                var cts = new CancellationTokenSource(TimeSpan.FromSeconds(1));
                // 客户端参数校验
                var (isValid, validateMsg) = request.Validate();
                if (!isValid)
                    return (null, validateMsg);

                // 构建请求URL
                string requestUrl = $"{_baseUrl}{api}";
                // 序列化请求参数
                string jsonContent = JsonConvert.SerializeObject(request);
                Frm_主窗体.logger.Info($"请求参数：{jsonContent}", false);
                StringContent content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                // 发送POST请求
                HttpResponseMessage responseMsg = await _httpClient.PostAsync(requestUrl, content, cts.Token);
                responseMsg.EnsureSuccessStatusCode(); // 抛出HTTP状态码异常

                // 反序列化响应
                string responseJson = await responseMsg.Content.ReadAsStringAsync();
                MESUpdateSnResponse response = JsonConvert.DeserializeObject<MESUpdateSnResponse>(responseJson);

                // 业务状态判断（多语言提示）
                if (response.Status == "NG")
                    return (response, string.Format(GetLangText("MesSnFail"), response.Msg));

                return (response, "");
            }
            catch (HttpRequestException ex)
            {
                return (null, string.Format(GetLangText("HttpError"), ex.Message));
            }
            catch (JsonException ex)
            {
                return (null, string.Format(GetLangText("JsonError"), ex.Message));
            }
            catch (Exception ex)
            {
                return (null, string.Format(GetLangText("UnknownError"), ex.Message));
            }
        }

        /// <summary>
        /// 调用“检查SN路由API”
        /// </summary>
        /// <param name="api">API接口路径</param>
        /// <param name="request">请求参数</param>
        /// <returns>响应结果+多语言错误信息</returns>
        public async Task<(MESCheckSnRouteResponse Response, string ErrorMsg)> CheckSnRouteAsync(string api, MESCheckSnRouteRequest request)
        {
            try
            {
                var cts = new CancellationTokenSource(TimeSpan.FromSeconds(1));
                // 客户端参数校验
                var (isValid, validateMsg) = request.Validate();
                if (!isValid)
                    return (null, validateMsg);

                // 构建请求URL
                string requestUrl = $"{_baseUrl}{api}";
                // 序列化请求参数
                string jsonContent = JsonConvert.SerializeObject(request);
                Frm_主窗体.logger.Info($"请求参数：{jsonContent}", false);
                StringContent content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                // 发送POST请求
                HttpResponseMessage responseMsg = await _httpClient.PostAsync(requestUrl, content, cts.Token);
                responseMsg.EnsureSuccessStatusCode(); // 抛出HTTP状态码异常

                // 反序列化响应
                string responseJson = await responseMsg.Content.ReadAsStringAsync();
                MESCheckSnRouteResponse response = JsonConvert.DeserializeObject<MESCheckSnRouteResponse>(responseJson);

                // 业务状态判断（多语言提示，保留MES原始信息）
                return (response, string.Format(GetLangText("MesRouteFail"), response.Msg));
            }
            catch (HttpRequestException ex)
            {
                return (null, string.Format(GetLangText("HttpError"), ex.Message));
            }
            catch (JsonException ex)
            {
                return (null, string.Format(GetLangText("JsonError"), ex.Message));
            }
            catch (Exception ex)
            {
                return (null, string.Format(GetLangText("UnknownError"), ex.Message));
            }
        }

        /// <summary>
        /// 调用机台数据上传API
        /// </summary>
        /// <param name="api">API接口路径</param>
        /// <param name="request">机台数据请求参数</param>
        /// <returns>响应结果+多语言错误信息</returns>
        public async Task<(MesUploadResponse Response, string ErrorMsg)> UploadMachineDataAsync(string api, MesUploadRequest request)
        {
            try
            {
                var cts = new CancellationTokenSource(TimeSpan.FromSeconds(1));
                // 客户端参数校验
                var (isValid, validateMsg) = request.Validate();
                if (!isValid)
                    return (null, validateMsg);

                // 构建API路径
                string apiUrl = $"{_baseUrl}{api}";
                // 序列化请求参数
                string jsonContent = JsonConvert.SerializeObject(request, Formatting.None);
                Frm_主窗体.logger.Info($"请求参数：{jsonContent}", false);
                StringContent httpContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                // 发送POST请求
                HttpResponseMessage responseMsg = await _httpClient.PostAsync(apiUrl, httpContent, cts.Token);
                responseMsg.EnsureSuccessStatusCode();

                // 反序列化响应
                string responseJson = await responseMsg.Content.ReadAsStringAsync();
                MesUploadResponse mesResponse = JsonConvert.DeserializeObject<MesUploadResponse>(responseJson);

                // 业务状态判断（多语言提示）
                if (mesResponse.Status?.ToUpper() == "NG")
                    return (mesResponse, string.Format(GetLangText("MesMachineFail"), mesResponse.Msg));

                return (mesResponse, string.Empty);
            }
            catch (HttpRequestException ex)
            {
                return (null, string.Format(GetLangText("HttpError"), ex.Message));
            }
            catch (JsonException ex)
            {
                return (null, string.Format(GetLangText("JsonError"), ex.Message));
            }
            catch (Exception ex)
            {
                return (null, string.Format(GetLangText("UnknownError"), ex.Message));
            }
        }


        public async Task<string> UploadMachineDataAsync泽鸿(string api, MesUploadRequest泽鸿 request)
        {
            try
            {
                var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
                // 客户端参数校验
                var (isValid, validateMsg) = request.Validate();
                if (!isValid)
                    return "1";

                // 构建API路径 - 检测api是否为完整URL
                string apiUrl;
                if (Uri.TryCreate(api, UriKind.Absolute, out Uri absoluteUri))
                {
                    // api是完整URL,直接使用
                    apiUrl = api;
                }
                else
                {
                    // api是相对路径,与baseUrl拼接
                    apiUrl = $"{_baseUrl}{api}";
                }

                // 判断是否为Web Service (.asmx) 接口
                bool isWebService = apiUrl.Contains(".asmx");

                // 记录请求URL和类型
                //Frm_主窗体.logger.Info($"请求URL: {apiUrl}", false);
                //Frm_主窗体.logger.Info($"接口类型: {(isWebService ? "Web Service (SOAP)" : "RESTful API (JSON)")}", false);

                StringContent httpContent;

                if (isWebService)
                {
                    // Web Service 调用 - 使用 SOAP 格式
                    string soapXml = BuildSoapEnvelope(request);
                    //Frm_主窗体.logger.Info($"=== SOAP请求内容 ===", false);
                    Frm_主窗体.logger.Info(soapXml, false);
                    //Frm_主窗体.logger.Info($"=== SOAP请求内容结束 ===", false);
                    httpContent = new StringContent(soapXml, Encoding.UTF8, "text/xml");
                }
                else
                {
                    // RESTful API 调用 - 使用 JSON 格式
                    string jsonContent = JsonConvert.SerializeObject(request, Formatting.Indented);
                    //Frm_主窗体.logger.Info($"=== JSON请求内容 ===", false);
                    Frm_主窗体.logger.Info(jsonContent, false);
                    //Frm_主窗体.logger.Info($"=== JSON请求内容结束 ===", false);
                    httpContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                }

                // 发送POST请求
                //Frm_主窗体.logger.Info($"开始发送HTTP POST请求...", false);
                HttpResponseMessage responseMsg = await _httpClient.PostAsync(apiUrl, httpContent, cts.Token);
                //Frm_主窗体.logger.Info($"HTTP状态码: {responseMsg.StatusCode} ({(int)responseMsg.StatusCode})", false);
                responseMsg.EnsureSuccessStatusCode();

                // 反序列化响应
                string responseContent = await responseMsg.Content.ReadAsStringAsync();
                //Frm_主窗体.logger.Info($"=== MES响应内容 ===", false);
                Frm_主窗体.logger.Info(responseContent, false);
               // Frm_主窗体.logger.Info($"=== MES响应内容结束 ===", false);

                string mesResponse;
                if (isWebService)
                {
                    // 解析 SOAP 响应
                    mesResponse = ParseSoapResponse(responseContent);
                    //Frm_主窗体.logger.Info($"SOAP解析结果: {mesResponse}", false);
                }
                else
                {
                    // 解析 JSON 响应
                    mesResponse = JsonConvert.DeserializeObject<string>(responseContent);
                    //Frm_主窗体.logger.Info($"JSON解析结果: {mesResponse}", false);
                }

                // 业务状态判断
                if (mesResponse == "0")
                {
                    //Frm_主窗体.logger.Info($"上传结果: 失败", false);
                    return "0";
                }

                //Frm_主窗体.logger.Info($"上传结果: 成功", false);
                return "1";
            }
            catch (HttpRequestException ex)
            {
                Frm_主窗体.logger.Error($"HTTP请求异常: {ex.Message}", false);
                return "0";
            }
            catch (JsonException ex)
            {
                Frm_主窗体.logger.Error($"JSON序列化/反序列化异常: {ex.Message}", false);
                return "0";
            }
            catch (Exception ex)
            {
                Frm_主窗体.logger.Error($"未知异常: {ex.Message}", false);
                return "1";
            }
        }

        /// <summary>
        /// 构建 SOAP 请求信封
        /// </summary>
        private string BuildSoapEnvelope(MesUploadRequest泽鸿 request)
        {
            // 使用长字符串拼接Test_list
            string testList = string.Join(",", request.Test_list);
            string soapEnvelope = $@"<?xml version=""1.0"" encoding=""utf-8""?>
                <soap:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"">
            <soap:Body>
                <MZ_Data_Insert xmlns=""http://tempuri.org/"">
                <Station>{request.Station}</Station>
                <Barcode>{request.Barcode}</Barcode>
                <States>{request.States}</States>
                <Test_list>{testList}</Test_list>
                <Testtime>{request.Testtime}</Testtime>
                </MZ_Data_Insert>
            </soap:Body>
            </soap:Envelope>";

            return soapEnvelope;
        }

        /// <summary>
        /// 解析 SOAP 响应
        /// </summary>
        private string ParseSoapResponse(string soapResponse)
        {
            try
            {
                // 尝试从 SOAP 响应中提取结果
                // 查找 <MZ_Data_InsertResult> 标签
                var startTag = "<MZ_Data_InsertResult>";
                var endTag = "</MZ_Data_InsertResult>";

                int startIndex = soapResponse.IndexOf(startTag);
                if (startIndex >= 0)
                {
                    startIndex += startTag.Length;
                    int endIndex = soapResponse.IndexOf(endTag, startIndex);
                    if (endIndex >= 0)
                    {
                        return soapResponse.Substring(startIndex, endIndex - startIndex).Trim();
                    }
                }

                // 如果没找到标准标签,尝试查找其他可能的结果标签
                var resultTag = "<Result>";
                var resultEndTag = "</Result>";
                startIndex = soapResponse.IndexOf(resultTag);
                if (startIndex >= 0)
                {
                    startIndex += resultTag.Length;
                    int endIndex = soapResponse.IndexOf(resultEndTag, startIndex);
                    if (endIndex >= 0)
                    {
                        return soapResponse.Substring(startIndex, endIndex - startIndex).Trim();
                    }
                }

                // 默认返回0表示成功
                return "0";
            }
            catch
            {
                return "1";
            }
        }
    }
}