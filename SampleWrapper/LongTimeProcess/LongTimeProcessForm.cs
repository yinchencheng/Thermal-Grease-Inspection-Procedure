using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using LjDevExt;
using LjDevExt.DynamicUsage;
using System.CodeDom.Compiler;
using System.Reflection;
using Keyence.LjDevCommon;
using Keyence.LjDevMeasure;
using Keyence.LjDev3dView;
using System.Windows.Forms.Integration;

namespace LjdSampleWrapper
{
    internal partial class LongTimeProcessForm : AntdUI.Window
    {
        private readonly LongTimeProcess Process;
        public bool AutoClose { get; set; } = true;
        public bool IsEndSuccess { get; set; } = false;
        public int StepWaitTime { get; set; } = 50;
        private int IconSize = 50;
        public LongTimeProcessForm(LongTimeProcess process, int iconSize = 50)
        {
            InitializeComponent();
            Process = process;
            _winTitle.Loading = false;
            this.Shown += Form_Shown;
            TopIcon = _iconInfo;
            IconSize = Math.Min(50, Math.Max(10, iconSize));
            InitControls();
        }
        private string Title
        {
            get => _lbl_Status.Text;
            set => _lbl_Status.Text = value;
        }
        private string Description
        {
            get => _lbl_ErrorDescription.Text;
            set => _lbl_ErrorDescription.Text = value;
        }
        private string ErrorDetail
        {
            get => _tbx_ErrorDetails.Text;
            set => _tbx_ErrorDetails.Text = value;
        }
        private enum IconType
        {
            Success,
            Info,
            Error
        }
        private Control TopIcon = null;
        private void SetIcon(IconType type)
        {
            _tableResults.Controls.Remove(TopIcon);
            if(type == IconType.Error)
            {
                TopIcon = new AntdUI.Icon.IconError();
            }
            else
            {
                if(type == IconType.Success)
                {
                    TopIcon = new AntdUI.Icon.IconComplete();
                }
                else
                {
                    TopIcon = new AntdUI.Icon.IconInfo(); 
                }
            }
            TopIcon.Dock = DockStyle.Fill;
            _tableResults.Controls.Add(TopIcon, 0, 0);
        }
        public void InitControls()
        {
            ErrorDetail = "";
            _ProcSteps.Items.Clear();
            IsEndSuccess = false;
            _ProcSteps.Current = 0;
            _ProcSteps.Status = AntdUI.TStepState.Wait;
            if (Process.IsEnable)
            {
                _btn_OK.Enabled = false;
                SetIcon(IconType.Info);
                Title = string.Format("等待执行 {0:S}", Process.Title);
                Description = string.IsNullOrEmpty(Process.Description) ? "" : Process.Description;
                for(int i = 0; i< Process.Tasks.Count() ;i++)
                {
                    LongTimeTask task = Process.Tasks.ElementAt(i);
                    AntdUI.StepsItem curStep = new AntdUI.StepsItem()
                    {
                        Title = string.Format("{0:D} {1:S}", i + 1, task.Title),
                        Description = string.IsNullOrEmpty(task.Description) ? task.Title : task.Description,
                        IconSvg = string.IsNullOrEmpty(task.IconSVG) ? "PlaySquareOutlined" : task.IconSVG,
                        IconSize = IconSize
                    };
                    _ProcSteps.Items.Add(curStep);
                }
                _ProcSteps.Items.Add(new AntdUI.StepsItem(){
                    Title = "完成",
                    IconSvg = "CheckSquareOutlined",
                    IconSize = IconSize
                });
            }
            else
            {
                _btn_OK.Enabled = true;
                SetIcon(IconType.Error);
                Title = "无效任务";
                Description = "无效任务,无法执行";
            }
        }
        private void Form_Shown(object sender, EventArgs e)
        {
            StartProcess();
        }
        private void StartProcess()
        {
            if (!Process.IsEnable) { return; }
            StepWaitTime = Math.Min(5000, Math.Max(10, StepWaitTime));
            Invoke(new Action(() =>
            {
                _btn_OK.Enabled = false;
                _winTitle.Loading = true;
                _winTitle.Text = string.Format("正在执行 {0:S}", Process.Title);
                _tbx_ErrorDetails.Text = "";
                _tbx_ErrorDetails.Visible = false;
            }));
            string error = "";
            string errorDetail = "";
            Task.Run(() =>
            {
                _ProcSteps.Current = 0;
                _ProcSteps.Status = AntdUI.TStepState.Process;
                System.Threading.Thread.Sleep(Math.Min(2000, StepWaitTime * 3));
                bool taskResult = true;
                for (int i = 0;i < Process.Tasks.Count();i++)
                {
                    _ProcSteps.Current = i;
                    LongTimeTask curTask = Process.Tasks.ElementAt(i);
                    try
                    {
                        Title = string.Format("正在执行 {0:S}", curTask.Title);
                        Description = "";
                        (bool,string,string) result = curTask.Method.Invoke();
                        if(!result.Item1)
                        {
                            error = result.Item2;
                            errorDetail = result.Item3;
                            taskResult = false;
                        }
                    }
                    catch(Exception ex)
                    {
                        error = ex.Message.ToString();
                        ErrorDetail = ex.ToString();
                        taskResult = false;
                    }
                    if(!taskResult)
                    {
                        Title = string.Format("{0:S} 执行失败", curTask.Title);
                        Description = Title;
                        _ProcSteps.Status = AntdUI.TStepState.Error;
                        break;
                    }
                    System.Threading.Thread.Sleep(StepWaitTime);
                }
                Invoke(new Action(() =>
                {
                    if (taskResult)
                    {
                        _ProcSteps.Current = _ProcSteps.Items.Count - 1;
                        SetIcon(IconType.Success);
                        Title = string.Format("{0:S} 已完成", Process.Title);
                        Description = "正常完成";
                        _ProcSteps.Status = AntdUI.TStepState.Finish;
                    }
                    else
                    {
                        SetIcon(IconType.Error);
                        if (!string.IsNullOrEmpty(error))
                        {
                            Description = error;
                        }
                        if(!string.IsNullOrEmpty(errorDetail))
                        {
                            _tbx_ErrorDetails.Visible = true;
                            _tbx_ErrorDetails.Text = errorDetail;
                        }
                    }
                    IsEndSuccess = taskResult;
                    _winTitle.Loading = false;
                    _btn_OK.Enabled = true;
                }));             
                if (IsEndSuccess && AutoClose)
                {
                    Invoke(new Action(() =>
                    {
                        _btn_OK_Click(this, null);
                    }));    
                }
            });
        }
        private void _btn_OK_Click(object sender, EventArgs e)
        {
            if(IsEndSuccess && !string.IsNullOrEmpty(Process.EndingText))
            {
                Title = Process.EndingText;
                Task.Run(() =>
                {
                    System.Threading.Thread.Sleep(Math.Max(1200, Math.Min(3000, StepWaitTime * 5)));
                    Invoke(new Action(() =>
                    {
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }));
                });
            }
            else
            {
                this.DialogResult = IsEndSuccess ? DialogResult.OK : DialogResult.Cancel;
                this.Close();
            }
        }
    }
}
