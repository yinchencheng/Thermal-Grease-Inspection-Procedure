using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LjDevExt;
using System.Windows.Forms;
using Keyence.LjDevMeasure;

namespace LjdSampleWrapper
{
    internal class LoopDblBuffer : LLoopBuffer<double>
    {
        public LoopDblBuffer(int bufSize) : base(bufSize, 250) { }
    }
    internal class JudgeStatis
    {
        public readonly LResultJudge Judge;
        public int OKCount { get; private set; } = 0;
        public int NGCount { get; private set; } = 0;
        public int ErrCount { get; private set; } = 0;
        public int Count => OKCount + NGCount + ErrCount;
        public double Min { get; private set; } = double.MaxValue;
        public double Max { get; private set; } = double.MinValue;
        public double Ave { get; private set; } = double.NaN;

        private readonly LoopDblBuffer Values = new LoopDblBuffer(1024);
        public void AppendJudge()
        {
            if (Judge == null || Judge.Value == null || Judge.Judgement == LJudgementStatus.无) { return; }
            bool judged = ((int)Judge.Judgement) < ((int)LJudgementStatus.无法判定);
            double curValue = judged ? Judge.Value.DValue : double.NaN;
            bool isOK = Judge.IsJudgeOK;
            if (!curValue.IsEnable())
            {
                ErrCount = ErrCount + 1;
            }
            else
            {
                Min = Math.Min(curValue, Min);
                Max = Math.Max(curValue, Max);
                int fullCount = OKCount + NGCount;
                Ave = fullCount > 0 ? (Ave * fullCount + curValue) / (fullCount + 1) : curValue;
                Values.AppendValue(curValue);
                if (isOK) { OKCount = OKCount + 1; } else { NGCount = NGCount + 1; }
            }
        }
        public void Reset()
        {
            Values.Dispose();
            OKCount = 0;
            NGCount = 0;
            ErrCount = 0;
            Min = double.MaxValue;
            Max = double.MinValue;
            Ave = double.NaN;
        }
        public bool TryGetDatas(int dataCount,out double[] values)
        {
            return Values.TryGetValues(Values.NewestIndex, dataCount, out values);
        }
        public JudgeStatis(LResultJudge judge)
        {
            Judge = judge != null && judge.IsEnable ? judge : null;
        }
    }
    partial class LjdMeasureEx
    {

        /// <summary>是否通过TCP/IP输出详细判定结果</summary>
        public bool ExportJudgement { get; set; } = false;

