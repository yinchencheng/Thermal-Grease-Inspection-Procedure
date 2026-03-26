
namespace LjdSampleWrapper
{
    partial class LParameterEdit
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
            this._mainTable = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_ParaTitle = new System.Windows.Forms.Label();
            this._mainTable.SuspendLayout();
            this.SuspendLayout();
            // 
            // _mainTable
            // 
            this._mainTable.ColumnCount = 2;
            this._mainTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 200F));
            this._mainTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._mainTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this._mainTable.Controls.Add(this.lbl_ParaTitle, 0, 0);
            this._mainTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this._mainTable.Location = new System.Drawing.Point(0, 0);
            this._mainTable.Name = "_mainTable";
            this._mainTable.RowCount = 1;
            this._mainTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._mainTable.Size = new System.Drawing.Size(485, 50);
            this._mainTable.TabIndex = 0;
            // 
            // lbl_ParaTitle
            // 
            this.lbl_ParaTitle.AutoSize = true;
            this.lbl_ParaTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_ParaTitle.Location = new System.Drawing.Point(3, 0);
            this.lbl_ParaTitle.Name = "lbl_ParaTitle";
            this.lbl_ParaTitle.Size = new System.Drawing.Size(194, 50);
            this.lbl_ParaTitle.TabIndex = 0;
            this.lbl_ParaTitle.Text = "Title";
            this.lbl_ParaTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LParameterEdit
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this._mainTable);
            this.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Name = "LParameterEdit";
            this.Size = new System.Drawing.Size(485, 50);
            this._mainTable.ResumeLayout(false);
            this._mainTable.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel _mainTable;
        private System.Windows.Forms.Label lbl_ParaTitle;
    }
}
