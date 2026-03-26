
namespace LjdSampleWrapper
{
    partial class LScriptParamEdit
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
            this.mainSpilter = new System.Windows.Forms.SplitContainer();
            this.dataSpilter = new System.Windows.Forms.SplitContainer();
            ((System.ComponentModel.ISupportInitialize)(this.mainSpilter)).BeginInit();
            this.mainSpilter.Panel1.SuspendLayout();
            this.mainSpilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataSpilter)).BeginInit();
            this.dataSpilter.SuspendLayout();
            this.SuspendLayout();
            // 
            // mainSpilter
            // 
            this.mainSpilter.BackColor = System.Drawing.Color.White;
            this.mainSpilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainSpilter.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.mainSpilter.Location = new System.Drawing.Point(0, 0);
            this.mainSpilter.Name = "mainSpilter";
            // 
            // mainSpilter.Panel1
            // 
            this.mainSpilter.Panel1.Controls.Add(this.dataSpilter);
            this.mainSpilter.Size = new System.Drawing.Size(983, 616);
            this.mainSpilter.SplitterDistance = 400;
            this.mainSpilter.TabIndex = 0;
            // 
            // dataSpilter
            // 
            this.dataSpilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataSpilter.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.dataSpilter.Location = new System.Drawing.Point(0, 0);
            this.dataSpilter.Name = "dataSpilter";
            this.dataSpilter.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.dataSpilter.Size = new System.Drawing.Size(400, 616);
            this.dataSpilter.SplitterDistance = 280;
            this.dataSpilter.TabIndex = 0;
            // 
            // LScriptParamEdit
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.mainSpilter);
            this.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Name = "LScriptParamEdit";
            this.Size = new System.Drawing.Size(983, 616);
            this.mainSpilter.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.mainSpilter)).EndInit();
            this.mainSpilter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataSpilter)).EndInit();
            this.dataSpilter.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer mainSpilter;
        private System.Windows.Forms.SplitContainer dataSpilter;
    }
}
