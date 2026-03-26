using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Keyence.LjDevCommon;
using Keyence.LjDevMeasure;
using LjDevExt;

namespace LjdSampleWrapper
{
    internal partial class SelectOutputDataForm : AntdUI.Window
    {
        public SelectOutputDataForm()
        {
            InitializeComponent();
            TreeView.SelectedObjectChanged += TreeView_SelectedObjectChanged;
            tableResultList.Controls.Add(TreeView, 0,1);
            tableJudgeContents.Controls.Remove(tableCodeEditor);
            tableJudgeContents.Controls.Add(Tbx_OutputDatas, 0,1);
        }
        public string ProjectName { get; set; }
        private void TreeView_SelectedObjectChanged(ObjectTreeView sender)
        {
            if(sender == null) { return; }
            (int,string) selectedItem = sender.SelectedItemCode;
            int toolIdx = selectedItem.Item1 > -1 && selectedItem.Item1 < ToolInfos.Count 
                ? ToolInfos[selectedItem.Item1].Id : -1;
            SelectedItem = (toolIdx, toolIdx > -1 ? LItemInfo.Create(selectedItem.Item2) : null);
            _btn_AddExport.Enabled = IsItemExportable;
        }
        private (int, LItemInfo) SelectedItem = (-1, null);
        private ObjectTreeView TreeView = new ObjectTreeView() { Dock = DockStyle.Fill };
        private List<ILToolInfo> ToolInfos = new List<ILToolInfo>();
        private TextBox Tbx_OutputDatas = new TextBox() { Dock = DockStyle.Fill, 
            ReadOnly = true, ScrollBars = ScrollBars.Vertical,Multiline = true };
        private bool IsItemExportable => GetSelectedItem(out LItemValue val) && IsExportableType(val.Type);
        private static bool IsExportableType(LValueDataType Type)
        {
            return Type != LValueDataType.None &&
                Type != LValueDataType.SpecialObj;
        }
        public bool GetSelectedItem(out LItemValue value)
        {
            value = null;
            int idx = SelectedItem.Item1 > -1 ? ToolInfos.FindIndex(t => t != null && t.Id == SelectedItem.Item1) : -1;
            return idx > -1 ? ToolInfos[idx].GetLItemValue(SelectedItem.Item2, out value) : false;
        }
        public void SetToolInfo(IList<ILToolInfo> toolInfos)
        {
            ToolInfos.Clear();
            ToolInfos.AddRange(toolInfos);
            TreeView.SetToolInfo(ToolInfos);
            UpdateValueAll();
            SetOutputTags(-1);
        }
        public LOutputTarget[] OutputTargets
        {
            get
            {
                List<LOutputTarget> targets = new List<LOutputTarget>();
                foreach((LOutputTarget, AntdUI.Tag) target in Targets)
                {
                    targets.Add(target.Item1);
                }
                return targets.ToArray();
            }
            set
            {
                Targets.Clear();
                _flowTargets.Controls.Clear();
                if(value != null && value.Any())
                {
                    AddOutputTarget(value);
                }
            }
        }
        private List<(LOutputTarget, AntdUI.Tag)> Targets = new List<(LOutputTarget, AntdUI.Tag)>();
        private void _btn_AddJudge_Click(object sender, EventArgs e)
        {
            if(GetSelectedItem(out LItemValue value) && IsExportableType(value.Type))
            {
                LOutputTarget target = new LOutputTarget(SelectedItem.Item1,
                   SelectedItem.Item2);
                target.UpdateData(ToolInfos);
                if (CurrentModeIdx == 0)
                {
                    AddOutputTarget(new LOutputTarget[] { target });
                }
                else
                {
                    tbx_Codes.AppendText(string.Format("\r\n{0:S}", target.ResultItemCode));
                }
            }
        }
        private void AddOutputTarget(LOutputTarget[] targets)
        {
            if(targets == null || !targets.Any()) { return; }
            int appendCount = 0;
            foreach(LOutputTarget target in targets)
            {
                if (target.IsEnable)
                {
                    AntdUI.Tag tag = new AntdUI.Tag()
                    {
                        Width = 120,
                        Height = 35,
                        AutoSize = true,
                        Text = target.ResultItemCode,
                        CloseIcon = true
                    };
                    tag.CloseChanged += Tag_CloseChanged;
                    tag.MouseClick += Tag_MouseClick;
                    UpdateValue(target, tag);
                    Targets.Add((target, tag));
                    appendCount++;
                }
            }
            if(appendCount < 1) { return; }
            pageItems.Total = Targets.Count;
            int targetPageIdx = pageItems.PageTotal;
            if (appendCount == 1)
            {
                SelectTag(Targets.Last().Item2);
            }
            else
            {
                SelectTag(Targets[0].Item2);
                targetPageIdx = 1;
            }
            if(targetPageIdx != pageItems.Current)
            {
                pageItems.Current = targetPageIdx;
            }
            else
            {
                SetOutputTags(targetPageIdx);
            }
        }
        private void SetOutputTags(int pageIdx)
        {
            pageIdx = pageIdx < 1 || pageIdx > pageItems.PageTotal ? pageItems.Current : pageIdx;
            _flowTargets.Controls.Clear();
            int pageSize = pageItems.PageSize;
            pageIdx = Math.Max(1, Math.Min(pageItems.PageTotal, pageIdx));
            int startIdx = (pageIdx - 1) * pageSize;
            int tagCount = Math.Min(pageSize,Targets.Count - startIdx);
            string[] valueStrs = new string[tagCount];
            for(int i = 0;i < tagCount;i++)
            {
                _flowTargets.Controls.Add(Targets[i].Item2);
                _flowTargets.SetFlowBreak(Targets[i].Item2, true);
                valueStrs[i] = Targets[i].Item1 != null && Targets[i].Item1.Value != null ?
                    Targets[i].Item1.Value.ToString() : "";
            }
            Tbx_OutputDatas.Text = tagCount > 0 ? string.Join(",", valueStrs) : "";
        }
        private void Tag_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && sender != null && sender.GetType() == typeof(AntdUI.Tag))
            {
                SelectTag((AntdUI.Tag)sender);
            }
        }
        private bool Tag_CloseChanged(object sender, EventArgs e)
        {
            SelectTag(null);
            if (sender != null && sender.GetType() == typeof(AntdUI.Tag))
            {
                AntdUI.Tag tag = (AntdUI.Tag)sender;
                int idx = Targets.FindIndex(t => t.Item2 == tag);
                if(idx > -1) { Targets.RemoveAt(idx); }
                _flowTargets.Controls.Remove(tag);
                SetOutputTags(-1);
                return true;
            }
            return false;
        }
        private void UpdateValueAll()
        {
            for (int i = 0; i < Targets.Count; i++)
            {
                UpdateValue(Targets[i].Item1, Targets[i].Item2);
            }
        }
        private void UpdateValue(LOutputTarget target,AntdUI.Tag tag)
        {
            if(target.IsEnable && tag != null)
            {
                target.UpdateData(ToolInfos);
                tag.Text = string.Format("{0:S} : {1:S}", target.Title,
                    target.Value == null ? "" : target.Value.ToString());
                tag.Type = target.ToolError == LErrorCode.Success ? AntdUI.TTypeMini.Success : AntdUI.TTypeMini.Error;
            }
        }
        private void SelectTag(AntdUI.Tag tag)
        {
            for(int i = 0;i < Targets.Count;i++)
            {
                bool isSelected = Targets[i].Item2 == tag;
                Targets[i].Item2.Type = isSelected ? AntdUI.TTypeMini.Info :
                    Targets[i].Item1.ToolError == LErrorCode.Success ? AntdUI.TTypeMini.Success : AntdUI.TTypeMini.Error;
            }
        }
        private void _flowJudges_MouseClick(object sender, MouseEventArgs e)
        {
            SelectTag(null);
        }
        private void btn_OK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
        private void Form_Shown(object sender, EventArgs e)
        {
            formHeader.Text = !string.IsNullOrEmpty(ProjectName) ? 
                string.Format("{0:S} {1:S}", ProjectName, formHeader.Text) : formHeader.Text;
        }

        private int CurrentModeIdx = 0;
        private void viewMode_SelectIndexChanged(object sender, AntdUI.IntEventArgs e)
        {
            if(viewMode.SelectIndex == 1)
            {
                if(!tableJudgeDetail.Controls.Contains(tableCodeEditor))
                {
                    tableJudgeDetail.Controls.Remove(tableJudgeContents);
                    tableJudgeDetail.Controls.Add(tableCodeEditor,0,1);
                }
                if(CurrentModeIdx == 0)
                {
                    tbx_Codes.Text = ToItemCode(out string[] codes) ? string.Join("\r\n", codes) : "";
                    CurrentModeIdx = 1;
                    btn_OK.Enabled = false;
                }
                return;
            }
            if(viewMode.SelectIndex == 0)
            {
                if(CurrentModeIdx == 1)
                {
                    if (!ToOutputItem(tbx_Codes.Lines, out bool[] status, out LOutputTarget[] targets))
                    {
                        viewMode.SelectIndex = 1;
                        return;
                    }
                    if (!tableJudgeDetail.Controls.Contains(tableJudgeContents))
                    {
                        tableJudgeDetail.Controls.Remove(tableCodeEditor);
                        tableJudgeDetail.Controls.Add(tableJudgeContents,0,1);
                    }
                    CurrentModeIdx = 0;
                    OutputTargets = targets;
                    SelectTag(null);
                    btn_OK.Enabled = true;
                }
            }
        }
        private bool ToItemCode(out string[] code)
        {
            List<string> codes = new List<string>();
            foreach((LOutputTarget, AntdUI.Tag) target in Targets)
            {
                codes.Add(target.Item1.ToString());
            }
            code = codes.ToArray();
            return true;
        }
        private bool ToOutputItem(string[] codes,out bool[] status,out LOutputTarget[] targets)
        {
            status = null;
            targets = null;
            if (codes == null) { return false; }
            status = new bool[codes.Length];
            List<LOutputTarget> tList = new List<LOutputTarget>();
            for(int i = 0;i < codes.Length;i++)
            {
                if(string.IsNullOrEmpty(codes[i]))
                {
                    status[i] = true;
                }
                else
                {
                    status[i] = LOutputTarget.TryParse(codes[i], out LOutputTarget curT);
                    if (status[i])
                    {
                        tList.Add(curT);
                    }
                }
            }
            targets = tList.ToArray();
            return status.Length == 0 || status.All(t => t);
        }

        private void pageItems_ValueChanged(object sender, AntdUI.PagePageEventArgs e)
        {
            SetOutputTags(pageItems.Current);
        }
    }
}
