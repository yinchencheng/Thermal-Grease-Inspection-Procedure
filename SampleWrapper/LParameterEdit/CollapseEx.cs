using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AntdUI;

namespace LjdSampleWrapper
{
    internal class CollapseEx : Collapse
    {
        public CollapseEx():base()
        {
            base.Layout += CollapseEx_Layout;
        }
        /// <summary>
        /// 展开或折叠时，自动扩展控件尺寸
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CollapseEx_Layout(object sender, System.Windows.Forms.LayoutEventArgs e)
        {
            FitControlHegiht();
        }
        public void FitControlHegiht()
        {
            int expandSize = 0;
            int contentPaddind = 2 * base.ContentPadding.Height;
            int itemCount = base.Items.Count;
            foreach (CollapseItem item in base.Items)
            {
                if (item.Expand)
                {
                    expandSize += item.Height + contentPaddind;
                }
            }
            int eachItemHeight = (int)Math.Ceiling(base.CreateGraphics().MeasureString("Text", base.Font).Height)
                + base.HeaderPadding.Height * 2;
            base.Height = eachItemHeight * itemCount + base.Gap * (itemCount > 1 ? itemCount - 1 : 0) + expandSize + 10;
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // CollapseEx
            // 
            this.Click += new System.EventHandler(this.CollapseEx_Click);
            this.ResumeLayout(false);

        }

        private void CollapseEx_Click(object sender, EventArgs e)
        {

        }
    }
}
