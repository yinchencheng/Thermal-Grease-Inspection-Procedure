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
using Keyence.LjDevCommon;
using Keyence.LjDevMeasure;
using System.Diagnostics;
using LjDevExt;

namespace LjdSampleWrapper.LMonitor
{
    public partial class ImageStripBar : UserControl
    {
        public ImageStripBar(Func<LjdExecuteResult[]> UpdateResultFunc)
        {
            //ParentMeasure = parentMeasure;
            UpdateFunc = UpdateResultFunc;
            InitializeComponent();
            CreateControl();
        }
        public int PageImageCount
        {
            get => paginationImages.PageSize;
            set => paginationImages.PageSize = value.Between(5, 100);
        }
        //private readonly LjdMeasureEx ParentMeasure = null;
        private readonly Func<LjdExecuteResult[]> UpdateFunc = null;
        private List<ExecuteResultSelect> fullSelects = new List<ExecuteResultSelect>();
        private List<ExecuteResultSelect> okSelects = new List<ExecuteResultSelect>();
        private List<ExecuteResultSelect> ngSelects = new List<ExecuteResultSelect>();
        private List<ExecuteResultSelect> TargetSelects =>
            seg_Judge.SelectIndex < 1 ? fullSelects : seg_Judge.SelectIndex < 2 ? okSelects : ngSelects;
        public LjdExecuteResult SelectedResult { get; private set; } = null;
        private int SelectedIndex => TargetSelects.FindIndex(t => t.ExecuteResult == SelectedResult);
        public event EventHandler SelectedChanged;
        public event EventHandler ItemDoubleClicked;
        public Func<bool> IsNewFileSelectAllowed = null;
        public bool Updating { get; private set; } = false;
        public bool ShowTimeText { get; set; } = true;
        public string ReloadTitle
        {
            get => btn_Reload.Text;
            set => btn_Reload.Text = value;
        }
        public void DisposeResults()
        {
            panelImages.Controls.Clear();
            for(int i = 0;i < fullSelects.Count;i++)
            {
                fullSelects[i].Dispose();
            }
            fullSelects.Clear();
            okSelects.Clear();
            ngSelects.Clear();
        }
        private void UpdateImageList()
        {
            if (Updating) { return; }
            Updating = true;
            DisposeResults();
            LjdExecuteResult[] results = UpdateFunc == null ? null : UpdateFunc();
            if (results == null || !results.Any())
            {
                Updating = false; return;
            }
            lbl_ImgIdx.Text = "更新中...";
            int ctlW = panelImages.Height - 40;
            int ctlH = panelImages.Height - 20;
            for (int i = 0; i < results.Length; i++)
            {
                ExecuteResultSelect TmpSelect = new ExecuteResultSelect(results[results.Length - i - 1],
                    new Size(ctlW, ctlH),Color.Transparent,this.ForeColor,false, ShowTimeText)
                { Margin = new Padding(2) };
                TmpSelect.Dock = DockStyle.Left;
                TmpSelect.SelectedChanged += TmpSelect_SelectedChanged;
                TmpSelect.ItemDoubleClicked += TmpSelect_ItemDoubleClicked;
                fullSelects.Add(TmpSelect);
            }
            okSelects = fullSelects.FindAll(t => t.IsJudgeOK);
            ngSelects = fullSelects.FindAll(t => !t.IsJudgeOK);
            Updating = false;
        }
        private void TmpSelect_ItemDoubleClicked(object sender, EventArgs e)
        {
            ItemDoubleClicked?.Invoke(this, null);
        }
        private void TmpSelect_SelectedChanged(object sender, EventArgs e)
        {
            if(sender != null && sender.GetType() == typeof(ExecuteResultSelect))
            {
                ExecuteResultSelect curSelect = (ExecuteResultSelect)sender;
                if(curSelect.Selected)
                {
                    SelectedResult = curSelect.ExecuteResult;
                    SelectResult(SelectedIndex);
                    SelectedChanged?.Invoke(this, null);
                }
            }
        }
        private void SelectResultPage(int pageIdx,int pageItemIdx = -1)
        {
            if(this.InvokeRequired)
            {
                this.Invoke(new Action<int,int>(SelectResultPage), new object[] { pageIdx , pageItemIdx });
                return;
            }
            Enabled = false;
            List<ExecuteResultSelect> resultSelects = TargetSelects;
            if(resultSelects.Count != paginationImages.Total)
            {
                paginationImages.Total = resultSelects.Count;
            }
            int pageSize = paginationImages.PageSize;
            int pageFileCount = pageIdx < 1 ? 0 : Math.Min(pageSize, resultSelects.Count - (pageIdx - 1) * pageSize);
            int startIdx = (pageIdx - 1) * pageSize;
            bool pageChanged = false;
            if(pageIdx > 0 && pageIdx <= paginationImages.PageTotal && pageIdx != paginationImages.Current)
            {
                paginationImages.Current = pageIdx;
                pageChanged = true;
            }
            pageChanged = pageChanged || pageFileCount != panelImages.Controls.Count;
            if (pageChanged)
            {
                panelImages.Controls.Clear();
            }
            bool isItemSelected = pageItemIdx > -1 && pageItemIdx < pageFileCount;
            int selectedIdx = isItemSelected ? startIdx + pageItemIdx : -1;
            for (int i = 0; i < pageFileCount; i++)
            {
                int tmpIdx = startIdx + pageFileCount - 1 - i;
                resultSelects[tmpIdx].Selected = tmpIdx == selectedIdx;
                if(pageChanged)
                {
                    resultSelects[tmpIdx].UpdateThumnailImage();
                    panelImages.Controls.Add(resultSelects[tmpIdx]);
                }
            }
            SelectedResult = isItemSelected ? resultSelects[startIdx + pageItemIdx].ExecuteResult : null;
            lbl_ImgIdx.Text = string.Format("{0:S}/{1:D}",
                isItemSelected ? (startIdx + pageItemIdx + 1).ToString():  "-", resultSelects.Count);
            Enabled = true;
        }
        private void paginationImages_ValueChanged(object sender, AntdUI.PagePageEventArgs e)
        {
            panelImages.Controls.Clear();
            SelectResultPage(paginationImages.Current);
        }
        private void btn_Reload_Click(object sender, EventArgs e)
        {
            UpdateImageList();
            SelectResultPage(1);
        }
        private void btn_RunNext_Click(object sender, EventArgs e)
        {
            SelectResult(SelectedIndex + 1);
        }
        private void SelectResult(int Idx)
        {
            if(Idx < 0 || Idx >= TargetSelects.Count) { return; }
            int pageSize = paginationImages.PageSize;
            int pageIdx = Idx / pageSize + 1;
            int pageItemIdx = Idx - (pageIdx - 1) * pageSize;
            SelectResultPage(pageIdx, pageItemIdx);
        }
        private void btn_RunLast_Click(object sender, EventArgs e)
        {
            SelectResult(SelectedIndex - 1);
        }
        private void seg_Judge_SelectIndexChanged(object sender, AntdUI.IntEventArgs e)
        {
            panelImages.Controls.Clear();
            SelectResultPage(1);
        }
    }
}
