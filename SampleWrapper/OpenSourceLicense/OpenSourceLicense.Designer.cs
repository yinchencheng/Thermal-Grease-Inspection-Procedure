
namespace LjdSampleWrapper
{
    partial class OpenSourceLicense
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
            this._formHeader = new AntdUI.WindowBar();
            this.mainTable = new System.Windows.Forms.TableLayoutPanel();
            this._menuLibrarys = new AntdUI.Menu();
            this.tbx_LicenseText = new System.Windows.Forms.TextBox();
            this.mainTable.SuspendLayout();
            this.SuspendLayout();
            // 
            // _formHeader
            // 
            this._formHeader.BackColor = System.Drawing.Color.Black;
            this._formHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this._formHeader.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this._formHeader.IsMax = false;
            this._formHeader.Location = new System.Drawing.Point(0, 0);
            this._formHeader.MaximizeBox = false;
            this._formHeader.MinimizeBox = false;
            this._formHeader.Mode = AntdUI.TAMode.Dark;
            this._formHeader.Name = "_formHeader";
            this._formHeader.ShowIcon = false;
            this._formHeader.Size = new System.Drawing.Size(1024, 40);
            this._formHeader.TabIndex = 0;
            this._formHeader.Text = " 开源许可证";
            // 
            // mainTable
            // 
            this.mainTable.ColumnCount = 2;
            this.mainTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 350F));
            this.mainTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainTable.Controls.Add(this._menuLibrarys, 0, 0);
            this.mainTable.Controls.Add(this.tbx_LicenseText, 1, 0);
            this.mainTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainTable.Location = new System.Drawing.Point(0, 40);
            this.mainTable.Name = "mainTable";
            this.mainTable.RowCount = 1;
            this.mainTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainTable.Size = new System.Drawing.Size(1024, 728);
            this.mainTable.TabIndex = 1;
            // 
            // _menuLibrarys
            // 
            this._menuLibrarys.Dock = System.Windows.Forms.DockStyle.Fill;
            this._menuLibrarys.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this._menuLibrarys.Location = new System.Drawing.Point(3, 3);
            this._menuLibrarys.Name = "_menuLibrarys";
            this._menuLibrarys.Size = new System.Drawing.Size(344, 722);
            this._menuLibrarys.TabIndex = 0;
            this._menuLibrarys.Text = "menu1";
            this._menuLibrarys.SelectChanged += new AntdUI.SelectEventHandler(this._menuLibrarys_SelectChanged);
            // 
            // tbx_LicenseText
            // 
            this.tbx_LicenseText.BackColor = System.Drawing.Color.Black;
            this.tbx_LicenseText.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbx_LicenseText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbx_LicenseText.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.tbx_LicenseText.ForeColor = System.Drawing.Color.White;
            this.tbx_LicenseText.Location = new System.Drawing.Point(353, 3);
            this.tbx_LicenseText.Multiline = true;
            this.tbx_LicenseText.Name = "tbx_LicenseText";
            this.tbx_LicenseText.ReadOnly = true;
            this.tbx_LicenseText.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.tbx_LicenseText.Size = new System.Drawing.Size(668, 722);
            this.tbx_LicenseText.TabIndex = 1;
            // 
            // OpenSourceLicense
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(1024, 768);
            this.Controls.Add(this.mainTable);
            this.Controls.Add(this._formHeader);
            this.Dark = true;
            this.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ForeColor = System.Drawing.Color.White;
            this.Mode = AntdUI.TAMode.Dark;
            this.Name = "OpenSourceLicense";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "开源许可证";
            this.Shown += new System.EventHandler(this.OpenSourceLicense_Shown);
            this.mainTable.ResumeLayout(false);
            this.mainTable.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.WindowBar _formHeader;
        private System.Windows.Forms.TableLayoutPanel mainTable;
        private AntdUI.Menu _menuLibrarys;
        private System.Windows.Forms.TextBox tbx_LicenseText;
    }
}