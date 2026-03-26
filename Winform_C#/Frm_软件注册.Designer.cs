
partial class Frm_软件注册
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

    #region Windows 窗体设计器生成的代码

    /// <summary>
    /// 设计器支持所需的方法 - 不要修改
    /// 使用代码编辑器修改此方法的内容。
    /// </summary>
    private void InitializeComponent()
    {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_软件注册));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.btn_用户验证 = new Sunny.UI.UIButton();
            this.uiButton2 = new Sunny.UI.UIButton();
            this.uiButton3 = new Sunny.UI.UIButton();
            this.txt_用户验证码 = new Sunny.UI.UITextBox();
            this.txt_机器码 = new Sunny.UI.UITextBox();
            this.txt_注册码 = new Sunny.UI.UITextBox();
            this.cmb_授权时长 = new Sunny.UI.UIComboBox();
            this.chk_本机注册 = new Sunny.UI.UICheckBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("黑体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.ForeColor = System.Drawing.Color.Silver;
            this.label1.Location = new System.Drawing.Point(10, 90);
            this.label1.Margin = new System.Windows.Forms.Padding(10, 10, 3, 3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 24);
            this.label1.TabIndex = 5;
            this.label1.Text = "验证码";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Font = new System.Drawing.Font("黑体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.ForeColor = System.Drawing.Color.Silver;
            this.label2.Location = new System.Drawing.Point(10, 127);
            this.label2.Margin = new System.Windows.Forms.Padding(10, 10, 3, 3);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 24);
            this.label2.TabIndex = 6;
            this.label2.Text = "机器码";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Font = new System.Drawing.Font("黑体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label3.ForeColor = System.Drawing.Color.Silver;
            this.label3.Location = new System.Drawing.Point(10, 164);
            this.label3.Margin = new System.Windows.Forms.Padding(10, 10, 3, 3);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(67, 24);
            this.label3.TabIndex = 7;
            this.label3.Text = "注册码";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Font = new System.Drawing.Font("黑体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label4.ForeColor = System.Drawing.Color.Silver;
            this.label4.Location = new System.Drawing.Point(10, 201);
            this.label4.Margin = new System.Windows.Forms.Padding(10, 10, 3, 3);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(67, 25);
            this.label4.TabIndex = 9;
            this.label4.Text = "授权时长";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tableLayoutPanel1.Controls.Add(this.label1, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.label2, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.label3, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.label4, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.btn_用户验证, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.uiButton2, 2, 2);
            this.tableLayoutPanel1.Controls.Add(this.uiButton3, 2, 4);
            this.tableLayoutPanel1.Controls.Add(this.txt_用户验证码, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.txt_机器码, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.txt_注册码, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.cmb_授权时长, 1, 4);
            this.tableLayoutPanel1.Controls.Add(this.chk_本机注册, 2, 3);
            this.tableLayoutPanel1.Controls.Add(this.pictureBox2, 2, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 5;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(967, 229);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // btn_用户验证
            // 
            this.btn_用户验证.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_用户验证.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_用户验证.FillColor = System.Drawing.Color.Black;
            this.btn_用户验证.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_用户验证.Location = new System.Drawing.Point(890, 83);
            this.btn_用户验证.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_用户验证.Name = "btn_用户验证";
            this.btn_用户验证.Radius = 15;
            this.btn_用户验证.Size = new System.Drawing.Size(74, 31);
            this.btn_用户验证.Style = Sunny.UI.UIStyle.Custom;
            this.btn_用户验证.TabIndex = 10;
            this.btn_用户验证.Text = "用户验证";
            this.btn_用户验证.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_用户验证.Click += new System.EventHandler(this.btn_用户验证_Click);
            // 
            // uiButton2
            // 
            this.uiButton2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.uiButton2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiButton2.FillColor = System.Drawing.Color.Black;
            this.uiButton2.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiButton2.Location = new System.Drawing.Point(890, 120);
            this.uiButton2.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiButton2.Name = "uiButton2";
            this.uiButton2.Radius = 15;
            this.uiButton2.Size = new System.Drawing.Size(74, 31);
            this.uiButton2.Style = Sunny.UI.UIStyle.Custom;
            this.uiButton2.TabIndex = 11;
            this.uiButton2.Text = "获取机器码";
            this.uiButton2.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiButton2.Click += new System.EventHandler(this.uiButton2_Click);
            // 
            // uiButton3
            // 
            this.uiButton3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.uiButton3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiButton3.FillColor = System.Drawing.Color.Black;
            this.uiButton3.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiButton3.Location = new System.Drawing.Point(890, 194);
            this.uiButton3.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiButton3.Name = "uiButton3";
            this.uiButton3.Radius = 15;
            this.uiButton3.Size = new System.Drawing.Size(74, 32);
            this.uiButton3.Style = Sunny.UI.UIStyle.Custom;
            this.uiButton3.TabIndex = 12;
            this.uiButton3.Text = "生成注册码";
            this.uiButton3.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiButton3.Click += new System.EventHandler(this.uiButton3_Click);
            // 
            // txt_用户验证码
            // 
            this.txt_用户验证码.ButtonFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.txt_用户验证码.ButtonFillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(163)))), ((int)(((byte)(163)))));
            this.txt_用户验证码.ButtonFillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(112)))), ((int)(((byte)(112)))));
            this.txt_用户验证码.ButtonRectColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.txt_用户验证码.ButtonRectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(163)))), ((int)(((byte)(163)))));
            this.txt_用户验证码.ButtonRectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(112)))), ((int)(((byte)(112)))));
            this.txt_用户验证码.ButtonStyleInherited = false;
            this.txt_用户验证码.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_用户验证码.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txt_用户验证码.FillColor = System.Drawing.Color.Black;
            this.txt_用户验证码.FillColor2 = System.Drawing.Color.Black;
            this.txt_用户验证码.FillDisableColor = System.Drawing.Color.Black;
            this.txt_用户验证码.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txt_用户验证码.ForeColor = System.Drawing.Color.White;
            this.txt_用户验证码.ForeDisableColor = System.Drawing.Color.Gray;
            this.txt_用户验证码.Location = new System.Drawing.Point(81, 81);
            this.txt_用户验证码.Margin = new System.Windows.Forms.Padding(1);
            this.txt_用户验证码.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_用户验证码.Name = "txt_用户验证码";
            this.txt_用户验证码.Padding = new System.Windows.Forms.Padding(5);
            this.txt_用户验证码.PasswordChar = '*';
            this.txt_用户验证码.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(58)))), ((int)(((byte)(92)))));
            this.txt_用户验证码.ScrollBarColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.txt_用户验证码.ScrollBarStyleInherited = false;
            this.txt_用户验证码.ShowText = false;
            this.txt_用户验证码.Size = new System.Drawing.Size(805, 35);
            this.txt_用户验证码.Style = Sunny.UI.UIStyle.Custom;
            this.txt_用户验证码.TabIndex = 14;
            this.txt_用户验证码.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_用户验证码.Watermark = "";
            // 
            // txt_机器码
            // 
            this.txt_机器码.ButtonFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.txt_机器码.ButtonFillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(163)))), ((int)(((byte)(163)))));
            this.txt_机器码.ButtonFillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(112)))), ((int)(((byte)(112)))));
            this.txt_机器码.ButtonRectColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.txt_机器码.ButtonRectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(163)))), ((int)(((byte)(163)))));
            this.txt_机器码.ButtonRectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(112)))), ((int)(((byte)(112)))));
            this.txt_机器码.ButtonStyleInherited = false;
            this.txt_机器码.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_机器码.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txt_机器码.Enabled = false;
            this.txt_机器码.FillColor = System.Drawing.Color.Black;
            this.txt_机器码.FillColor2 = System.Drawing.Color.Black;
            this.txt_机器码.FillDisableColor = System.Drawing.Color.Black;
            this.txt_机器码.FillReadOnlyColor = System.Drawing.Color.Black;
            this.txt_机器码.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txt_机器码.ForeColor = System.Drawing.Color.White;
            this.txt_机器码.ForeDisableColor = System.Drawing.Color.Gray;
            this.txt_机器码.Location = new System.Drawing.Point(81, 118);
            this.txt_机器码.Margin = new System.Windows.Forms.Padding(1);
            this.txt_机器码.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_机器码.Name = "txt_机器码";
            this.txt_机器码.Padding = new System.Windows.Forms.Padding(5);
            this.txt_机器码.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(58)))), ((int)(((byte)(92)))));
            this.txt_机器码.ScrollBarColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.txt_机器码.ScrollBarStyleInherited = false;
            this.txt_机器码.ShowText = false;
            this.txt_机器码.Size = new System.Drawing.Size(805, 35);
            this.txt_机器码.Style = Sunny.UI.UIStyle.Custom;
            this.txt_机器码.TabIndex = 13;
            this.txt_机器码.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_机器码.Watermark = "";
            // 
            // txt_注册码
            // 
            this.txt_注册码.ButtonFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.txt_注册码.ButtonFillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(163)))), ((int)(((byte)(163)))));
            this.txt_注册码.ButtonFillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(112)))), ((int)(((byte)(112)))));
            this.txt_注册码.ButtonForeColor = System.Drawing.Color.Gray;
            this.txt_注册码.ButtonForeHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txt_注册码.ButtonForePressColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txt_注册码.ButtonRectColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.txt_注册码.ButtonRectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(163)))), ((int)(((byte)(163)))));
            this.txt_注册码.ButtonRectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(112)))), ((int)(((byte)(112)))));
            this.txt_注册码.ButtonStyleInherited = false;
            this.txt_注册码.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_注册码.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txt_注册码.Enabled = false;
            this.txt_注册码.FillColor = System.Drawing.Color.Black;
            this.txt_注册码.FillColor2 = System.Drawing.Color.Black;
            this.txt_注册码.FillDisableColor = System.Drawing.Color.Black;
            this.txt_注册码.FillReadOnlyColor = System.Drawing.Color.Black;
            this.txt_注册码.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txt_注册码.ForeColor = System.Drawing.Color.White;
            this.txt_注册码.ForeDisableColor = System.Drawing.Color.Gray;
            this.txt_注册码.Location = new System.Drawing.Point(81, 155);
            this.txt_注册码.Margin = new System.Windows.Forms.Padding(1);
            this.txt_注册码.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_注册码.Name = "txt_注册码";
            this.txt_注册码.Padding = new System.Windows.Forms.Padding(5);
            this.txt_注册码.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(58)))), ((int)(((byte)(92)))));
            this.txt_注册码.ScrollBarColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.txt_注册码.ScrollBarStyleInherited = false;
            this.txt_注册码.ShowText = false;
            this.txt_注册码.Size = new System.Drawing.Size(805, 35);
            this.txt_注册码.Style = Sunny.UI.UIStyle.Custom;
            this.txt_注册码.TabIndex = 15;
            this.txt_注册码.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_注册码.Watermark = "";
            // 
            // cmb_授权时长
            // 
            this.cmb_授权时长.DataSource = null;
            this.cmb_授权时长.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmb_授权时长.Enabled = false;
            this.cmb_授权时长.FillColor = System.Drawing.Color.Black;
            this.cmb_授权时长.FillColor2 = System.Drawing.Color.Black;
            this.cmb_授权时长.FillDisableColor = System.Drawing.Color.Black;
            this.cmb_授权时长.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cmb_授权时长.ForeColor = System.Drawing.Color.White;
            this.cmb_授权时长.ForeDisableColor = System.Drawing.Color.Gray;
            this.cmb_授权时长.ItemHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this.cmb_授权时长.Items.AddRange(new object[] {
            "一星期",
            "一个月",
            "三个月",
            "一年",
            "三年",
            "十年"});
            this.cmb_授权时长.ItemSelectForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.cmb_授权时长.Location = new System.Drawing.Point(81, 192);
            this.cmb_授权时长.Margin = new System.Windows.Forms.Padding(1);
            this.cmb_授权时长.MinimumSize = new System.Drawing.Size(63, 0);
            this.cmb_授权时长.Name = "cmb_授权时长";
            this.cmb_授权时长.Padding = new System.Windows.Forms.Padding(0, 0, 30, 2);
            this.cmb_授权时长.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(58)))), ((int)(((byte)(92)))));
            this.cmb_授权时长.Size = new System.Drawing.Size(805, 36);
            this.cmb_授权时长.Style = Sunny.UI.UIStyle.Custom;
            this.cmb_授权时长.SymbolSize = 24;
            this.cmb_授权时长.TabIndex = 16;
            this.cmb_授权时长.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.cmb_授权时长.Watermark = "";
            // 
            // chk_本机注册
            // 
            this.chk_本机注册.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chk_本机注册.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chk_本机注册.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.chk_本机注册.ForeColor = System.Drawing.Color.Red;
            this.chk_本机注册.Location = new System.Drawing.Point(890, 157);
            this.chk_本机注册.MinimumSize = new System.Drawing.Size(1, 1);
            this.chk_本机注册.Name = "chk_本机注册";
            this.chk_本机注册.Radius = 15;
            this.chk_本机注册.Size = new System.Drawing.Size(74, 31);
            this.chk_本机注册.TabIndex = 17;
            this.chk_本机注册.Text = "本机注册";
            this.chk_本机注册.CheckedChanged += new System.EventHandler(this.chk_本机注册_CheckedChanged);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(887, 0);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(0);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(80, 80);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 18;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Click += new System.EventHandler(this.pictureBox2_Click);
            // 
            // Frm_软件注册
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(967, 229);
            this.Controls.Add(this.tableLayoutPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Frm_软件注册";
            this.Text = "软件注册机";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);

    }

    #endregion
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.Label label4;
    private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
    private Sunny.UI.UIButton btn_用户验证;
    private Sunny.UI.UIButton uiButton2;
    private Sunny.UI.UIButton uiButton3;
    private Sunny.UI.UITextBox txt_用户验证码;
    private Sunny.UI.UITextBox txt_机器码;
    private Sunny.UI.UITextBox txt_注册码;
    private Sunny.UI.UIComboBox cmb_授权时长;
    private Sunny.UI.UICheckBox chk_本机注册;
    private System.Windows.Forms.PictureBox pictureBox2;
}

