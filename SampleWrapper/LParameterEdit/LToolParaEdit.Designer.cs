
namespace LjdSampleWrapper
{
    partial class LToolParaEdit
    {
        /// <summary> 
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 组件设计器生成的代码

        /// <summary> 
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            AntdUI.SegmentedItem segmentedItem1 = new AntdUI.SegmentedItem();
            AntdUI.SegmentedItem segmentedItem2 = new AntdUI.SegmentedItem();
            this.mainSpilter = new System.Windows.Forms.SplitContainer();
            this.panelEdit = new System.Windows.Forms.Panel();
            this.panelParaEditors = new System.Windows.Forms.Panel();
            this.panelSelect = new System.Windows.Forms.Panel();
            this.segEditPanel = new AntdUI.Segmented();
            this.tbx_EditLog = new System.Windows.Forms.TextBox();
            this._flowButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btn_Close = new AntdUI.Button();
            this.dividerLog = new AntdUI.Divider();
            ((System.ComponentModel.ISupportInitialize)(this.mainSpilter)).BeginInit();
            this.mainSpilter.Panel1.SuspendLayout();
            this.mainSpilter.Panel2.SuspendLayout();
            this.mainSpilter.SuspendLayout();
            this.panelEdit.SuspendLayout();
            this.panelSelect.SuspendLayout();
            this._flowButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // mainSpilter
            // 
            this.mainSpilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainSpilter.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.mainSpilter.Location = new System.Drawing.Point(0, 0);
            this.mainSpilter.Name = "mainSpilter";
            this.mainSpilter.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // mainSpilter.Panel1
            // 
            this.mainSpilter.Panel1.Controls.Add(this.panelEdit);
            this.mainSpilter.Panel1.Controls.Add(this.panelSelect);
            this.mainSpilter.Panel1MinSize = 150;
            // 
            // mainSpilter.Panel2
            // 
            this.mainSpilter.Panel2.Controls.Add(this.tbx_EditLog);
            this.mainSpilter.Panel2.Controls.Add(this._flowButtons);
            this.mainSpilter.Panel2.Controls.Add(this.dividerLog);
            this.mainSpilter.Panel2MinSize = 150;
            this.mainSpilter.Size = new System.Drawing.Size(419, 600);
            this.mainSpilter.SplitterDistance = 350;
            this.mainSpilter.TabIndex = 3;
            // 
            // panelEdit
            // 
            this.panelEdit.Controls.Add(this.panelParaEditors);
            this.panelEdit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelEdit.Location = new System.Drawing.Point(0, 45);
            this.panelEdit.Name = "panelEdit";
            this.panelEdit.Size = new System.Drawing.Size(419, 305);
            this.panelEdit.TabIndex = 2;
            // 
            // panelParaEditors
            // 
            this.panelParaEditors.AutoScroll = true;
            this.panelParaEditors.BackColor = System.Drawing.Color.White;
            this.panelParaEditors.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelParaEditors.Location = new System.Drawing.Point(0, 0);
            this.panelParaEditors.Name = "panelParaEditors";
            this.panelParaEditors.Size = new System.Drawing.Size(419, 305);
            this.panelParaEditors.TabIndex = 1;
            // 
            // panelSelect
            // 
            this.panelSelect.Controls.Add(this.segEditPanel);
            this.panelSelect.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSelect.Location = new System.Drawing.Point(0, 0);
            this.panelSelect.Name = "panelSelect";
            this.panelSelect.Size = new System.Drawing.Size(419, 45);
            this.panelSelect.TabIndex = 0;
            // 
            // segEditPanel
            // 
            this.segEditPanel.BackActive = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(117)))), ((int)(((byte)(255)))));
            this.segEditPanel.BackColor = System.Drawing.Color.White;
            this.segEditPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.segEditPanel.ForeActive = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.segEditPanel.IconAlign = AntdUI.TAlignMini.Left;
            segmentedItem1.IconSvg = "GatewayOutlined";
            segmentedItem1.Text = "检测区域";
            segmentedItem2.IconSvg = "FormOutlined";
            segmentedItem2.Text = "详细参数";
            this.segEditPanel.Items.Add(segmentedItem1);
            this.segEditPanel.Items.Add(segmentedItem2);
            this.segEditPanel.Location = new System.Drawing.Point(0, 0);
            this.segEditPanel.Name = "segEditPanel";
            this.segEditPanel.Size = new System.Drawing.Size(419, 45);
            this.segEditPanel.TabIndex = 1;
            this.segEditPanel.Text = "segmented1";
            this.segEditPanel.SelectIndexChanged += new AntdUI.IntEventHandler(this.segEditPanel_SelectIndexChanged);
            // 
            // tbx_EditLog
            // 
            this.tbx_EditLog.BackColor = System.Drawing.Color.White;
            this.tbx_EditLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbx_EditLog.Location = new System.Drawing.Point(0, 23);
            this.tbx_EditLog.Multiline = true;
            this.tbx_EditLog.Name = "tbx_EditLog";
            this.tbx_EditLog.ReadOnly = true;
            this.tbx_EditLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.tbx_EditLog.Size = new System.Drawing.Size(419, 179);
            this.tbx_EditLog.TabIndex = 0;
            // 
            // _flowButtons
            // 
            this._flowButtons.Controls.Add(this.btn_Close);
            this._flowButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._flowButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this._flowButtons.Location = new System.Drawing.Point(0, 202);
            this._flowButtons.Name = "_flowButtons";
            this._flowButtons.Size = new System.Drawing.Size(419, 44);
            this._flowButtons.TabIndex = 1;
            // 
            // btn_Close
            // 
            this.btn_Close.Location = new System.Drawing.Point(318, 0);
            this.btn_Close.Margin = new System.Windows.Forms.Padding(0);
            this.btn_Close.Name = "btn_Close";
            this.btn_Close.Size = new System.Drawing.Size(101, 44);
            this.btn_Close.TabIndex = 0;
            this.btn_Close.Text = "确定";
            this.btn_Close.Type = AntdUI.TTypeMini.Primary;
            this.btn_Close.Click += new System.EventHandler(this.btn_Close_Click);
            // 
            // dividerLog
            // 
            this.dividerLog.Dock = System.Windows.Forms.DockStyle.Top;
            this.dividerLog.ForeColor = System.Drawing.Color.Gray;
            this.dividerLog.Location = new System.Drawing.Point(0, 0);
            this.dividerLog.Name = "dividerLog";
            this.dividerLog.Size = new System.Drawing.Size(419, 23);
            this.dividerLog.TabIndex = 0;
            this.dividerLog.Text = "参数修改详细";
            // 
            // LToolParaEdit
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.mainSpilter);
            this.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Name = "LToolParaEdit";
            this.Size = new System.Drawing.Size(419, 600);
            this.mainSpilter.Panel1.ResumeLayout(false);
            this.mainSpilter.Panel2.ResumeLayout(false);
            this.mainSpilter.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.mainSpilter)).EndInit();
            this.mainSpilter.ResumeLayout(false);
            this.panelEdit.ResumeLayout(false);
            this.panelSelect.ResumeLayout(false);
            this._flowButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.SplitContainer mainSpilter;
        private System.Windows.Forms.Panel panelEdit;
        private System.Windows.Forms.Panel panelParaEditors;
        private System.Windows.Forms.Panel panelSelect;
        private AntdUI.Segmented segEditPanel;
        private System.Windows.Forms.TextBox tbx_EditLog;
        private System.Windows.Forms.FlowLayoutPanel _flowButtons;
        private AntdUI.Button btn_Close;
        private AntdUI.Divider dividerLog;
    }
}
