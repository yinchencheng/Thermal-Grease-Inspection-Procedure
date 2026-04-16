using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace 昆山曼赫电子科技
{
    public class MESUpdateSnRequest泽鸿
    {
        /// <summary>
        /// 工站号
        /// </summary>
        [JsonProperty("Station")]
        public string Station { get; set; }

        /// <summary>
        /// 机台号
        /// </summary>
        [JsonProperty("Testtime")]
        public string Testtime { get; set; }

        /// <summary>
        /// 产品条码
        /// </summary>
        [JsonProperty("Barcode")]
        public string Barcode { get; set; }

        /// <summary>
        /// 检测员工号
        /// </summary>
        [JsonProperty("States")]
        public string States { get; set; }
    }

    // 响应结果实体类
    public class MESUpdateSnResponse泽鸿
    {
        [JsonProperty("status")]
        public string Status { get; set; }
    }



    #region 内层datas数组 - 测试详情实体

    /// <summary>
    /// 顶层MES上传请求模型（完全匹配目标JSON结构）
    /// </summary>
    /// <summary>
    /// 对应JSON中datas/setting数组的单个字段项
    /// </summary>

    public class FieldItems
    {
        /// <summary>
        /// 字段名称（如testPressure、leakUpperLimit）
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 单位（如Pa、mA、mm）
        /// </summary>
        public string Unit { get; set; } = string.Empty;

        /// <summary>
        /// 字段值（兼容字符串/数字类型）
        /// </summary>
        public object Value { get; set; }
    }
    /// <summary>
    /// 顶层MES上传请求模型（完全匹配目标JSON结构）
    /// </summary>
    public class MesUploadRequest泽鸿
    {
        public string Station { get; set; } = string.Empty;
        public string Barcode { get; set; } = string.Empty;
        public string States { get; set; } = "OK";
        public string Testtime { get; set; } = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        /// <summary>
        /// 非limit类数据（测试结果、实测值等）
        /// </summary>
        //public List<FieldItems> Test_list { get; set; } = new List<FieldItems>();

        public List<string> Test_list { get; set; } = new List<string>();
        /// <summary>
        /// 客户端参数校验方法（解决编译错误的核心）
        /// </summary>
        /// <returns>(是否校验通过, 校验失败提示信息)</returns>
        public (bool isValid, string validateMsg) Validate()
        {
            // 1. 核心必填字段校验（根据MES接口文档调整必填项）
            if (string.IsNullOrWhiteSpace(Barcode))
                return (false, "条码（Barcode）不能为空！");

            if (string.IsNullOrWhiteSpace(Station))
                return (false, "机台编号（Station）不能为空！");

            // 2. result字段合法性校验（只能是PASS/FAIL）
            
            return (true, string.Empty);
        }
    }
    #endregion

}
