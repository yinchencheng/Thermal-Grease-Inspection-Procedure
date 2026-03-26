
namespace LjdSampleWrapper
{
    partial class Ljd3DViewEx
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
            this._3DViewHost = new System.Windows.Forms.Integration.ElementHost();
            this.SuspendLayout();
            // 
            // _3DViewHost
            // 
            this._3DViewHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this._3DViewHost.Location = new System.Drawing.Point(0, 0);
            this._3DViewHost.Name = "_3DViewHost";
            this._3DViewHost.Size = new System.Drawing.Size(595, 565);
            this._3DViewHost.TabIndex = 0;
            this._3DViewHost.Text = "elementHost1";
            this._3DViewHost.Child = null;
            // 
            // Ljd3DViewEx
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this._3DViewHost);
            this.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Name = "Ljd3DViewEx";
            this.Size = new System.Drawing.Size(595, 565);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Integration.ElementHost _3DViewHost;
    }
}
