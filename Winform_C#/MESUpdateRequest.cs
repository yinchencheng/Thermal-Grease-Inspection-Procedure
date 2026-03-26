using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace 昆山曼赫电子科技
{
    public class MESUpdateSnRequest
    {
        /// <summary>
        /// 工站号
        /// </summary>
        [JsonProperty("groupName")]
        public string GroupName { get; set; }

        /// <summary>
        /// 机台号
        /// </summary>
        [JsonProperty("machineNo")]
        public string MachineNo { get; set; }

        /// <summary>
        /// 检测结果
        /// </summary>
        [JsonProperty("result")]
        public string Result { get; set; }

        /// <summary>
        /// 产品条码
        /// </summary>
        [JsonProperty("sn")]
        public string Sn { get; set; }

        /// <summary>
        /// 检测员工号
        /// </summary>
        [JsonProperty("testUser")]
        public string TestUser { get; set; }

        /// <summary>
        /// 工单号
        /// </summary>
        [JsonProperty("woNo")]
        public string WoNo { get; set; }

        /// <summary>
        /// 客户端参数校验
        /// </summary>
        /// <returns>校验结果+错误信息</returns>
        public (bool IsValid, string ErrorMsg) Validate()
        {
            if (string.IsNullOrEmpty(MachineNo))
                return (false, "machineNo字段不能为空");
            if (string.IsNullOrEmpty(Sn))
                return (false, "sn字段不能为空");
            if (string.IsNullOrEmpty(GroupName))
                return (false, "groupName字段不能为空");
            if (Result != "PASS" && Result != "FAIL")
                return (false, "result字段仅允许传PASS或FAIL");
            return (true, "");
        }
    }

    // 响应结果实体类
    public class MESUpdateSnResponse
    {
        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("msg")]
        public string Msg { get; set; }

        [JsonProperty("data")]
        public object[] Data { get; set; }
    }

    public class MESCheckSnRouteRequest
    {
        /// <summary>
        /// 工站号
        /// </summary>
        [JsonProperty("groupName")]
        public string GroupName { get; set; }

        /// <summary>
        /// 机台号
        /// </summary>
        [JsonProperty("machineNo")]
        public string MachineNo { get; set; }

        /// <summary>
        /// 产品料号
        /// </summary>
        [JsonProperty("productNumber")]
        public string ProductNumber { get; set; }

        /// <summary>
        /// 产品条码
        /// </summary>
        [JsonProperty("sn")]
        public string Sn { get; set; }

        /// <summary>
        /// 工单号
        /// </summary>
        [JsonProperty("woNo")]
        public string WoNo { get; set; }

        /// <summary>
        /// 客户端参数校验
        /// </summary>
        public (bool IsValid, string ErrorMsg) Validate()
        {
            if (string.IsNullOrEmpty(MachineNo))
                return (false, "machineNo字段不能为空");
            if (string.IsNullOrEmpty(Sn))
                return (false, "sn字段不能为空");
            if (string.IsNullOrEmpty(GroupName))
                return (false, "groupName字段不能为空");
            if (string.IsNullOrEmpty(ProductNumber))
                return (false, "productNumber字段不能为空");
            if (string.IsNullOrEmpty(WoNo))
                return (false, "woNo字段不能为空");
            return (true, "");
        }
    }

    // 检查SN路由-响应数据子实体类
    public class CheckRouteData
    {
        [JsonProperty("productNumber")]
        public string ProductNumber { get; set; }

        [JsonProperty("woNo")]
        public string WoNo { get; set; }
    }

    // 检查SN路由-响应结果实体类
    public class MESCheckSnRouteResponse
    {
        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("msg")]
        public string Msg { get; set; }

        [JsonProperty("data")]
        public CheckRouteData Data { get; set; }
    }


    #region 内层datas数组 - 测试详情实体

    /// <summary>
    /// 顶层MES上传请求模型（完全匹配目标JSON结构）
    /// </summary>
    /// <summary>
    /// 对应JSON中datas/setting数组的单个字段项
    /// </summary>
    public class FieldItem
    {
        /// <summary>
        /// 字段名称（如testPressure、leakUpperLimit）
        /// </summary>
        public string FIELD_NAME { get; set; } = string.Empty;

        /// <summary>
        /// 单位（如Pa、mA、mm）
        /// </summary>
        public string UNIT { get; set; } = string.Empty;

        /// <summary>
        /// 字段值（兼容字符串/数字类型）
        /// </summary>
        public object FIELD_VALUE { get; set; }
    }

    /// <summary>
    /// 顶层MES上传请求模型（完全匹配目标JSON结构）
    /// </summary>
    public class MesUploadRequest
    {
        public string productNumber { get; set; } = string.Empty;
        public string machineNo { get; set; } = string.Empty;
        public string jigNo { get; set; } = string.Empty;
        public string sn { get; set; } = string.Empty;
        public string groupName { get; set; } = "0";
        public string result { get; set; } = "PASS";
        public string startTime { get; set; } = DateTime.Now.ToString("yyyyMMddHHmmss");
        public string endTime { get; set; } = DateTime.Now.ToString("yyyyMMddHHmmss");
        public string testUser { get; set; } = "0";

        /// <summary>
        /// 非limit类数据（测试结果、实测值等）
        /// </summary>
        public List<FieldItem> datas { get; set; } = new List<FieldItem>();

        /// <summary>
        /// limit/上下限类数据（阈值、配置值等）
        /// </summary>
        public List<FieldItem> setting { get; set; } = new List<FieldItem>();

        /// <summary>
        /// 客户端参数校验方法（解决编译错误的核心）
        /// </summary>
        /// <returns>(是否校验通过, 校验失败提示信息)</returns>
        public (bool isValid, string validateMsg) Validate()
        {
            // 1. 核心必填字段校验（根据MES接口文档调整必填项）
            if (string.IsNullOrWhiteSpace(sn))
                return (false, "条码（sn）不能为空！");

            if (string.IsNullOrWhiteSpace(machineNo))
                return (false, "机台编号（machineNo）不能为空！");

            if (string.IsNullOrWhiteSpace(groupName))
                return (false, "工站名称（groupName）不能为空！");

            // 2. result字段合法性校验（只能是PASS/FAIL）
            if (!string.IsNullOrEmpty(result) && !new[] { "PASS", "FAIL" }.Contains(result.ToUpper()))
                return (false, "操作结果（result）只能是PASS或FAIL！");

            // 3. 时间格式校验（必须是yyyyMMddHHmmss，14位数字）
            Regex timeRegex = new Regex(@"^\d{14}$");
            if (!string.IsNullOrEmpty(startTime) && !timeRegex.IsMatch(startTime))
                return (false, $"开始时间（startTime）格式错误，需为yyyyMMddHHmmss（如20240806081904），当前值：{startTime}");

            if (!string.IsNullOrEmpty(endTime) && !timeRegex.IsMatch(endTime))
                return (false, $"结束时间（endTime）格式错误，需为yyyyMMddHHmmss（如20240806081904），当前值：{endTime}");

            // 4. datas/setting列表非空校验（可选，根据MES接口要求调整）
            if (datas == null || datas.Count == 0)
                return (false, "测试数据（datas）不能为空！");

            if (setting == null || setting.Count == 0)
                return (false, "配置阈值（setting）不能为空！");

            // 5. FieldItem字段合法性校验（可选，校验FIELD_NAME非空）
            foreach (var item in datas)
            {
                if (string.IsNullOrWhiteSpace(item.FIELD_NAME))
                    return (false, "datas数组中存在FIELD_NAME为空的项！");
            }
            foreach (var item in setting)
            {
                if (string.IsNullOrWhiteSpace(item.FIELD_NAME))
                    return (false, "setting数组中存在FIELD_NAME为空的项！");
            }

            // 所有校验通过
            return (true, string.Empty);
        }
    }
    #endregion

    #region 外层机台数据上传请求实体（与API文档完全匹配）

    #endregion

    #region MES上传通用响应实体
    public class MesUploadResponse
    {
        [JsonProperty("status")]
        public string Status { get; set; } = string.Empty;

        [JsonProperty("msg")]
        public string Msg { get; set; } = string.Empty;

        [JsonProperty("data")]
        public object Data { get; set; } = new object();
    }
    #endregion


}
