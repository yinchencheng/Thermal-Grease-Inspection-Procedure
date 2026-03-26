using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LjdSampleWrapper
{
    partial class LjdMeasureEx
    {
        /// <summary>结果输出记录</summary>
        internal LOutputDataLog OutputLog = null;
        /// <summary>判定记录</summary>
        internal LJudgeDataLog JudgeLog = null;
        /// <summary>记录判定值和输出值</summary>
        private void AppendDataLog()
        {
            if (OutputTargets != null && OutputTargets.Length > 0)
            {
                if (OutputLog == null || OutputLog.DataCount != OutputTargets.Length)
                {
                    OutputLog = new LOutputDataLog(OutputTargets);
                }
                OutputLog.TryAppend(ExecuteCount, OutputTargets);
            }
            else
            {
                OutputTargets = null;
            }
            if (Judgements != null && Judgements.Length > 0)
            {
                if (JudgeLog == null || JudgeLog.JudgeCount != Judgements.Length)
                {
                    JudgeLog = new LJudgeDataLog(Judgements);
                }
                JudgeLog.TryAppend(ExecuteCount, IsJudgeAllOK, Judgements);
            }
            else
            {
                JudgeLog = null;
            }
        }
        public bool TryGetJudgeLogDatas(int count, out string[] titles, out object[][] values)
        {
            values = null;
            titles = null;
            if (JudgeLog == null) { return false; }
            return JudgeLog.GetTitles(out titles) && JudgeLog.TryGetDatas(count, out values) && values[0] != null &&
                titles.Length == values[0].Length;
        }
        public bool TryGetJudgeLogData(int judgeIdx, int count, out double[] values)
        {
            values = null;
            if(JudgeLog == null || judgeIdx < 0 || Judgements == null || judgeIdx >= Judgements.Length) { return false; }
            if(JudgeLog.TryGetColDatas(count, judgeIdx * 2 + 2, out LjDevExt.LItemValue[] lvs))
            {
                values = new double[lvs.Length];
                for (int i = 0; i < values.Length; i++)
                {
                    values[i] = lvs[i].DValue;
                }
            }
            return values != null;
        }
        public bool TryGetOutputLogDatas(int count, out string[] titles, out object[][] values)
        {
            values = null;
            titles = null;
            if (OutputLog == null) { return false; }
            return OutputLog.GetTitles(out titles) && OutputLog.TryGetDatas(count, out values) && values[0] != null &&
                titles.Length == values[0].Length;
        }
    }
}
