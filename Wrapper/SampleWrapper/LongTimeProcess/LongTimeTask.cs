using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LjdSampleWrapper
{
    /// <summary>单步任务耗时任务</summary>
    internal struct LongTimeTask
    {
        /// <summary>任务标题</summary>
        public readonly string Title;
        /// <summary>任务描述</summary>
        public readonly string Description;
        /// <summary>任务图标</summary>
        public readonly string IconSVG;
        /// <summary>任务内容，返回值：当前任务结果、错误描述及错误详情</summary>
        public readonly Func<(bool,string,string)> Method;
        public bool IsEnable => !string.IsNullOrEmpty(Title) && Method != null;
        public LongTimeTask(string title,string description,string iconSvg,Func<(bool,string,string)> method)
        {
            Title = title;
            Description = description;
            Method = method;
            IconSVG = iconSvg;
        }
    }
    /// <summary>耗时的任务</summary>
    internal struct LongTimeProcess
    {
        /// <summary>任务标题</summary>
        public readonly string Title;
        /// <summary>任务描述</summary>
        public readonly string Description;
        /// <summary>结束文本、关闭窗口前显示</summary>
        public readonly string EndingText;
        /// <summary>单步任务、按顺序执行</summary>
        public readonly IEnumerable<LongTimeTask> Tasks;
        /// <summary>任务是否有效</summary>
        public bool IsEnable => !string.IsNullOrEmpty(Title) && Tasks.All(t => t.IsEnable);
        /// <summary>异步执行任务（使用进度提示窗口）</summary>
        public bool ExecuteAsync(System.Windows.Forms.IWin32Window owner = null,
            int interval = 50, bool autoClose = true,int iconSize = 30)
        {
            if (!this.IsEnable) { return false; }
            using(LongTimeProcessForm lpf = new LongTimeProcessForm(this,iconSize))
            {
                lpf.StepWaitTime = Math.Min(5000,Math.Max(10, interval));
                lpf.AutoClose = autoClose;
                return lpf.ShowDialog(owner) == System.Windows.Forms.DialogResult.OK;
            }
        }
        /// <summary>使用当前线程执行任务（不使用进度提示窗口）</summary>
        public bool ExecuteSync()
        {
            if(!IsEnable) { return false; }
            for(int i = 0; i < Tasks.Count();i++)
            {
                if(!Tasks.ElementAt(i).Method.Invoke().Item1)
                {
                    return false;
                }
            }
            return true;
        }
        public LongTimeProcess(string title,string description,string endingText, IEnumerable<LongTimeTask> tasks)
        {
            Title = title;
            Description = description;
            Tasks = tasks;
            EndingText = endingText;
        }
        public LongTimeProcess(string title, string description, string endingText, IEnumerable<LongTimeTask> task1,
            IEnumerable<LongTimeTask> task2)
        {
            Title = title;
            Description = description;
            List<LongTimeTask> tasks = new List<LongTimeTask>();
            if(task1 != null)
            {
                tasks.AddRange(task1);
            }
            if(task2 != null)
            {
                tasks.AddRange(task2);
            }
            Tasks = tasks;
            EndingText = endingText;
        }
    }
}
