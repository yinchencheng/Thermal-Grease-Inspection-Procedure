
namespace LjdSampleWrapper
{
    partial class JudgeDetail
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
            this.lbl_Name = new AntdUI.Label();
            this.tbx_Name = new AntdUI.Input();
            this.lbl_Value = new AntdUI.Label();
            this.lbl_ValueText = new AntdUI.Label();
            this.cbx_UseLowLimit = new AntdUI.Checkbox();
            this.tbx_LowLimit = new AntdUI.InputNumber();
            this.cbx_UseUpLimit = new AntdUI.Checkbox();
            this.tbx_HiLimit = new AntdUI.InputNumber();
            this.lbl_Judge = new AntdUI.Label();
            this.tip = new AntdUI.TooltipComponent();
            this.lbl_VarName = new AntdUI.Label();
            this.lbl_VarTitle = new AntdUI.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbl_Name
            // 
            this.lbl_Name.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_Name.Location = new System.Drawing.Point(3, 3);
            this.lbl_Name.Name = "lbl_Name";
            this.lbl_Name.Size = new System.Drawing.Size(94, 34);
            this.lbl_Name.TabIndex = 0;
            this.lbl_Name.Text = "名称";
            this.lbl_Name.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lbl_Name.TooltipConfig = null;
            // 
            // tbx_Name
            // 
            this.tableLayoutPanel1.SetColumnSpan(this.tbx_Name, 3);
            this.tbx_Name.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbx_Name.Location = new System.Drawing.Point(103, 3);
            this.tbx_Name.Name = "tbx_Name";
            this.tbx_Name.Size = new System.Drawing.Size(294, 34);
            this.tbx_Name.TabIndex = 1;
            this.tbx_Name.TextChanged += new System.EventHandler(this.tbx_Name_TextChanged);
            // 
            // lbl_Value
            // 
            this.lbl_Value.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_Value.Location = new System.Drawing.Point(3, 83);
            this.lbl_Value.Name = "lbl_Value";
            this.lbl_Value.Size = new System.Drawing.Size(94, 34);
            this.lbl_Value.TabIndex = 6;
            this.lbl_Value.Text = "数值";
            this.lbl_Value.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lbl_Value.TooltipConfig = null;
            // 
            // lbl_ValueText
            // 
            this.lbl_ValueText.BackColor = System.Drawing.SystemColors.Control;
            this.tableLayoutPanel1.SetColumnSpan(this.lbl_ValueText, 2);
            this.lbl_ValueText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_ValueText.Location = new System.Drawing.Point(103, 83);
            this.lbl_ValueText.Name = "lbl_ValueText";
            this.lbl_ValueText.Size = new System.Drawing.Size(194, 34);
            this.lbl_ValueText.TabIndex = 7;
            this.lbl_ValueText.Text = "";
            this.lbl_ValueText.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_ValueText.TooltipConfig = null;
            // 
            // cbx_UseLowLimit
            // 
            this.cbx_UseLowLimit.AutoCheck = true;
            this.cbx_UseLowLimit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbx_UseLowLimit.Location = new System.Drawing.Point(3, 123);
            this.cbx_UseLowLimit.Name = "cbx_UseLowLimit";
            this.cbx_UseLowLimit.Size = new System.Drawing.Size(94, 34);
            this.cbx_UseLowLimit.TabIndex = 2;
            this.cbx_UseLowLimit.Text = "下限";
            this.cbx_UseLowLimit.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.cbx_UseLowLimit.CheckedChanged += new AntdUI.BoolEventHandler(this.cbx_UseLowLimit_CheckedChanged);
            // 
            // tbx_LowLimit
            // 
            this.tbx_LowLimit.DecimalPlaces = 3;
            this.tbx_LowLimit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbx_LowLimit.Location = new System.Drawing.Point(103, 123);
            this.tbx_LowLimit.Name = "tbx_LowLimit";
            this.tbx_LowLimit.Size = new System.Drawing.Size(94, 34);
            this.tbx_LowLimit.TabIndex = 3;
            this.tbx_LowLimit.Text = "-5.000";
            this.tbx_LowLimit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.tbx_LowLimit.Value = new decimal(new int[] {
            5,
            0,
            0,
            -2147483648});
            this.tbx_LowLimit.ValueChanged += new AntdUI.DecimalEventHandler(this.tbx_LowLimit_ValueChanged);
            // 
            // cbx_UseUpLimit
            // 
            this.cbx_UseUpLimit.AutoCheck = true;
            this.cbx_UseUpLimit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbx_UseUpLimit.Location = new System.Drawing.Point(203, 123);
            this.cbx_UseUpLimit.Name = "cbx_UseUpLimit";
            this.cbx_UseUpLimit.Size = new System.Drawing.Size(94, 34);
            this.cbx_UseUpLimit.TabIndex = 4;
            this.cbx_UseUpLimit.Text = "上限";
            this.cbx_UseUpLimit.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.cbx_UseUpLimit.CheckedChanged += new AntdUI.BoolEventHandler(this.cbx_UseUpLimit_CheckedChanged);
            // 
            // tbx_HiLimit
            // 
            this.tbx_HiLimit.DecimalPlaces = 3;
            this.tbx_HiLimit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbx_HiLimit.Location = new System.Drawing.Point(303, 123);
            this.tbx_HiLimit.Name = "tbx_HiLimit";
            this.tbx_HiLimit.Size = new System.Drawing.Size(94, 34);
            this.tbx_HiLimit.TabIndex = 5;
            this.tbx_HiLimit.Text = "-5.000";
            this.tbx_HiLimit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.tbx_HiLimit.Value = new decimal(new int[] {
            5,
            0,
            0,
            -2147483648});
            this.tbx_HiLimit.ValueChanged += new AntdUI.DecimalEventHandler(this.tbx_HiLimit_ValueChanged);
            // 
            // lbl_Judge
            // 
            this.lbl_Judge.BackColor = System.Drawing.Color.Red;
            this.lbl_Judge.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_Judge.Font = new System.Drawing.Font("微软雅黑", 16F, System.Drawing.FontStyle.Bold);
            this.lbl_Judge.ForeColor = System.Drawing.Color.White;
            this.lbl_Judge.Location = new System.Drawing.Point(303, 83);
            this.lbl_Judge.Name = "lbl_Judge";
            this.lbl_Judge.Size = new System.Drawing.Size(94, 34);
            this.lbl_Judge.TabIndex = 1;
            this.lbl_Judge.Text = "OK";
            this.lbl_Judge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_Judge.TooltipConfig = null;
            // 
            // tip
            // 
            this.tip.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            // 
            // lbl_VarName
            // 
            this.lbl_VarName.BackColor = System.Drawing.SystemColors.Control;
            this.tableLayoutPanel1.SetColumnSpan(this.lbl_VarName, 3);
            this.lbl_VarName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_VarName.Location = new System.Drawing.Point(103, 43);
            this.lbl_VarName.Name = "lbl_VarName";
            this.lbl_VarName.Size = new System.Drawing.Size(294, 34);
            this.lbl_VarName.TabIndex = 8;
            this.lbl_VarName.Text = "";
            this.lbl_VarName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_VarName.TooltipConfig = null;
            // 
            // lbl_VarTitle
            // 
            this.lbl_VarTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_VarTitle.Location = new System.Drawing.Point(3, 43);
            this.lbl_VarTitle.Name = "lbl_VarTitle";
            this.lbl_VarTitle.Size = new System.Drawing.Size(94, 34);
            this.lbl_VarTitle.TabIndex = 9;
            this.lbl_VarTitle.Text = "变量名";
            this.lbl_VarTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lbl_VarTitle.TooltipConfig = null;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 4;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.tbx_HiLimit, 3, 3);
            this.tableLayoutPanel1.Controls.Add(this.cbx_UseUpLimit, 2, 3);
            this.tableLayoutPanel1.Controls.Add(this.tbx_LowLimit, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.cbx_UseLowLimit, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.lbl_ValueText, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.lbl_Value, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.lbl_VarName, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.lbl_VarTitle, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.tbx_Name, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.lbl_Name, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.lbl_Judge, 3, 2);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 5;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(400, 160);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // JudgeDetail
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.MinimumSize = new System.Drawing.Size(400, 160);
            this.Name = "JudgeDetail";
            this.Size = new System.Drawing.Size(400, 160);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private AntdUI.Label lbl_Name;
        private AntdUI.Input tbx_Name;
        private AntdUI.Checkbox cbx_UseLowLimit;
        private AntdUI.InputNumber tbx_LowLimit;
        private AntdUI.Checkbox cbx_UseUpLimit;
        private AntdUI.InputNumber tbx_HiLimit;
        private AntdUI.Label lbl_Value;
        private AntdUI.Label lbl_ValueText;
        private AntdUI.Label lbl_Judge;
        private AntdUI.TooltipComponent tip;
        private AntdUI.Label lbl_VarTitle;
        private AntdUI.Label lbl_VarName;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
    }
}