        /// <summary> 判定统计 </summary>
        private List<JudgeStatis> _judgeStatistics = new List<JudgeStatis>();
        private void AppendJudge()
        {
            if(Judgements != null && Judgements.Any())
            {
                for(int i = 0;i < Judgements.Length;i++)
                {
                    if(Judgements[i] != null && Judgements[i].IsEnable)
                    {
                        int idx = _judgeStatistics.FindIndex(t => t.Judge == Judgements[i]);
                        if (idx < 0)
                        {
                            _judgeStatistics.Add(new JudgeStatis(Judgements[i]));
                            idx = _judgeStatistics.Count - 1;
                        }
                        if (idx > -1)
                        {
                            _judgeStatistics[idx].AppendJudge();
                        }
                    }
                }
            }
        }
        internal bool TryGetJudgeStatistics(LResultJudge judge,out JudgeStatis statics)
        {
            statics = null;
            if (judge == null) { return false; }
            int idx = _judgeStatistics.FindIndex(t => t.Judge == judge);
            statics = idx > -1 ? _judgeStatistics[idx] : null;
            return statics != null;
        }
        public void ResetJudgeStatistics(LResultJudge judge)
        {
            if(TryGetJudgeStatistics(judge,out JudgeStatis statics))
            {
                statics.Reset();
            }
        }
        /// <summary>OK/NG判定对象</summary>
        private LResultJudge[] Judgements = new LResultJudge[0];
        public bool GetJudgementIdx(string judgeCode,out int Idx)
        {
            Idx = -1;
            if(Judgements != null && !string.IsNullOrEmpty(judgeCode))
            {
                for(int i = 0;i < Judgements.Length;i++)
                {
                    if(Judgements[i].JudgeCode == judgeCode)
                    {
                        Idx = i;
                        break;
                    }
                }
            }
            return Idx > -1;
        }
        public bool TryGetJudgement(string judgeName, out LResultJudge target)
        {
            target = null;
            if (string.IsNullOrEmpty(judgeName) || Judgements == null) { return false; }
            target = Judgements.FirstOrDefault(t => t.ResultName == judgeName);
            return target != null;
        }
        public bool TryGetJudgement(int idx,out LResultJudge judge)
        {
            judge = idx > -1 && idx < Judgements.Length ? Judgements[idx] : null;
            return judge != null && judge.IsEnable;
        }
        public bool TryFoundJudgement(string judgeCode, out LResultJudge target)
        {
            target = null;
            if (string.IsNullOrEmpty(judgeCode) || Judgements == null) { return false; }
            target = Judgements.FirstOrDefault(t => t.JudgeCode == judgeCode);
            return target != null;
        }
        public bool TryGetJudgement(int toolIdx,string judgeName,out LResultJudge target)
        {
            target = null;
            if (string.IsNullOrEmpty(judgeName) || Judgements == null || toolIdx < 0) { return false; }
            target = Judgements.FirstOrDefault(t => t.ToolID == toolIdx && t.ResultName == judgeName);
            return target != null;
        }
        /// <summary>获取判定对象列表</summary>
        public bool TryGetJudgementItems(out LResultJudge[] judges)
        {
            judges = Judgements;
            return judges != null && judges.Length > 0;
        }
        public bool TryGetJudgements(out LResultJudge[] judgements)
        {
            judgements = Judgements;
            return judgements != null && judgements.Any();
        }
        public bool TryGetJudgementNames(out string[] judgeNames)
        {
            judgeNames = null;
            if (Judgements == null) { return false; }
            List<string> tmpNames = new List<string>();
            for (int i = 0; i < Judgements.Length; i++)
            {
                tmpNames.Add(Judgements[i].ResultName);
            }
            tmpNames.RemoveAll(t => string.IsNullOrEmpty(t));
            judgeNames = tmpNames.ToArray();
            return judgeNames.Any();
        }
        /// <summary>更新全部判定值</summary>
        private void UpdateJudgement(List<ILToolInfo> toolInfos)
        {
            if (Judgements != null)
            {
                for (int i = 0; i < Judgements.Length; i++)
                {
                    Judgements[i].UpdateJudgement(toolInfos);
                }
                AppendJudge();
            }
        }

        /// <summary>
        /// 编辑工具判定对象，并将相应内容保存到项目文件夹内（下次启动时将继续使用）
        /// </summary>
        /// <returns></returns>
        public bool SetJudgement()
        {
            if (MeasureInstance == null) { return false; }
            if (ReferenceResult.IsEnable)
            {
                using (JudgementForm JF = new JudgementForm())
                {
                    JF.TopMost = true;
                    JF.ProjectName = MeasureInstance.Name;
                    JF.Judgements = Judgements;
                    JF.SetToolInfo(ReferenceResult.Results);
                    if (JF.ShowDialog() == DialogResult.OK)
                    {
                        Judgements = JF.Judgements;
                        return SaveJudgement();
                    }
                }
            }
            return false;
        }
        public bool SetJudgement(List<LResultJudge> judges)
        {
            if(judges == null) { return false; }
            judges.RemoveAll(t => t == null || !t.IsEnable);
            Judgements = judges.ToArray();
            return SaveJudgement();
        }
        public bool SaveJudgement()
        {
            return JudgeLoadSave.SaveJudgements(Judgements, ProjectFolder);
        }
    }
}
