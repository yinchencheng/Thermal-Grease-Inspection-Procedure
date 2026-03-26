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
    internal partial class JudgementForm : AntdUI.Window
    {
        public JudgementForm()
        {
            InitializeComponent();
            TreeView.SelectedObjectChanged += TreeView_SelectedObjectChanged;
            tableResultList.Controls.Add(TreeView, 0,1);
            tableJudgeContents.Controls.Remove(tableCodeEditor);
            tableJudgeContents.Controls.Add(JudgeEdit,0,1);
            JudgeEdit.ValueChanged += JudgeEdit_ValueChanged;
        }
        public string ProjectName { get; set; }
        private void JudgeEdit_ValueChanged(object s, PropertyValueChangedEventArgs e)
        {
            if(s == JudgeEdit)
            {
                int idx = Judges.FindIndex(t => t.Item1 == JudgeEdit.Judgement);
                if(idx > -1)
                {
                    Judges[idx].Item2.Text = Judges[idx].Item1.ResultName;
                    Judges[idx].Item2.Type = Judges[idx].Item1.Judgement == LJudgementStatus.OK ? AntdUI.TTypeMini.Info : AntdUI.TTypeMini.Error;
                    UpdateJudge(Judges[idx].Item1, Judges[idx].Item2);
                }
            }
        }
        private void TreeView_SelectedObjectChanged(ObjectTreeView sender)
        {
            if(sender == null) { return; }
            (int,string) selectedItem = sender.SelectedItemCode;
            int toolIdx = selectedItem.Item1 > -1 && selectedItem.Item1 < ToolInfos.Count 
                ? ToolInfos[selectedItem.Item1].Id : -1;
            SelectedItem = (toolIdx, toolIdx > -1 ? LItemInfo.Create(selectedItem.Item2) : null);
            _btn_AddJudge.Enabled = IsItemJudgeable;
        }
        private (int, LItemInfo) SelectedItem = (-1, null);
        private ObjectTreeView TreeView = new ObjectTreeView() { Dock = DockStyle.Fill };
        private List<ILToolInfo> ToolInfos = new List<ILToolInfo>();
        private JudgeDetail JudgeEdit = new JudgeDetail() { Dock = DockStyle.Fill };
        private bool IsItemJudgeable => GetSelectedItem(out LItemValue val) && IsJudgeableType(val.Type);
        private static bool IsJudgeableType(LValueDataType Type)
        {
            return Type == LValueDataType.Bool ||
            Type == LValueDataType.Double ||
            Type == LValueDataType.Integer;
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
            UpdateJudgeAll();
            SelectTag(Judges.Any() ? Judges[0].Item2 : null);
        }
        public LResultJudge[] Judgements
        {
            get
            {
                List<LResultJudge> judges = new List<LResultJudge>();
                foreach((LResultJudge,AntdUI.Tag) judge in Judges)
                {
                    judges.Add(judge.Item1);
                }
                return judges.ToArray();
            }
            set
            {
                Judges.Clear();
                _flowJudges.Controls.Clear();
                if(value != null && value.Any())
                {
                    AddJudgement(value);
                }
            }
        }
        private List<(LResultJudge, AntdUI.Tag)> Judges = new List<(LResultJudge, AntdUI.Tag)>();
        private void _btn_AddJudge_Click(object sender, EventArgs e)
        {
            if(GetSelectedItem(out LItemValue value) && IsJudgeableType(value.Type))
            {
                LResultJudge judge = new LResultJudge(SelectedItem.Item1,
                   SelectedItem.Item2, -5, 5, "NewJudge");
                judge.ResultName = judge.ResultItemCode;
                judge.UpdateJudgement(ToolInfos);
                if (CurrentModeIdx == 0)
                {
                    AddJudgement(new LResultJudge[] { judge });
                }
                else
                {
                    tbx_Codes.AppendText(string.Format("\r\n{0:S}", judge.JudgeCode));
                }
            }
        }
        private void AddJudgement(LResultJudge[] judges)
        {
            if(judges == null || !judges.Any()) { return; }
            int appendCount = 0;
            foreach(LResultJudge judge in judges)
            {
                if (judge.IsEnable)
                {
                    AntdUI.Tag tag = new AntdUI.Tag()
                    {
                        Width = 120,
                        Height = 35,
                        AutoSize = true,
                        Text = judge.ResultName,
                        CloseIcon = true
                    };
                    tag.CloseChanged += Tag_CloseChanged;
                    tag.MouseClick += Tag_MouseClick;
                    UpdateJudge(judge, tag);
                    Judges.Add((judge, tag));
                    appendCount++;
                }
            }
            if(appendCount < 1) { return; }
            pageJudges.Total = Judges.Count;
            int targetPageIdx = pageJudges.PageTotal;
            if (appendCount == 1)
            {
                SelectTag(Judges.Last().Item2);
            }
            else
            {
                SelectTag(Judges[0].Item2);
                targetPageIdx = 1;
            }
            if(targetPageIdx != pageJudges.Current)
            {
                pageJudges.Current = targetPageIdx;
            }
            else
            {
                SetJudgementTags(targetPageIdx);
            }
        }
        private void SetJudgementTags(int pageIdx)
        {
            pageIdx = pageIdx < 1 || pageIdx > pageJudges.PageTotal ? pageJudges.Current : pageIdx;
            _flowJudges.Controls.Clear();
            int pageSize = pageJudges.PageSize;
            pageIdx = Math.Max(1, Math.Min(pageJudges.PageTotal, pageIdx));
            int startIdx = (pageIdx - 1) * pageSize;
            int tagCount = Math.Min(pageSize,Judges.Count - startIdx); 
            for(int i = 0;i < tagCount;i++)
            {
                _flowJudges.Controls.Add(Judges[i + startIdx].Item2);
                _flowJudges.SetFlowBreak(Judges[i + startIdx].Item2, true);
            }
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
                int idx = Judges.FindIndex(t => t.Item2 == tag);
                if(idx > -1) { Judges.RemoveAt(idx); }
                _flowJudges.Controls.Remove(tag);
                SetJudgementTags(-1);
                return true;
            }
            return false;
        }
        private void UpdateJudgeAll()
        {
            for (int i = 0; i < Judges.Count; i++)
            {
                UpdateJudge(Judges[i].Item1, Judges[i].Item2);
            }
        }
        private void UpdateJudge(LResultJudge judge,AntdUI.Tag tag)
        {
            if(judge.IsEnable && tag != null)
            {
                judge.UpdateJudgement(ToolInfos);
                tag.Text = string.Format("{0:S} : {1:S} {2:S}", judge.ResultName, 
                    judge.Value == null ? "" : judge.Value.ToString(),
                    judge.Judgement.ToString());
                tag.Type = judge.Judgement == LJudgementStatus.OK ? AntdUI.TTypeMini.Success : AntdUI.TTypeMini.Error;
            }
        }
        private void SelectTag(AntdUI.Tag tag)
        {
            for(int i = 0;i < Judges.Count;i++)
            {
                bool isSelected = Judges[i].Item2 == tag;
                Judges[i].Item2.Type = isSelected ? AntdUI.TTypeMini.Info : 
                    Judges[i].Item1.Judgement == LJudgementStatus.OK ? AntdUI.TTypeMini.Success : AntdUI.TTypeMini.Error;
                if(isSelected)
                {
                    JudgeEdit.SetJudgement(Judges[i].Item1, true);
                }
            }
            if(tag == null)
            {
                JudgeEdit.SetJudgement(null, false);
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
        private void JudgementForm_Shown(object sender, EventArgs e)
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
                    tbx_Codes.Text = ToJudgeCode(out string[] codes) ? string.Join("\r\n", codes) : "";
                    CurrentModeIdx = 1;
                    btn_OK.Enabled = false;
                }
                return;
            }
            if(viewMode.SelectIndex == 0)
            {
                if(CurrentModeIdx == 1)
                {
                    if (!ToJudgeItem(tbx_Codes.Lines, out bool[] status, out LResultJudge[] judges))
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
                    Judgements = judges;
                    SelectTag(null);
                    btn_OK.Enabled = true;
                }
            }
        }
        private bool ToJudgeCode(out string[] code)
        {
            List<string> codes = new List<string>();
            foreach((LResultJudge, AntdUI.Tag) judge in Judges)
            {
                codes.Add(judge.Item1.JudgeCode);
            }
            code = codes.ToArray();
            return true;
        }
        private bool ToJudgeItem(string[] codes,out bool[] status,out LResultJudge[] judges)
        {
            status = null;
            judges = null;
            if (codes == null) { return false; }
            status = new bool[codes.Length];
            List<LResultJudge> jList = new List<LResultJudge>();
            for(int i = 0;i < codes.Length;i++)
            {
                if(string.IsNullOrEmpty(codes[i]))
                {
                    status[i] = true;
                }
                else
                {
                    status[i] = LResultJudge.TryParse(codes[i], out LResultJudge curJ);
                    if (status[i])
                    {
                        jList.Add(curJ);
                    }
                }
            }
            judges = jList.ToArray();
            return status.Length == 0 || status.All(t => t);
        }
        private void pageJudges_ValueChanged(object sender, AntdUI.PagePageEventArgs e)
        {
            SetJudgementTags(pageJudges.Current);
        }
    }
}
