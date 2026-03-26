
namespace LjdSampleWrapper.LMonitor
{
    partial class ImageStripBar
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
            AntdUI.SegmentedItem segmentedItem3 = new AntdUI.SegmentedItem();
            this.topBtns = new System.Windows.Forms.FlowLayoutPanel();
            this.btn_Reload = new AntdUI.Button();
            this.btn_RunNext = new AntdUI.Button();
            this.lbl_ImgIdx = new AntdUI.Label();
            this.btn_RunLast = new AntdUI.Button();
            this.seg_Judge = new AntdUI.Segmented();
            this.mainTable = new System.Windows.Forms.TableLayoutPanel();
            this.paginationImages = new AntdUI.Pagination();
            this.panelImages = new System.Windows.Forms.Panel();
            this.topBtns.SuspendLayout();
            this.mainTable.SuspendLayout();
            this.SuspendLayout();
            // 
            // topBtns
            // 
            this.topBtns.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
            this.topBtns.Controls.Add(this.btn_Reload);
            this.topBtns.Controls.Add(this.btn_RunNext);
            this.topBtns.Controls.Add(this.lbl_ImgIdx);
            this.topBtns.Controls.Add(this.btn_RunLast);
            this.topBtns.Controls.Add(this.seg_Judge);
            this.topBtns.Dock = System.Windows.Forms.DockStyle.Fill;
            this.topBtns.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.topBtns.Location = new System.Drawing.Point(502, 0);
            this.topBtns.Margin = new System.Windows.Forms.Padding(0);
            this.topBtns.Name = "topBtns";
            this.topBtns.Size = new System.Drawing.Size(489, 32);
            this.topBtns.TabIndex = 0;
            // 
            // btn_Reload
            // 
            this.btn_Reload.DefaultBack = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btn_Reload.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_Reload.ForeColor = System.Drawing.Color.Gainsboro;
            this.btn_Reload.IconRatio = 0.8F;
            this.btn_Reload.IconSvg = "RedoOutlined";
            this.btn_Reload.Location = new System.Drawing.Point(375, 3);
            this.btn_Reload.Name = "btn_Reload";
            this.btn_Reload.Radius = 3;
            this.btn_Reload.Size = new System.Drawing.Size(111, 28);
            this.btn_Reload.TabIndex = 2;
            this.btn_Reload.Text = "更新";
            this.btn_Reload.WaveSize = 2;
            this.btn_Reload.Click += new System.EventHandler(this.btn_Reload_Click);
            // 
            // btn_RunNext
            // 
            this.btn_RunNext.DefaultBack = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btn_RunNext.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            this.btn_RunNext.IconRatio = 0.8F;
            this.btn_RunNext.IconSvg = "CaretRightOutlined";
            this.btn_RunNext.Location = new System.Drawing.Point(333, 3);
            this.btn_RunNext.Name = "btn_RunNext";
            this.btn_RunNext.Radius = 3;
            this.btn_RunNext.Size = new System.Drawing.Size(36, 28);
            this.btn_RunNext.TabIndex = 5;
            this.btn_RunNext.WaveSize = 2;
            this.btn_RunNext.Click += new System.EventHandler(this.btn_RunNext_Click);
            // 
            // lbl_ImgIdx
            // 
            this.lbl_ImgIdx.ForeColor = System.Drawing.Color.Gainsboro;
            this.lbl_ImgIdx.Location = new System.Drawing.Point(229, 3);
            this.lbl_ImgIdx.Name = "lbl_ImgIdx";
            this.lbl_ImgIdx.Size = new System.Drawing.Size(98, 28);
            this.lbl_ImgIdx.TabIndex = 8;
            this.lbl_ImgIdx.Text = "0/0";
            this.lbl_ImgIdx.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_RunLast
            // 
            this.btn_RunLast.DefaultBack = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btn_RunLast.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            this.btn_RunLast.IconRatio = 0.8F;
            this.btn_RunLast.IconSvg = "CaretLeftOutlined";
            this.btn_RunLast.Location = new System.Drawing.Point(187, 3);
            this.btn_RunLast.Name = "btn_RunLast";
            this.btn_RunLast.Radius = 3;
            this.btn_RunLast.Size = new System.Drawing.Size(36, 28);
            this.btn_RunLast.TabIndex = 6;
            this.btn_RunLast.WaveSize = 2;
            this.btn_RunLast.Click += new System.EventHandler(this.btn_RunLast_Click);
            // 
            // seg_Judge
            // 
            this.seg_Judge.BackActive = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            this.seg_Judge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.seg_Judge.BarPadding = 2;
            this.seg_Judge.BarSize = 0F;
            this.seg_Judge.ForeActive = System.Drawing.Color.White;
            this.seg_Judge.ForeColor = System.Drawing.Color.White;
            this.seg_Judge.ForeHover = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            segmentedItem1.Text = "全部";
            segmentedItem2.Text = "OK";
            segmentedItem3.Text = "NG";
            this.seg_Judge.Items.Add(segmentedItem1);
            this.seg_Judge.Items.Add(segmentedItem2);
            this.seg_Judge.Items.Add(segmentedItem3);
            this.seg_Judge.Location = new System.Drawing.Point(24, 3);
            this.seg_Judge.Name = "seg_Judge";
            this.seg_Judge.SelectIndex = 0;
            this.seg_Judge.Size = new System.Drawing.Size(157, 28);
            this.seg_Judge.TabIndex = 9;
            this.seg_Judge.Text = "segmented1";
            this.seg_Judge.SelectIndexChanged += new AntdUI.IntEventHandler(this.seg_Judge_SelectIndexChanged);
            // 
            // mainTable
            // 
            this.mainTable.AutoSize = true;
            this.mainTable.ColumnCount = 2;
            this.mainTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 489F));
            this.mainTable.Controls.Add(this.topBtns, 1, 0);
            this.mainTable.Controls.Add(this.paginationImages, 0, 0);
            this.mainTable.Controls.Add(this.panelImages, 0, 1);
            this.mainTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainTable.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.mainTable.ForeColor = System.Drawing.Color.White;
            this.mainTable.Location = new System.Drawing.Point(0, 0);
            this.mainTable.Name = "mainTable";
            this.mainTable.RowCount = 2;
            this.mainTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.mainTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainTable.Size = new System.Drawing.Size(991, 180);
            this.mainTable.TabIndex = 1;
            // 
            // paginationImages
            // 
            this.paginationImages.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
            this.paginationImages.BorderWidth = 0F;
            this.paginationImages.Dock = System.Windows.Forms.DockStyle.Fill;
            this.paginationImages.Fill = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            this.paginationImages.ForeColor = System.Drawing.Color.White;
            this.paginationImages.Location = new System.Drawing.Point(0, 0);
            this.paginationImages.Margin = new System.Windows.Forms.Padding(0);
            this.paginationImages.Name = "paginationImages";
            this.paginationImages.Size = new System.Drawing.Size(502, 32);
            this.paginationImages.TabIndex = 1;
            this.paginationImages.Text = "pagination1";
            this.paginationImages.ValueChanged += new AntdUI.PageValueEventHandler(this.paginationImages_ValueChanged);
            // 
            // panelImages
            // 
            this.panelImages.AutoScroll = true;
            this.mainTable.SetColumnSpan(this.panelImages, 2);
            this.panelImages.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelImages.Location = new System.Drawing.Point(0, 32);
            this.panelImages.Margin = new System.Windows.Forms.Padding(0);
            this.panelImages.Name = "panelImages";
            this.panelImages.Size = new System.Drawing.Size(991, 148);
            this.panelImages.TabIndex = 2;
            // 
            // ImageStripBar
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.Controls.Add(this.mainTable);
            this.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ForeColor = System.Drawing.Color.White;
            this.Name = "ImageStripBar";
            this.Size = new System.Drawing.Size(991, 180);
            this.topBtns.ResumeLayout(false);
            this.mainTable.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel topBtns;
        private AntdUI.Button btn_Reload;
        private AntdUI.Button btn_RunNext;
        private AntdUI.Button btn_RunLast;
        private System.Windows.Forms.TableLayoutPanel mainTable;
        private AntdUI.Pagination paginationImages;
        private System.Windows.Forms.Panel panelImages;
        private AntdUI.Label lbl_ImgIdx;
        private AntdUI.Segmented seg_Judge;
    }
}
