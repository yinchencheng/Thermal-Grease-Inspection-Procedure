using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LjDevExt;
using LjDevExt.TCP;
using LjDevExt.LScript;
using Keyence.LjDevCommon;
using Keyence.LjDevMeasure;
using System.IO;
using LjDevExt.DynamicUsage;
using System.Reflection;
using System.Windows.Forms;
using System.Threading;

namespace LjdSampleWrapper
{
    partial class LjdMeasureEx
    {

        /// <summary>
        /// 获取结果显示文本及判定显示文本
        /// </summary>
        /// <returns></returns>
        public bool GetDisplayText(out string[] resultTexts,out string[] judgeTexts)
        {
            resultTexts = new string[0];
            judgeTexts = new string[0];
            if (MeasureInstance == null || !MeasureInstance.IsEnable || !ExecuteResult.IsEnable) { return false; }
            resultTexts = MeasureInstance.GetDisplayText(ExecuteResult.Results);
            Judgements.GetJudgeDisplayString(out judgeTexts);
            return resultTexts.Any() || judgeTexts.Any();
        }
        /// <summary>
        /// 显示开源库许可证内容
        /// </summary>
        /// <returns></returns>
        public static void ShowOpenSourceLicense()
        {
            using(OpenSourceLicense osl = new OpenSourceLicense())
            {
                osl.TopMost = true;
                osl.ShowDialog();
            }
        }
    }
}
