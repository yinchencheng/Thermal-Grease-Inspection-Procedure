
namespace LjdSampleWrapper
{
    partial class LRegionArrayEditor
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
            this.Tips = new AntdUI.TooltipComponent();
            this.btn_EditAll = new AntdUI.Button();
            this.btn_Delete = new AntdUI.Button();
            this.btn_Copy = new AntdUI.Button();
            this.btn_Insert = new AntdUI.Button();
            this.btn_MoveDown = new AntdUI.Button();
            this.btn_MoveUp = new AntdUI.Button();
            this.btn_Add = new AntdUI.Button();
            this.panel_BtnEdits = new System.Windows.Forms.FlowLayoutPanel();
            this.selectRegionType = new AntdUI.Select();
            this.menuRegions = new AntdUI.Menu();
            this.panel_BtnEdits.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_EditAll
            // 
            this.btn_EditAll.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.btn_EditAll.IconRatio = 0.9F;
            this.btn_EditAll.IconSvg = "EditOutlined";
            this.btn_EditAll.Location = new System.Drawing.Point(348, 0);
            this.btn_EditAll.Margin = new System.Windows.Forms.Padding(0);
            this.btn_EditAll.Name = "btn_EditAll";
            this.btn_EditAll.Size = new System.Drawing.Size(90, 37);
            this.btn_EditAll.TabIndex = 1;
            this.btn_EditAll.Text = "编辑";
            this.Tips.SetTip(this.btn_EditAll, "编辑全部检测区域");
            this.btn_EditAll.Type = AntdUI.TTypeMini.Primary;
            this.btn_EditAll.Click += new System.EventHandler(this.btn_EditAll_Click);
            // 
            // btn_Delete
            // 
            this.btn_Delete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btn_Delete.IconRatio = 0.9F;
            this.btn_Delete.IconSvg = "DeleteOutlined";
            this.btn_Delete.Location = new System.Drawing.Point(213, 0);
            this.btn_Delete.Margin = new System.Windows.Forms.Padding(0);
            this.btn_Delete.Name = "btn_Delete";
            this.btn_Delete.Size = new System.Drawing.Size(34, 36);
            this.btn_Delete.TabIndex = 3;
            this.Tips.SetTip(this.btn_Delete, "删除当前选中的区域");
            this.btn_Delete.Click += new System.EventHandler(this.btn_Delete_Click);
            // 
            // btn_Copy
            // 
            this.btn_Copy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btn_Copy.IconRatio = 0.9F;
            this.btn_Copy.IconSvg = "CopyOutlined";
            this.btn_Copy.Location = new System.Drawing.Point(179, 0);
            this.btn_Copy.Margin = new System.Windows.Forms.Padding(0);
            this.btn_Copy.Name = "btn_Copy";
            this.btn_Copy.Size = new System.Drawing.Size(34, 36);
            this.btn_Copy.TabIndex = 2;
            this.Tips.SetTip(this.btn_Copy, "复制选中的区域并添加");
            this.btn_Copy.Click += new System.EventHandler(this.btn_Copy_Click);
            // 
            // btn_Insert
            // 
            this.btn_Insert.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btn_Insert.IconRatio = 0.9F;
            this.btn_Insert.IconSvg = "InsertRowAboveOutlined";
            this.btn_Insert.Location = new System.Drawing.Point(145, 0);
            this.btn_Insert.Margin = new System.Windows.Forms.Padding(0);
            this.btn_Insert.Name = "btn_Insert";
            this.btn_Insert.Size = new System.Drawing.Size(34, 36);
            this.btn_Insert.TabIndex = 4;
            this.Tips.SetTip(this.btn_Insert, "在选中的区域前插入新的检测区域");
            this.btn_Insert.Click += new System.EventHandler(this.btn_Insert_Click);
            // 
            // btn_MoveDown
            // 
            this.btn_MoveDown.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btn_MoveDown.IconRatio = 0.9F;
            this.btn_MoveDown.IconSvg = "CaretDownOutlined";
            this.btn_MoveDown.Location = new System.Drawing.Point(111, 0);
            this.btn_MoveDown.Margin = new System.Windows.Forms.Padding(0);
            this.btn_MoveDown.Name = "btn_MoveDown";
            this.btn_MoveDown.Size = new System.Drawing.Size(34, 36);
            this.btn_MoveDown.TabIndex = 5;
            this.Tips.SetTip(this.btn_MoveDown, "选中的区域的序号下移");
            this.btn_MoveDown.Click += new System.EventHandler(this.btn_MoveDown_Click);
            // 
            // btn_MoveUp
            // 
            this.btn_MoveUp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btn_MoveUp.IconRatio = 0.9F;
            this.btn_MoveUp.IconSvg = "CaretUpOutlined";
            this.btn_MoveUp.Location = new System.Drawing.Point(77, 0);
            this.btn_MoveUp.Margin = new System.Windows.Forms.Padding(0);
            this.btn_MoveUp.Name = "btn_MoveUp";
            this.btn_MoveUp.Size = new System.Drawing.Size(34, 36);
            this.btn_MoveUp.TabIndex = 6;
            this.Tips.SetTip(this.btn_MoveUp, "选中的区域的序号上移");
            this.btn_MoveUp.Click += new System.EventHandler(this.btn_MoveUp_Click);
            // 
            // btn_Add
            // 
            this.btn_Add.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btn_Add.IconRatio = 0.9F;
            this.btn_Add.IconSvg = "AppstoreAddOutlined";
            this.btn_Add.Location = new System.Drawing.Point(43, 0);
            this.btn_Add.Margin = new System.Windows.Forms.Padding(0);
            this.btn_Add.Name = "btn_Add";
            this.btn_Add.Size = new System.Drawing.Size(34, 36);
            this.btn_Add.TabIndex = 7;
            this.Tips.SetTip(this.btn_Add, "添加新的区域");
            this.btn_Add.Click += new System.EventHandler(this.btn_Add_Click);
            // 
            // panel_BtnEdits
            // 
            this.panel_BtnEdits.Controls.Add(this.btn_EditAll);
            this.panel_BtnEdits.Controls.Add(this.selectRegionType);
            this.panel_BtnEdits.Controls.Add(this.btn_Delete);
            this.panel_BtnEdits.Controls.Add(this.btn_Copy);
            this.panel_BtnEdits.Controls.Add(this.btn_Insert);
            this.panel_BtnEdits.Controls.Add(this.btn_MoveDown);
            this.panel_BtnEdits.Controls.Add(this.btn_MoveUp);
            this.panel_BtnEdits.Controls.Add(this.btn_Add);
            this.panel_BtnEdits.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel_BtnEdits.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.panel_BtnEdits.Location = new System.Drawing.Point(0, 0);
            this.panel_BtnEdits.Name = "panel_BtnEdits";
            this.panel_BtnEdits.Size = new System.Drawing.Size(438, 41);
            this.panel_BtnEdits.TabIndex = 3;
            // 
            // selectRegionType
            // 
            this.selectRegionType.List = true;
            this.selectRegionType.Location = new System.Drawing.Point(250, 3);
            this.selectRegionType.Name = "selectRegionType";
            this.selectRegionType.Size = new System.Drawing.Size(95, 34);
            this.selectRegionType.TabIndex = 9;
            this.selectRegionType.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.selectRegionType.SelectedIndexChanged += new AntdUI.IntEventHandler(this.selectRegionType_SelectedIndexChanged);
            // 
            // menuRegions
            // 
            this.menuRegions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.menuRegions.Location = new System.Drawing.Point(0, 41);
            this.menuRegions.Name = "menuRegions";
            this.menuRegions.Size = new System.Drawing.Size(438, 294);
            this.menuRegions.TabIndex = 4;
            // 
            // LRegionArrayEditor
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.menuRegions);
            this.Controls.Add(this.panel_BtnEdits);
            this.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Name = "LRegionArrayEditor";
            this.Size = new System.Drawing.Size(438, 335);
            this.panel_BtnEdits.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private AntdUI.TooltipComponent Tips;
        private System.Windows.Forms.FlowLayoutPanel panel_BtnEdits;
        private AntdUI.Button btn_EditAll;
        private AntdUI.Button btn_Delete;
        private AntdUI.Button btn_Copy;
        private AntdUI.Button btn_Insert;
        private AntdUI.Button btn_MoveDown;
        private AntdUI.Button btn_MoveUp;
        private AntdUI.Button btn_Add;
        private AntdUI.Menu menuRegions;
        private AntdUI.Select selectRegionType;
    }
}
