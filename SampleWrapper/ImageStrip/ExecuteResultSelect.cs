using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using Keyence.LjDevCommon;
using LjDevExt;
using System.Drawing.Imaging;

namespace LjdSampleWrapper.LMonitor
{
    internal partial class ExecuteResultSelect : Panel
    {
        private AntdUI.Label lbl_ExtStr = new AntdUI.Label(){ Dock = DockStyle.Top,
            TextAlign = ContentAlignment.TopCenter,Height = 35,ForeColor = Color.White};
        private AntdUI.Label lbl_Title = new AntdUI.Label() { Dock = DockStyle.Bottom,
            TextAlign = ContentAlignment.BottomCenter,Height = 40,ForeColor = Color.White};
        private AntdUI.Label lbl_Judge = new AntdUI.Label() { Dock = DockStyle.Bottom, Text = "", Height = 6 };
        private PictureBox pbx_ImgThumb = new PictureBox() { Dock = DockStyle.Fill,
            SizeMode = PictureBoxSizeMode.Zoom,BackColor = Color.FromArgb(64,64,64)};
        public LjdExecuteResult ExecuteResult { get; set; } = null;
        private DateTime ExecuteTime => ExecuteResult == null ? new DateTime(0) : ExecuteResult.ExecuteDateTime;
        private int ExecuteIndex  => ExecuteResult == null ? -1 : ExecuteResult.Index;
        public bool IsJudgeOK => ExecuteResult == null ? false : ExecuteResult.IsJudgeOK;
        private string ExtString => ExecuteResult == null ? "" : ExecuteResult.ExternalString;
        private void Initialize(bool showTimeText,bool updateThumnail)
        {
            this.BackColor = UnSelectedColor;
            this.Padding = new Padding(2);
            lbl_Title.BackColor = UnSelectedColor;
            //pbx_ImgThumb.BackColor = UnSelectedColor;
            lbl_ExtStr.BackColor = UnSelectedColor;
            lbl_ExtStr.ForeColor = this.ForeColor;
            lbl_Title.ForeColor = this.ForeColor;
            string extStr = ExtString;
            string title = showTimeText ?
                string.Format("{0:D}[{1:s}]", ExecuteIndex, ExecuteTime.ToString("HH:mm:ss")):
                string.Format("No. {0:000}",ExecuteIndex);
            SizeF extSize = new SizeF(0, 0);
            SizeF titleSize = new SizeF(0, 0);
            int lblWidth = this.Width - this.Padding.Left - this.Padding.Right - lbl_Title.Padding.Left - lbl_Title.Padding.Right;
            using (Graphics tmpGrap = this.CreateGraphics())
            {
                extSize = tmpGrap.MeasureString(extStr, this.Font, lblWidth);
                titleSize = tmpGrap.MeasureString(title, this.Font, lblWidth);
            }
            lbl_ExtStr.Height = extSize.Height > 0 ? (int)Math.Ceiling(extSize.Height + 6) : 0;
            lbl_ExtStr.Text = extStr;
            lbl_Title.Height = titleSize.Height > 0 ? (int)Math.Ceiling(titleSize.Height + 6) : 0;
            lbl_Title.Text = title;
            this.Controls.Add(pbx_ImgThumb);
            this.Controls.Add(this.lbl_Title);
            this.Controls.Add(lbl_Judge);
            this.Controls.Add(lbl_ExtStr);
            lbl_Judge.BackColor = IsJudgeOK ? Color.LimeGreen : Color.Red;
            this.pbx_ImgThumb.Click += new EventHandler(this.ItemClick);
            this.lbl_Title.Click += new EventHandler(this.ItemClick);
            this.lbl_Judge.Click += new EventHandler(this.ItemClick);
            this.pbx_ImgThumb.DoubleClick += new EventHandler(this.ItemDoubleClick);
            this.lbl_Title.DoubleClick += new EventHandler(this.ItemDoubleClick);
            this.lbl_Judge.DoubleClick += new EventHandler(this.ItemDoubleClick);
            CreateControl();
            if(updateThumnail)
            {
                UpdateThumnail();
            }
        }
        private void UpdateThumnail()
        {
            BeginInvoke(new Action(() => {
                pbx_ImgThumb.Image?.Dispose();
                pbx_ImgThumb.Image = null;
            }));
            Task.Run(() =>{
                Bitmap tmpImg = null;
                LHeightImage[] HeightImages = ExecuteResult == null ? null : ExecuteResult.RawHeightImages;
                LGrayImage[] GrayImages = ExecuteResult == null ? null : ExecuteResult.RawGrayImages;
                if (HeightImages != null && HeightImages.Length > 0)
                {
                    bool isGrayValid = GrayImages != null && GrayImages.Length == HeightImages.Length;
                    if (HeightImages.Length == 1)
                    {
                        tmpImg = LjdevExt2dView.TryBlendThumbnail(HeightImages[0], isGrayValid ? GrayImages[0] : new LGrayImage(),
                            pbx_ImgThumb.Size, BlendWeight, Color.Black, out Bitmap thum, out Point dstLoc) ? thum : null;
                    }
                    else
                    {
                        tmpImg = new Bitmap(pbx_ImgThumb.Width, pbx_ImgThumb.Height, PixelFormat.Format32bppArgb);
                        using (Graphics tmpGrap = Graphics.FromImage(tmpImg))
                        {
                            tmpGrap.Clear(pbx_ImgThumb.BackColor);
                            Size eachThumSize = new Size(pbx_ImgThumb.Width / HeightImages.Length, pbx_ImgThumb.Height);
                            for (int i = 0; i < HeightImages.Length; i++)
                            {
                                if (LjdevExt2dView.TryBlendThumbnail(HeightImages[i], isGrayValid ? GrayImages[i] : new LGrayImage(),
                                eachThumSize, BlendWeight, Color.Black, out Bitmap thum, out Point dstLoc))
                                {
                                    tmpGrap.DrawImage(thum, new Point(dstLoc.X + eachThumSize.Width * i, dstLoc.Y));
                                    thum.Dispose();
                                    thum = null;
                                }
                            }
                        }
                    }
                }
                BeginInvoke(new Action(() => { pbx_ImgThumb.Image = tmpImg; }));
            });
        }
        public void UpdateThumnailImage()
        {
            if(pbx_ImgThumb.Image == null)
            {
                UpdateThumnail();
            }
        }
        public ExecuteResultSelect(LjdExecuteResult result,Size size,
            Color backColor,Color foreColor,bool updateThumnail,bool showTimeText)
        {
            Size = new Size(size.Width.Between(32, 512), size.Height.Between(32, 512));
            this.ForeColor = foreColor;
            ExecuteResult = result;
            UnSelectedColor = backColor;
            Initialize(showTimeText,updateThumnail);
        }
        private readonly Color UnSelectedColor = Color.Transparent;
        private Color SelectedColor => lbl_Judge.BackColor;
        public event EventHandler SelectedChanged;
        public event EventHandler ItemDoubleClicked;
        public bool Selected
        {
            get => this.BackColor == SelectedColor; 
            set
            {
                if(value != Selected)
                {
                    this.BackColor = value ? SelectedColor : UnSelectedColor;
                    SelectedChanged?.Invoke(this, null);
                }
            }
        }
        public int BoundSize
        {
            get => this.Padding.Left;
            set
            {
                if(value != BoundSize && value >= 0 && value * 4 < Math.Min(this.Width,this.Height))
                {
                    this.Padding = new Padding(value);
                }
            }
        }
        public float BlendWeight { get; set; } = 0.65f;
        private void ItemClick(object sender, EventArgs e)
        {
            this.Selected = true;
        }
        private void ItemDoubleClick(object sender, EventArgs e)
        {
            if(Selected)
            {
                ItemDoubleClicked?.Invoke(this, null);
            }
        }
        protected override void Dispose(bool disposing)
        {
            pbx_ImgThumb.Image?.Dispose();
            pbx_ImgThumb.Image = null;
            ExecuteResult = null;
            base.Dispose(disposing);
        }
    }
}
