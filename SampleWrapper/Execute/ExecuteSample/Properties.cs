using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LjDevExt;

namespace LjdSampleWrapper
{
    public enum LMeasureTypeEx
    {
        Invalid = 0,
        Normal = 1,
        Combine2D = 2,
        Combine3D = 3
    }
    partial class LjdMeasureEx
    {
        public LjdExecuteResult ReferenceResult { get; private set; } = null;
        /// <summary>上次执行的外部字符串</summary>
        public string ExternalString => ExecuteResult.ExternalString;
        /// <summary>最新的检测结果</summary>
        public LjdExecuteResult ExecuteResult
        {
            get
            {
                return IsEnable && resultBuffer.GetNewest(out LjdExecuteResult tmp) ? tmp: new LjdExecuteResult();
            }
        }
        /// <summary>执行次数</summary>
        public int ExecuteCount => IsEnable ? resultBuffer.Length : 0;
        /// <summary>上次执行的时间</summary>
        public DateTime ExecuteDateTime => ExecuteResult.ExecuteDateTime;
        /// <summary>上次执行耗时</summary>
        public TimeSpan ExecuteTimeCost => ExecuteResult.ExecuteTimeCost;
        /// <summary>综合判定OK/NG</summary>
        public bool IsJudgeAllOK => ExecuteResult.IsJudgeOK;
        /// <summary>当前检测设定是否有效</summary>

        public readonly bool IsEnable = false;
        /// <summary>保存输出值的CSV文件</summary>
        public string CsvFile { get; set; } = null;
        /// <summary>历史图像文件夹</summary>
        public string RawImageFolder { get; set; } = null;
        /// <summary>处理后图像文件夹</summary>
        public string FilteredImageFolder { get; set; } = null;

        /// <summary>测量设定的类型</summary>
        public LMeasureTypeEx MeasureType => IsEnable ? 
            (MeasureInstance.IsMultiCombineEnable ? LMeasureTypeEx.Combine3D : 
            MeasureInstance.IsCombinedEnable ? LMeasureTypeEx.Combine2D : LMeasureTypeEx.Normal) :
            LMeasureTypeEx.Invalid;

        /// <summary>合成设定使用的图像数量</summary>
        public int CombineImageCount => IsEnable ? Math.Max(1,MeasureInstance.CombineImageCount) : 0;
    }
}
