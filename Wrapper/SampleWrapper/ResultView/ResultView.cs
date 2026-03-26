using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LjDevExt;
using Keyence.LjDevCommon;
using Keyence.LjDevMeasure;

namespace LjdSampleWrapper
{
    internal partial class ResultView : UserControl
    {
        public ResultView()
        {
            InitializeComponent();
            mainSpilter.Panel1.Controls.Add(otv);
            mainSpilter.Panel2.Controls.Add(view2D);
            otv.SelectedObjectChanged += Otv_SelectedObjectChanged;
        }
        private void Otv_SelectedObjectChanged(ObjectTreeView sender)
        {
            Object selectedObj = sender.SelectedObject;
            if(selectedObj != null)
            {
                view2D.ClearVisualObject();
                view2D.AddVisualObject(selectedObj, Color.White);
            }
        }

        private ObjectTreeView otv = new ObjectTreeView() { Checkable = false,Dock = DockStyle.Fill };
        private LjdevExt2dView view2D = new LjdevExt2dView() { Dock = DockStyle.Fill };
        public void SetImage(LHeightImage heightImg,LGrayImage grayImg)
        {
            view2D.SetImage(heightImg, grayImg);
            view2D.ColorRangeFitCommand();
        }
        public void ClearImage()
        {
            view2D.ClearImage();
        }
        public void SetToolInfo(IList<ILToolInfo> toolInfos)
        {
            otv.SetToolInfo(toolInfos);
        }
    }
}
