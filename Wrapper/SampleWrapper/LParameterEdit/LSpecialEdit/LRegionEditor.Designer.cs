
namespace LjdSampleWrapper
{
    partial class LRegionEditor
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
            this._mainTable = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_ParaTitle = new System.Windows.Forms.Label();
            this.panelEditControls = new System.Windows.Forms.Panel();
            this.selectRegionType = new AntdUI.Select();
            this.btn_Edit = new AntdUI.Button();
            this._mainTable.SuspendLayout();
            this.panelEditControls.SuspendLayout();
            this.SuspendLayout();
            // 
            // _mainTable
            // 
            this._mainTable.ColumnCount = 2;
            this._mainTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 200F));
            this._mainTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._mainTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this._mainTable.Controls.Add(this.lbl_ParaTitle, 0, 0);
            this._mainTable.Controls.Add(this.panelEditControls, 1, 0);
            this._mainTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this._mainTable.Location = new System.Drawing.Point(0, 0);
            this._mainTable.Name = "_mainTable";
            this._mainTable.RowCount = 1;
            this._mainTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._mainTable.Size = new System.Drawing.Size(469, 50);
            this._mainTable.TabIndex = 1;
            // 
            // lbl_ParaTitle
            // 
            this.lbl_ParaTitle.AutoSize = true;
            this.lbl_ParaTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_ParaTitle.Location = new System.Drawing.Point(3, 0);
            this.lbl_ParaTitle.Name = "lbl_ParaTitle";
            this.lbl_ParaTitle.Size = new System.Drawing.Size(194, 50);
            this.lbl_ParaTitle.TabIndex = 0;
            this.lbl_ParaTitle.Text = "Title";
            this.lbl_ParaTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelEditControls
            // 
            this.panelEditControls.Controls.Add(this.selectRegionType);
            this.panelEditControls.Controls.Add(this.btn_Edit);
            this.panelEditControls.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelEditControls.Location = new System.Drawing.Point(200, 0);
            this.panelEditControls.Margin = new System.Windows.Forms.Padding(0);
            this.panelEditControls.Name = "panelEditControls";
            this.panelEditControls.Size = new System.Drawing.Size(269, 50);
            this.panelEditControls.TabIndex = 1;
            // 
            // selectRegionType
            // 
            this.selectRegionType.Dock = System.Windows.Forms.DockStyle.Right;
            this.selectRegionType.List = true;
            this.selectRegionType.Location = new System.Drawing.Point(28, 0);
            this.selectRegionType.Name = "selectRegionType";
            this.selectRegionType.Size = new System.Drawing.Size(158, 50);
            this.selectRegionType.TabIndex = 1;
            this.selectRegionType.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.selectRegionType.SelectedIndexChanged += new AntdUI.IntEventHandler(this.selectRegionType_SelectedIndexChanged);
            // 
            // btn_Edit
            // 
            this.btn_Edit.Dock = System.Windows.Forms.DockStyle.Right;
            this.btn_Edit.Location = new System.Drawing.Point(186, 0);
            this.btn_Edit.Name = "btn_Edit";
            this.btn_Edit.Size = new System.Drawing.Size(83, 50);
            this.btn_Edit.TabIndex = 0;
            this.btn_Edit.Text = "编辑";
            this.btn_Edit.Type = AntdUI.TTypeMini.Primary;
            this.btn_Edit.Click += new System.EventHandler(this.btn_Edit_Click);
            // 
            // LRegionEditor
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this._mainTable);
            this.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Name = "LRegionEditor";
            this.Size = new System.Drawing.Size(469, 50);
            this._mainTable.ResumeLayout(false);
            this._mainTable.PerformLayout();
            this.panelEditControls.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel _mainTable;
        private System.Windows.Forms.Label lbl_ParaTitle;
        private System.Windows.Forms.Panel panelEditControls;
        private AntdUI.Button btn_Edit;
        private AntdUI.Select selectRegionType;
    }
}
