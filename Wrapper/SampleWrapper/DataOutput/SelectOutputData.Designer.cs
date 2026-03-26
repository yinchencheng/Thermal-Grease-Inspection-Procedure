
namespace LjdSampleWrapper
{
    partial class SelectOutputDataForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            AntdUI.SegmentedItem segmentedItem1 = new AntdUI.SegmentedItem();
            AntdUI.SegmentedItem segmentedItem2 = new AntdUI.SegmentedItem();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SelectOutputDataForm));
            this.formHeader = new AntdUI.WindowBar();
            this.mainTable = new System.Windows.Forms.TableLayoutPanel();
            this.flowDownBtns = new System.Windows.Forms.FlowLayoutPanel();
            this.btn_Cancel = new AntdUI.Button();
            this.btn_OK = new AntdUI.Button();
            this.mainSpliter = new System.Windows.Forms.SplitContainer();
            this.tableResultList = new System.Windows.Forms.TableLayoutPanel();
            this._flowProjectMethods = new System.Windows.Forms.FlowLayoutPanel();
            this._btn_AddExport = new AntdUI.Button();
            this.tableJudgeDetail = new System.Windows.Forms.TableLayoutPanel();
            this.tableJudgeContents = new System.Windows.Forms.TableLayoutPanel();
            this.panelDetailList = new System.Windows.Forms.Panel();
            this._flowTargets = new System.Windows.Forms.FlowLayoutPanel();
            this.pageItems = new AntdUI.Pagination();
            this.title_ExportDatas = new AntdUI.Divider();
            this.tableCodeEditor = new System.Windows.Forms.TableLayoutPanel();
            this.tbx_Codes = new System.Windows.Forms.RichTextBox();
            this._flowTopPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.viewMode = new AntdUI.Segmented();
            this.mainTable.SuspendLayout();
            this.flowDownBtns.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.mainSpliter)).BeginInit();
            this.mainSpliter.Panel1.SuspendLayout();
            this.mainSpliter.Panel2.SuspendLayout();
            this.mainSpliter.SuspendLayout();
            this.tableResultList.SuspendLayout();
            this._flowProjectMethods.SuspendLayout();
            this.tableJudgeDetail.SuspendLayout();
            this.tableJudgeContents.SuspendLayout();
            this.panelDetailList.SuspendLayout();
            this.tableCodeEditor.SuspendLayout();
            this._flowTopPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // formHeader
            // 
            this.formHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.formHeader.Location = new System.Drawing.Point(0, 0);
            this.formHeader.MaximizeBox = false;
            this.formHeader.MinimizeBox = false;
            this.formHeader.Name = "formHeader";
            this.formHeader.ShowIcon = false;
            this.formHeader.Size = new System.Drawing.Size(1280, 29);
            this.formHeader.TabIndex = 0;
            this.formHeader.Text = "  结果输出设定";
            // 
            // mainTable
            // 
            this.mainTable.ColumnCount = 1;
            this.mainTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainTable.Controls.Add(this.flowDownBtns, 0, 1);
            this.mainTable.Controls.Add(this.mainSpliter, 0, 0);
            this.mainTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainTable.Location = new System.Drawing.Point(0, 29);
            this.mainTable.Name = "mainTable";
            this.mainTable.RowCount = 2;
            this.mainTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.mainTable.Size = new System.Drawing.Size(1280, 691);
            this.mainTable.TabIndex = 1;
            // 
            // flowDownBtns
            // 
            this.flowDownBtns.Controls.Add(this.btn_Cancel);
            this.flowDownBtns.Controls.Add(this.btn_OK);
            this.flowDownBtns.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowDownBtns.Location = new System.Drawing.Point(3, 634);
            this.flowDownBtns.Name = "flowDownBtns";
            this.flowDownBtns.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.flowDownBtns.Size = new System.Drawing.Size(1274, 54);
            this.flowDownBtns.TabIndex = 2;
            // 
            // btn_Cancel
            // 
            this.btn_Cancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.btn_Cancel.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_Cancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(16)))), ((int)(((byte)(16)))));
            this.btn_Cancel.IconRatio = 1F;
            this.btn_Cancel.IconSvg = "RollbackOutlined";
            this.btn_Cancel.Location = new System.Drawing.Point(1145, 3);
            this.btn_Cancel.Name = "btn_Cancel";
            this.btn_Cancel.Size = new System.Drawing.Size(126, 47);
            this.btn_Cancel.TabIndex = 3;
            this.btn_Cancel.Text = "取消";
            this.btn_Cancel.Type = AntdUI.TTypeMini.Warn;
            this.btn_Cancel.Click += new System.EventHandler(this.btn_Cancel_Click);
            // 
            // btn_OK
            // 
            this.btn_OK.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_OK.IconRatio = 1F;
            this.btn_OK.IconSvg = "CheckSquareOutlined";
            this.btn_OK.Location = new System.Drawing.Point(1013, 3);
            this.btn_OK.Name = "btn_OK";
            this.btn_OK.Size = new System.Drawing.Size(126, 47);
            this.btn_OK.TabIndex = 2;
            this.btn_OK.Text = "确定";
            this.btn_OK.Type = AntdUI.TTypeMini.Primary;
            this.btn_OK.Click += new System.EventHandler(this.btn_OK_Click);
            // 
            // mainSpliter
            // 
            this.mainSpliter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainSpliter.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.mainSpliter.Location = new System.Drawing.Point(3, 3);
            this.mainSpliter.Name = "mainSpliter";
            // 
            // mainSpliter.Panel1
            // 
            this.mainSpliter.Panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.mainSpliter.Panel1.Controls.Add(this.tableResultList);
            // 
            // mainSpliter.Panel2
            // 
            this.mainSpliter.Panel2.BackColor = System.Drawing.Color.White;
            this.mainSpliter.Panel2.Controls.Add(this.tableJudgeDetail);
            this.mainSpliter.Size = new System.Drawing.Size(1274, 625);
            this.mainSpliter.SplitterDistance = 559;
            this.mainSpliter.TabIndex = 0;
            // 
            // tableResultList
            // 
            this.tableResultList.ColumnCount = 1;
            this.tableResultList.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableResultList.Controls.Add(this._flowProjectMethods, 0, 0);
            this.tableResultList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableResultList.Location = new System.Drawing.Point(0, 0);
            this.tableResultList.Name = "tableResultList";
            this.tableResultList.RowCount = 2;
            this.tableResultList.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableResultList.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableResultList.Size = new System.Drawing.Size(559, 625);
            this.tableResultList.TabIndex = 0;
            // 
            // _flowProjectMethods
            // 
            this._flowProjectMethods.BackColor = System.Drawing.Color.White;
            this._flowProjectMethods.Controls.Add(this._btn_AddExport);
            this._flowProjectMethods.Dock = System.Windows.Forms.DockStyle.Fill;
            this._flowProjectMethods.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this._flowProjectMethods.Location = new System.Drawing.Point(0, 0);
            this._flowProjectMethods.Margin = new System.Windows.Forms.Padding(0);
            this._flowProjectMethods.Name = "_flowProjectMethods";
            this._flowProjectMethods.Size = new System.Drawing.Size(559, 50);
            this._flowProjectMethods.TabIndex = 2;
            // 
            // _btn_AddExport
            // 
            this._btn_AddExport.Enabled = false;
            this._btn_AddExport.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this._btn_AddExport.IconRatio = 1F;
            this._btn_AddExport.IconSvg = "AppstoreAddOutlined";
            this._btn_AddExport.Location = new System.Drawing.Point(430, 3);
            this._btn_AddExport.Name = "_btn_AddExport";
            this._btn_AddExport.Size = new System.Drawing.Size(126, 47);
            this._btn_AddExport.TabIndex = 1;
            this._btn_AddExport.Text = "添加到输出";
            this._btn_AddExport.Type = AntdUI.TTypeMini.Primary;
            this._btn_AddExport.Click += new System.EventHandler(this._btn_AddJudge_Click);
            // 
            // tableJudgeDetail
            // 
            this.tableJudgeDetail.ColumnCount = 1;
            this.tableJudgeDetail.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableJudgeDetail.Controls.Add(this.tableJudgeContents, 0, 1);
            this.tableJudgeDetail.Controls.Add(this._flowTopPanel, 0, 0);
            this.tableJudgeDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableJudgeDetail.Location = new System.Drawing.Point(0, 0);
            this.tableJudgeDetail.Name = "tableJudgeDetail";
            this.tableJudgeDetail.RowCount = 2;
            this.tableJudgeDetail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tableJudgeDetail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableJudgeDetail.Size = new System.Drawing.Size(711, 625);
            this.tableJudgeDetail.TabIndex = 0;
            // 
            // tableJudgeContents
            // 
            this.tableJudgeContents.ColumnCount = 1;
            this.tableJudgeContents.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableJudgeContents.Controls.Add(this.panelDetailList, 0, 0);
            this.tableJudgeContents.Controls.Add(this.tableCodeEditor, 0, 1);
            this.tableJudgeContents.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableJudgeContents.Location = new System.Drawing.Point(3, 63);
            this.tableJudgeContents.Name = "tableJudgeContents";
            this.tableJudgeContents.RowCount = 2;
            this.tableJudgeContents.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableJudgeContents.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tableJudgeContents.Size = new System.Drawing.Size(705, 559);
            this.tableJudgeContents.TabIndex = 0;
            // 
            // panelDetailList
            // 
            this.panelDetailList.Controls.Add(this._flowTargets);
            this.panelDetailList.Controls.Add(this.pageItems);
            this.panelDetailList.Controls.Add(this.title_ExportDatas);
            this.panelDetailList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDetailList.Location = new System.Drawing.Point(3, 3);
            this.panelDetailList.Name = "panelDetailList";
            this.panelDetailList.Size = new System.Drawing.Size(699, 393);
            this.panelDetailList.TabIndex = 1;
            // 
            // _flowTargets
            // 
            this._flowTargets.AutoScroll = true;
            this._flowTargets.Dock = System.Windows.Forms.DockStyle.Fill;
            this._flowTargets.Location = new System.Drawing.Point(0, 38);
            this._flowTargets.Name = "_flowTargets";
            this._flowTargets.Size = new System.Drawing.Size(699, 325);
            this._flowTargets.TabIndex = 5;
            // 
            // pageItems
            // 
            this.pageItems.BadgeAlign = AntdUI.TAlignFrom.TL;
            this.pageItems.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pageItems.Location = new System.Drawing.Point(0, 363);
            this.pageItems.Name = "pageItems";
            this.pageItems.PageSizeOptions = new int[0];
            this.pageItems.Size = new System.Drawing.Size(699, 30);
            this.pageItems.TabIndex = 5;
            this.pageItems.ValueChanged += new AntdUI.PageValueEventHandler(this.pageItems_ValueChanged);
            // 
            // title_ExportDatas
            // 
            this.title_ExportDatas.Dock = System.Windows.Forms.DockStyle.Top;
            this.title_ExportDatas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(160)))));
            this.title_ExportDatas.Location = new System.Drawing.Point(0, 0);
            this.title_ExportDatas.Name = "title_ExportDatas";
            this.title_ExportDatas.Size = new System.Drawing.Size(699, 38);
            this.title_ExportDatas.TabIndex = 4;
            this.title_ExportDatas.Text = "输出对象数据";
            // 
            // tableCodeEditor
            // 
            this.tableCodeEditor.ColumnCount = 1;
            this.tableCodeEditor.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableCodeEditor.Controls.Add(this.tbx_Codes, 0, 0);
            this.tableCodeEditor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableCodeEditor.Location = new System.Drawing.Point(3, 402);
            this.tableCodeEditor.Name = "tableCodeEditor";
            this.tableCodeEditor.RowCount = 2;
            this.tableCodeEditor.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableCodeEditor.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.tableCodeEditor.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tableCodeEditor.Size = new System.Drawing.Size(699, 154);
            this.tableCodeEditor.TabIndex = 1;
            // 
            // tbx_Codes
            // 
            this.tbx_Codes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbx_Codes.Location = new System.Drawing.Point(3, 3);
            this.tbx_Codes.Name = "tbx_Codes";
            this.tbx_Codes.Size = new System.Drawing.Size(693, 117);
            this.tbx_Codes.TabIndex = 0;
            this.tbx_Codes.Text = "";
            // 
            // _flowTopPanel
            // 
            this._flowTopPanel.Controls.Add(this.viewMode);
            this._flowTopPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._flowTopPanel.Location = new System.Drawing.Point(3, 3);
            this._flowTopPanel.Name = "_flowTopPanel";
            this._flowTopPanel.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this._flowTopPanel.Size = new System.Drawing.Size(705, 54);
            this._flowTopPanel.TabIndex = 1;
            // 
            // viewMode
            // 
            this.viewMode.BackActive = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            this.viewMode.BackColor = System.Drawing.Color.Gainsboro;
            this.viewMode.BarSize = 5F;
            this.viewMode.Full = true;
            segmentedItem1.Text = "标签";
            segmentedItem2.Text = "编辑器";
            this.viewMode.Items.Add(segmentedItem1);
            this.viewMode.Items.Add(segmentedItem2);
            this.viewMode.Location = new System.Drawing.Point(535, 3);
            this.viewMode.Name = "viewMode";
            this.viewMode.SelectIndex = 0;
            this.viewMode.Size = new System.Drawing.Size(167, 44);
            this.viewMode.TabIndex = 0;
            this.viewMode.Text = "segmented1";
            this.viewMode.SelectIndexChanged += new AntdUI.IntEventHandler(this.viewMode_SelectIndexChanged);
            // 
            // SelectOutputDataForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.mainTable);
            this.Controls.Add(this.formHeader);
            this.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(1024, 600);
            this.Name = "SelectOutputDataForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "结果输出设定";
            this.Shown += new System.EventHandler(this.Form_Shown);
            this.mainTable.ResumeLayout(false);
            this.flowDownBtns.ResumeLayout(false);
            this.mainSpliter.Panel1.ResumeLayout(false);
            this.mainSpliter.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.mainSpliter)).EndInit();
            this.mainSpliter.ResumeLayout(false);
            this.tableResultList.ResumeLayout(false);
            this._flowProjectMethods.ResumeLayout(false);
            this.tableJudgeDetail.ResumeLayout(false);
            this.tableJudgeContents.ResumeLayout(false);
            this.panelDetailList.ResumeLayout(false);
            this.tableCodeEditor.ResumeLayout(false);
            this._flowTopPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.WindowBar formHeader;
        private System.Windows.Forms.TableLayoutPanel mainTable;
        private System.Windows.Forms.SplitContainer mainSpliter;
        private System.Windows.Forms.TableLayoutPanel tableResultList;
        private System.Windows.Forms.FlowLayoutPanel _flowProjectMethods;
        private AntdUI.Button _btn_AddExport;
        private System.Windows.Forms.TableLayoutPanel tableJudgeDetail;
        private System.Windows.Forms.FlowLayoutPanel flowDownBtns;
        private AntdUI.Button btn_Cancel;
        private AntdUI.Button btn_OK;
        private System.Windows.Forms.FlowLayoutPanel _flowTopPanel;
        private AntdUI.Segmented viewMode;
        private System.Windows.Forms.TableLayoutPanel tableCodeEditor;
        private System.Windows.Forms.RichTextBox tbx_Codes;
        private System.Windows.Forms.TableLayoutPanel tableJudgeContents;
        private System.Windows.Forms.Panel panelDetailList;
        private AntdUI.Divider title_ExportDatas;
        private System.Windows.Forms.FlowLayoutPanel _flowTargets;
        private AntdUI.Pagination pageItems;
    }
}