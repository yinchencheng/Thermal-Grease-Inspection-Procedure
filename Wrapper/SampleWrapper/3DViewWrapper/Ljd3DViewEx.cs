using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Keyence.LjDev3dView;
using Keyence.LjDevCommon;

namespace LjdSampleWrapper
{
    public partial class Ljd3DViewEx : UserControl
    {
        public Ljd3DViewEx()
        {
            InitializeComponent();
            LJView3D = new Lj3DView();
            _3DViewHost.Child = LJView3D;
            CreateControl();
        }
        public void SetImageEx(LHeightImage heightImg,LGrayImage grayImg)
        {
            if(this.InvokeRequired)
            {
                this.Invoke(new Action<LHeightImage, LGrayImage>(SetImageEx),
                    new object[] { heightImg,grayImg});
                return;
            }
            if (!heightImg.IsEnable()) { LJView3D.ClearImage(); return; }
            bool isGrayEnable = grayImg.IsEnable() && grayImg.XSize == heightImg.XSize && grayImg.YSize == heightImg.YSize;
            if(isGrayEnable)
            {
                LJView3D.SetImage(heightImg, grayImg);
            }
            else
            {
                LJView3D.SetImage(heightImg);
            }
        }
        public void SetImageEx(LHeightImage[] heihgtImgs,LGrayImage[] grayImgs)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action<LHeightImage[], LGrayImage[]>(SetImageEx),
                    new object[] { heihgtImgs, grayImgs });
                return;
            }
            if (heihgtImgs == null || heihgtImgs.Length < 1) { LJView3D.ClearImage(); return; }
            bool isGrayEnable = grayImgs != null && grayImgs.Length == heihgtImgs.Length;
            if (isGrayEnable)
            {
                LJView3D.SetImage(heihgtImgs, grayImgs);
            }
            else
            {
                LJView3D.SetImage(heihgtImgs);
            }
        }
        public Lj3DView LJView3D { get; set; } = null;
    }
}
