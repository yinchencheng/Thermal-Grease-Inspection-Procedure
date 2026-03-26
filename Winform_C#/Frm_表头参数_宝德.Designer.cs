namespace 昆山曼赫电子科技
{
    partial class Frm_表头参数_宝德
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
            this.mWork_Order = new System.Windows.Forms.TextBox();
            this.label22 = new System.Windows.Forms.Label();
            this.mOperator = new System.Windows.Forms.TextBox();
            this.label21 = new System.Windows.Forms.Label();
            this.mStation = new System.Windows.Forms.TextBox();
            this.label20 = new System.Windows.Forms.Label();
            this.mAssy_PN = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.PN_Ctl_String = new System.Windows.Forms.Label();
            this.mCtl_Str_Offset = new System.Windows.Forms.TextBox();
            this.Ctl_Str_Offset = new System.Windows.Forms.Label();
            this.mCtl_Str_Length = new System.Windows.Forms.TextBox();
            this.Ctl_Str_Length = new System.Windows.Forms.Label();
            this.mPN_Ctl_String = new System.Windows.Forms.TextBox();
            this.SN_Length = new System.Windows.Forms.Label();
            this.mSN_Length = new System.Windows.Forms.TextBox();
            this.Verify_Serial_No = new System.Windows.Forms.CheckBox();
            this.mOnline = new System.Windows.Forms.CheckBox();
            this.button2 = new System.Windows.Forms.Button();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // mWork_Order
            // 
            this.mWork_Order.Location = new System.Drawing.Point(231, 39);
            this.mWork_Order.Name = "mWork_Order";
            this.mWork_Order.Size = new System.Drawing.Size(259, 21);
            this.mWork_Order.TabIndex = 114;
            this.mWork_Order.Text = "1000";
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(93, 42);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(107, 12);
            this.label22.TabIndex = 113;
            this.label22.Text = "工单号 Work_Order";
            // 
            // mOperator
            // 
            this.mOperator.Location = new System.Drawing.Point(232, 12);
            this.mOperator.Name = "mOperator";
            this.mOperator.Size = new System.Drawing.Size(259, 21);
            this.mOperator.TabIndex = 112;
            this.mOperator.Text = "1000";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(93, 15);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(95, 12);
            this.label21.TabIndex = 111;
            this.label21.Text = "操作员 Operator";
            // 
            // mStation
            // 
            this.mStation.Location = new System.Drawing.Point(232, 34);
            this.mStation.Name = "mStation";
            this.mStation.Size = new System.Drawing.Size(259, 21);
            this.mStation.TabIndex = 110;
            this.mStation.Text = "1000";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(78, 12);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(101, 12);
            this.label20.TabIndex = 109;
            this.label20.Text = "组件料号 Assy_PN";
            // 
            // mAssy_PN
            // 
            this.mAssy_PN.Location = new System.Drawing.Point(231, 3);
            this.mAssy_PN.Name = "mAssy_PN";
            this.mAssy_PN.Size = new System.Drawing.Size(259, 21);
            this.mAssy_PN.TabIndex = 108;
            this.mAssy_PN.Text = "1000";
            this.mAssy_PN.TextChanged += new System.EventHandler(this.mAssy_PN_TextChanged);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(261, 430);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(118, 37);
            this.button1.TabIndex = 105;
            this.button1.Text = "保存参数 Save";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(42, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(137, 12);
            this.label1.TabIndex = 119;
            this.label1.Text = "测试站电脑名称 Station";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // PN_Ctl_String
            // 
            this.PN_Ctl_String.AutoSize = true;
            this.PN_Ctl_String.Location = new System.Drawing.Point(42, 92);
            this.PN_Ctl_String.Name = "PN_Ctl_String";
            this.PN_Ctl_String.Size = new System.Drawing.Size(173, 12);
            this.PN_Ctl_String.TabIndex = 127;
            this.PN_Ctl_String.Text = "二维码管控内容 PN_Ctl_String";
            // 
            // mCtl_Str_Offset
            // 
            this.mCtl_Str_Offset.Enabled = false;
            this.mCtl_Str_Offset.Location = new System.Drawing.Point(232, 146);
            this.mCtl_Str_Offset.Name = "mCtl_Str_Offset";
            this.mCtl_Str_Offset.Size = new System.Drawing.Size(259, 21);
            this.mCtl_Str_Offset.TabIndex = 126;
            this.mCtl_Str_Offset.Text = "1000";
            // 
            // Ctl_Str_Offset
            // 
            this.Ctl_Str_Offset.AutoSize = true;
            this.Ctl_Str_Offset.Location = new System.Drawing.Point(50, 149);
            this.Ctl_Str_Offset.Name = "Ctl_Str_Offset";
            this.Ctl_Str_Offset.Size = new System.Drawing.Size(167, 12);
            this.Ctl_Str_Offset.TabIndex = 125;
            this.Ctl_Str_Offset.Text = "二维码偏移量 Ctl_Str_Offset";
            // 
            // mCtl_Str_Length
            // 
            this.mCtl_Str_Length.Enabled = false;
            this.mCtl_Str_Length.Location = new System.Drawing.Point(233, 119);
            this.mCtl_Str_Length.Name = "mCtl_Str_Length";
            this.mCtl_Str_Length.Size = new System.Drawing.Size(259, 21);
            this.mCtl_Str_Length.TabIndex = 124;
            this.mCtl_Str_Length.Text = "1000";
            // 
            // Ctl_Str_Length
            // 
            this.Ctl_Str_Length.AutoSize = true;
            this.Ctl_Str_Length.Location = new System.Drawing.Point(14, 122);
            this.Ctl_Str_Length.Name = "Ctl_Str_Length";
            this.Ctl_Str_Length.Size = new System.Drawing.Size(203, 12);
            this.Ctl_Str_Length.TabIndex = 123;
            this.Ctl_Str_Length.Text = "二维码管控内容长度 Ctl_Str_Length";
            // 
            // mPN_Ctl_String
            // 
            this.mPN_Ctl_String.Enabled = false;
            this.mPN_Ctl_String.Location = new System.Drawing.Point(233, 89);
            this.mPN_Ctl_String.Name = "mPN_Ctl_String";
            this.mPN_Ctl_String.Size = new System.Drawing.Size(259, 21);
            this.mPN_Ctl_String.TabIndex = 122;
            this.mPN_Ctl_String.Text = "1000";
            // 
            // SN_Length
            // 
            this.SN_Length.AutoSize = true;
            this.SN_Length.Location = new System.Drawing.Point(66, 67);
            this.SN_Length.Name = "SN_Length";
            this.SN_Length.Size = new System.Drawing.Size(125, 12);
            this.SN_Length.TabIndex = 121;
            this.SN_Length.Text = "二维码总长 SN_Length";
            // 
            // mSN_Length
            // 
            this.mSN_Length.Enabled = false;
            this.mSN_Length.Location = new System.Drawing.Point(232, 58);
            this.mSN_Length.Name = "mSN_Length";
            this.mSN_Length.Size = new System.Drawing.Size(259, 21);
            this.mSN_Length.TabIndex = 120;
            this.mSN_Length.Text = "1000";
            // 
            // Verify_Serial_No
            // 
            this.Verify_Serial_No.AutoSize = true;
            this.Verify_Serial_No.Enabled = false;
            this.Verify_Serial_No.Location = new System.Drawing.Point(53, 186);
            this.Verify_Serial_No.Name = "Verify_Serial_No";
            this.Verify_Serial_No.Size = new System.Drawing.Size(108, 16);
            this.Verify_Serial_No.TabIndex = 128;
            this.Verify_Serial_No.Text = "是否校验二维码";
            this.Verify_Serial_No.UseVisualStyleBackColor = true;
            // 
            // mOnline
            // 
            this.mOnline.AutoSize = true;
            this.mOnline.Location = new System.Drawing.Point(233, 186);
            this.mOnline.Name = "mOnline";
            this.mOnline.Size = new System.Drawing.Size(102, 16);
            this.mOnline.TabIndex = 129;
            this.mOnline.Text = "Interlock启用";
            this.mOnline.UseVisualStyleBackColor = true;
            this.mOnline.CheckedChanged += new System.EventHandler(this.mOnline_CheckedChanged);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(91, 430);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(118, 37);
            this.button2.TabIndex = 130;
            this.button2.Text = "读取参数Read";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // textBox5
            // 
            this.textBox5.Location = new System.Drawing.Point(169, 208);
            this.textBox5.Name = "textBox5";
            this.textBox5.Size = new System.Drawing.Size(323, 21);
            this.textBox5.TabIndex = 132;
            this.textBox5.Text = "C:/Aavid_Test/Parameters/CCD";
            this.textBox5.TextChanged += new System.EventHandler(this.textBox5_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(66, 211);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(95, 12);
            this.label2.TabIndex = 131;
            this.label2.Text = "CCD管控参数路径";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(169, 235);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(323, 21);
            this.textBox1.TabIndex = 134;
            this.textBox1.Text = "C:\\Aavid_Test\\Test_Programs\\Interlock.txt";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(18, 238);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(143, 12);
            this.label3.TabIndex = 133;
            this.label3.Text = "Interlock交互锁路径文件";
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(167, 262);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(323, 21);
            this.textBox2.TabIndex = 136;
            this.textBox2.Text = "C:\\Aavid_Test\\Test_Programs\\Series_CRC.txt";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(24, 265);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(137, 12);
            this.label4.TabIndex = 135;
            this.label4.Text = "Series_CRC参数路径文件";
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(167, 289);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(323, 21);
            this.textBox3.TabIndex = 138;
            this.textBox3.Text = "D:\\Reslut";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(66, 292);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(95, 12);
            this.label5.TabIndex = 137;
            this.label5.Text = "Mes CSV交互路径";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.SN_Length);
            this.panel1.Controls.Add(this.textBox3);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.mSN_Length);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.mPN_Ctl_String);
            this.panel1.Controls.Add(this.textBox2);
            this.panel1.Controls.Add(this.Ctl_Str_Length);
            this.panel1.Controls.Add(this.mStation);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label20);
            this.panel1.Controls.Add(this.mCtl_Str_Length);
            this.panel1.Controls.Add(this.mAssy_PN);
            this.panel1.Controls.Add(this.textBox1);
            this.panel1.Controls.Add(this.Ctl_Str_Offset);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.mCtl_Str_Offset);
            this.panel1.Controls.Add(this.textBox5);
            this.panel1.Controls.Add(this.PN_Ctl_String);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.Verify_Serial_No);
            this.panel1.Controls.Add(this.mOnline);
            this.panel1.Location = new System.Drawing.Point(2, 107);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(498, 317);
            this.panel1.TabIndex = 139;
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(232, 66);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(258, 21);
            this.textBox4.TabIndex = 140;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(93, 66);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(47, 12);
            this.label6.TabIndex = 141;
            this.label6.Text = "样品SN ";
            // 
            // Frm_表头参数_宝德
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(500, 470);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.textBox4);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.mWork_Order);
            this.Controls.Add(this.label22);
            this.Controls.Add(this.mOperator);
            this.Controls.Add(this.label21);
            this.Controls.Add(this.button1);
            this.Name = "Frm_表头参数_宝德";
            this.Text = "表头设置 Header Settings";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.检测参数设置_FormClosed);
            this.Load += new System.EventHandler(this.检测参数设置_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox mWork_Order;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.TextBox mOperator;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.TextBox mStation;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.TextBox mAssy_PN;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label PN_Ctl_String;
        private System.Windows.Forms.TextBox mCtl_Str_Offset;
        private System.Windows.Forms.Label Ctl_Str_Offset;
        private System.Windows.Forms.TextBox mCtl_Str_Length;
        private System.Windows.Forms.Label Ctl_Str_Length;
        private System.Windows.Forms.TextBox mPN_Ctl_String;
        private System.Windows.Forms.Label SN_Length;
        private System.Windows.Forms.TextBox mSN_Length;
        private System.Windows.Forms.CheckBox Verify_Serial_No;
        private System.Windows.Forms.CheckBox mOnline;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TextBox textBox5;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.Label label6;
    }
}