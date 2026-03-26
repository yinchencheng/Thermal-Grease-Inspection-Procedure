
namespace LjdSampleWrapper
{
    partial class LjdMeasureParamterEditForm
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
            this.mainSpilter = new System.Windows.Forms.SplitContainer();
            ((System.ComponentModel.ISupportInitialize)(this.mainSpilter)).BeginInit();
            this.mainSpilter.SuspendLayout();
            this.SuspendLayout();
            // 
            // windowBar1
            // 
            this.windowBar1.Dock = System.Windows.Forms.DockStyle.Top;
            this.windowBar1.IsMax = false;
            this.windowBar1.Location = new System.Drawing.Point(0, 0);
            this.windowBar1.Name = "windowBar1";
            this.windowBar1.ShowIcon = false;
            this.windowBar1.Size = new System.Drawing.Size(1280, 23);
            this.windowBar1.TabIndex = 0;
            this.windowBar1.Text = " 工具参数编辑";
            // 
            // mainSpilter
            // 
            this.mainSpilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainSpilter.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.mainSpilter.Location = new System.Drawing.Point(0, 23);
            this.mainSpilter.Name = "mainSpilter";
            this.mainSpilter.Panel1MinSize = 450;
            this.mainSpilter.Size = new System.Drawing.Size(1280, 697);
            this.mainSpilter.SplitterDistance = 450;
            this.mainSpilter.TabIndex = 1;
            // 
            // LjdMeasureParamterEditForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.mainSpilter);
            this.Controls.Add(this.windowBar1);
            this.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Name = "LjdMeasureParamterEditForm";
            this.Text = "LjdMeasureParamterEditForm";
            ((System.ComponentModel.ISupportInitialize)(this.mainSpilter)).EndInit();
            this.mainSpilter.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.WindowBar windowBar1;
        private System.Windows.Forms.SplitContainer mainSpilter;
    }
}