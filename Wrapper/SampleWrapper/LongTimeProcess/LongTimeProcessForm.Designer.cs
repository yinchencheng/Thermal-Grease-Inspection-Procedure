
namespace LjdSampleWrapper
{
    partial class LongTimeProcessForm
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
            this._winTitle = new AntdUI.WindowBar();
            this._ProcSteps = new AntdUI.Steps();
            this._tableResults = new System.Windows.Forms.TableLayoutPanel();
            this._lbl_Status = new AntdUI.Label();
            this._iconInfo = new AntdUI.Icon.IconInfo();
            this._lbl_ErrorDescription = new AntdUI.Label();
            this._tbx_ErrorDetails = new System.Windows.Forms.TextBox();
            this._btn_OK = new AntdUI.Button();
            this._panelContents = new System.Windows.Forms.Panel();
            this._tableResults.SuspendLayout();
            this._panelContents.SuspendLayout();
            this.SuspendLayout();
            // 
            // _winTitle
            // 
            this._winTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this._winTitle.Loading = true;
            this._winTitle.Location = new System.Drawing.Point(20, 10);
            this._winTitle.MaximizeBox = false;
            this._winTitle.MinimizeBox = false;
            this._winTitle.Name = "_winTitle";
            this._winTitle.ShowIcon = false;
            this._winTitle.Size = new System.Drawing.Size(1240, 38);
            this._winTitle.TabIndex = 0;
            this._winTitle.Text = "操作名称";
            // 
            // _ProcSteps
            // 
            this._ProcSteps.Dock = System.Windows.Forms.DockStyle.Fill;
            this._ProcSteps.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold);
            this._ProcSteps.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            this._ProcSteps.Location = new System.Drawing.Point(5, 186);
            this._ProcSteps.Margin = new System.Windows.Forms.Padding(5, 3, 3, 3);
            this._ProcSteps.Name = "_ProcSteps";
            this._ProcSteps.Size = new System.Drawing.Size(1232, 119);
            this._ProcSteps.Status = AntdUI.TStepState.Wait;
            this._ProcSteps.TabIndex = 1;
            this._ProcSteps.Text = "steps1";
            // 
            // _tableResults
            // 
            this._tableResults.ColumnCount = 1;
            this._tableResults.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tableResults.Controls.Add(this._lbl_Status, 0, 1);
            this._tableResults.Controls.Add(this._iconInfo, 0, 0);
            this._tableResults.Controls.Add(this._lbl_ErrorDescription, 0, 2);
            this._tableResults.Controls.Add(this._tbx_ErrorDetails, 0, 4);
            this._tableResults.Controls.Add(this._ProcSteps, 0, 3);
            this._tableResults.Controls.Add(this._btn_OK, 0, 5);
            this._tableResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tableResults.Location = new System.Drawing.Point(0, 0);
            this._tableResults.Name = "_tableResults";
            this._tableResults.Padding = new System.Windows.Forms.Padding(0, 10, 0, 10);
            this._tableResults.RowCount = 6;
            this._tableResults.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 88F));
            this._tableResults.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this._tableResults.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 39F));
            this._tableResults.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 125F));
            this._tableResults.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tableResults.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 77F));
            this._tableResults.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this._tableResults.Size = new System.Drawing.Size(1240, 662);
            this._tableResults.TabIndex = 2;
            // 
            // _lbl_Status
            // 
            this._lbl_Status.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this._lbl_Status.Font = new System.Drawing.Font("微软雅黑", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this._lbl_Status.Location = new System.Drawing.Point(3, 103);
            this._lbl_Status.Margin = new System.Windows.Forms.Padding(3, 5, 3, 3);
            this._lbl_Status.Name = "_lbl_Status";
            this._lbl_Status.Size = new System.Drawing.Size(1234, 38);
            this._lbl_Status.TabIndex = 2;
            this._lbl_Status.Text = "动作标题";
            this._lbl_Status.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // _iconInfo
            // 
            this._tableResults.SetColumnSpan(this._iconInfo, 2);
            this._iconInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this._iconInfo.Location = new System.Drawing.Point(3, 13);
            this._iconInfo.Name = "_iconInfo";
            this._iconInfo.Size = new System.Drawing.Size(1234, 82);
            this._iconInfo.TabIndex = 0;
            this._iconInfo.Text = "iconInfo1";
            // 
            // _lbl_ErrorDescription
            // 
            this._lbl_ErrorDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lbl_ErrorDescription.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this._lbl_ErrorDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(160)))));
            this._lbl_ErrorDescription.Location = new System.Drawing.Point(3, 147);
            this._lbl_ErrorDescription.Name = "_lbl_ErrorDescription";
            this._lbl_ErrorDescription.Size = new System.Drawing.Size(1234, 33);
            this._lbl_ErrorDescription.TabIndex = 4;
            this._lbl_ErrorDescription.Text = "动作内容";
            this._lbl_ErrorDescription.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // _tbx_ErrorDetails
            // 
            this._tbx_ErrorDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tbx_ErrorDetails.Location = new System.Drawing.Point(3, 311);
            this._tbx_ErrorDetails.Multiline = true;
            this._tbx_ErrorDetails.Name = "_tbx_ErrorDetails";
            this._tbx_ErrorDetails.ReadOnly = true;
            this._tbx_ErrorDetails.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this._tbx_ErrorDetails.Size = new System.Drawing.Size(1234, 261);
            this._tbx_ErrorDetails.TabIndex = 5;
            this._tbx_ErrorDetails.Text = "错误详情";
            this._tbx_ErrorDetails.Visible = false;
            // 
            // _btn_OK
            // 
            this._btn_OK.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this._btn_OK.Enabled = false;
            this._btn_OK.Location = new System.Drawing.Point(550, 578);
            this._btn_OK.Name = "_btn_OK";
            this._btn_OK.Size = new System.Drawing.Size(140, 52);
            this._btn_OK.TabIndex = 3;
            this._btn_OK.Text = "确定";
            this._btn_OK.Type = AntdUI.TTypeMini.Primary;
            this._btn_OK.Click += new System.EventHandler(this._btn_OK_Click);
            // 
            // _panelContents
            // 
            this._panelContents.Controls.Add(this._tableResults);
            this._panelContents.Dock = System.Windows.Forms.DockStyle.Fill;
            this._panelContents.Location = new System.Drawing.Point(20, 48);
            this._panelContents.Name = "_panelContents";
            this._panelContents.Size = new System.Drawing.Size(1240, 662);
            this._panelContents.TabIndex = 3;
            // 
            // LongTimeProcessForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this._panelContents);
            this.Controls.Add(this._winTitle);
            this.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Name = "LongTimeProcessForm";
            this.Padding = new System.Windows.Forms.Padding(20, 10, 20, 10);
            this.Resizable = false;
            this.ShowIcon = false;
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "LJD检测程序动态编译";
            this.TopMost = true;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this._tableResults.ResumeLayout(false);
            this._tableResults.PerformLayout();
            this._panelContents.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.WindowBar _winTitle;
        private AntdUI.Steps _ProcSteps;
        private System.Windows.Forms.TableLayoutPanel _tableResults;
        private AntdUI.Icon.IconInfo _iconInfo;
        private AntdUI.Label _lbl_Status;
        private AntdUI.Button _btn_OK;
        private AntdUI.Label _lbl_ErrorDescription;
        private System.Windows.Forms.TextBox _tbx_ErrorDetails;
        private System.Windows.Forms.Panel _panelContents;
    }
}