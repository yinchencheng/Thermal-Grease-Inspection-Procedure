
namespace LjdSampleWrapper
{
    partial class ScriptEditForm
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
            this.windowBar1 = new AntdUI.WindowBar();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.flowDownBtns = new System.Windows.Forms.FlowLayoutPanel();
            this.btn_Cancel = new AntdUI.Button();
            this.btn_OK = new AntdUI.Button();
            this.btn_ExecuteScript = new AntdUI.Button();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.tbx_ScriptCode = new System.Windows.Forms.TextBox();
            this.tableLayoutPanel1.SuspendLayout();
            this.flowDownBtns.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.SuspendLayout();
            // 
            // windowBar1
            // 
            this.windowBar1.Dock = System.Windows.Forms.DockStyle.Top;
            this.windowBar1.Font = new System.Drawing.Font("微软雅黑", 12.5F);
            this.windowBar1.IsMax = false;
            this.windowBar1.Location = new System.Drawing.Point(0, 0);
            this.windowBar1.MaximizeBox = false;
            this.windowBar1.MinimizeBox = false;
            this.windowBar1.Name = "windowBar1";
            this.windowBar1.ShowIcon = false;
            this.windowBar1.Size = new System.Drawing.Size(1296, 23);
            this.windowBar1.TabIndex = 0;
            this.windowBar1.Text = " 脚本编辑";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.flowDownBtns, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.splitContainer1, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 23);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1296, 745);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // flowDownBtns
            // 
            this.flowDownBtns.Controls.Add(this.btn_Cancel);
            this.flowDownBtns.Controls.Add(this.btn_OK);
            this.flowDownBtns.Controls.Add(this.btn_ExecuteScript);
            this.flowDownBtns.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowDownBtns.Location = new System.Drawing.Point(3, 688);
            this.flowDownBtns.Name = "flowDownBtns";
            this.flowDownBtns.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.flowDownBtns.Size = new System.Drawing.Size(1290, 54);
            this.flowDownBtns.TabIndex = 3;
            // 
            // btn_Cancel
            // 
            this.btn_Cancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.btn_Cancel.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_Cancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(16)))), ((int)(((byte)(16)))));
            this.btn_Cancel.IconRatio = 1F;
            this.btn_Cancel.IconSvg = "RollbackOutlined";
            this.btn_Cancel.Location = new System.Drawing.Point(1161, 3);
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
            this.btn_OK.Location = new System.Drawing.Point(1029, 3);
            this.btn_OK.Name = "btn_OK";
            this.btn_OK.Size = new System.Drawing.Size(126, 47);
            this.btn_OK.TabIndex = 2;
            this.btn_OK.Text = "确定";
            this.btn_OK.Type = AntdUI.TTypeMini.Primary;
            this.btn_OK.Click += new System.EventHandler(this.btn_OK_Click);
            // 
            // btn_ExecuteScript
            // 
            this.btn_ExecuteScript.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_ExecuteScript.IconRatio = 1F;
            this.btn_ExecuteScript.IconSvg = "PlayCircleOutlined";
            this.btn_ExecuteScript.Location = new System.Drawing.Point(897, 3);
            this.btn_ExecuteScript.Name = "btn_ExecuteScript";
            this.btn_ExecuteScript.Size = new System.Drawing.Size(126, 47);
            this.btn_ExecuteScript.TabIndex = 4;
            this.btn_ExecuteScript.Text = "脚本测试";
            this.btn_ExecuteScript.Type = AntdUI.TTypeMini.Success;
            this.btn_ExecuteScript.Click += new System.EventHandler(this.btn_ExecuteScript_Click);
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(3, 3);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.tbx_ScriptCode);
            this.splitContainer1.Size = new System.Drawing.Size(1290, 679);
            this.splitContainer1.SplitterDistance = 501;
            this.splitContainer1.TabIndex = 4;
            // 
            // tbx_ScriptCode
            // 
            this.tbx_ScriptCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbx_ScriptCode.Location = new System.Drawing.Point(0, 0);
            this.tbx_ScriptCode.Multiline = true;
            this.tbx_ScriptCode.Name = "tbx_ScriptCode";
            this.tbx_ScriptCode.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.tbx_ScriptCode.Size = new System.Drawing.Size(501, 679);
            this.tbx_ScriptCode.TabIndex = 0;
            // 
            // ScriptEditForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1296, 768);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.windowBar1);
            this.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ScriptEditForm";
            this.ShowIcon = false;
            this.Text = " 脚本编辑窗口";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.flowDownBtns.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.WindowBar windowBar1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.FlowLayoutPanel flowDownBtns;
        private AntdUI.Button btn_Cancel;
        private AntdUI.Button btn_OK;
        private AntdUI.Button btn_ExecuteScript;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.TextBox tbx_ScriptCode;
    }
}