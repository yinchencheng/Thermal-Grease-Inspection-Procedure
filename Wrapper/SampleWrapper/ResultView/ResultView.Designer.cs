
namespace LjdSampleWrapper
{
    partial class ResultView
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
            ((System.ComponentModel.ISupportInitialize)(this.mainSpilter)).BeginInit();
            this.mainSpilter.SuspendLayout();
            this.SuspendLayout();
            // 
            // mainSpilter
            // 
            this.mainSpilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainSpilter.Location = new System.Drawing.Point(0, 0);
            this.mainSpilter.Name = "mainSpilter";
            this.mainSpilter.Size = new System.Drawing.Size(826, 498);
            this.mainSpilter.SplitterDistance = 275;
            this.mainSpilter.TabIndex = 0;
            // 
            // ResultView
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.mainSpilter);
            this.Name = "ResultView";
            this.Size = new System.Drawing.Size(826, 498);
            ((System.ComponentModel.ISupportInitialize)(this.mainSpilter)).EndInit();
            this.mainSpilter.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer mainSpilter;
    }
}
