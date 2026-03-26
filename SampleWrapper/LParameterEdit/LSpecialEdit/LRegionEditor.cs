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
using Keyence.LjDevMeasure;

namespace LjdSampleWrapper
{
    internal partial class LRegionEditor : UserControl
    {
        internal LRegionEditor(LRegionEdit regionEdit)
        {
            InitializeComponent();
            RegionEdit = regionEdit;
            lbl_ParaTitle.Text = RegionEdit.ValueTitle;
            SetRegionTypeList();
        }
        private readonly LRegionEdit RegionEdit = null;
        public Action<ILRegion[], int, Action<ILRegion[], int>> RegionModifyFunc;
        public Func<RectangleF> GetViewBoundFunc;
        private void SetRegionTypeList()
        {
            LRegionTypeEx[] supportTypes = RegionEdit.SupportTypes;
            if (supportTypes == null || supportTypes.Length < 2)
            {
                selectRegionType.Visible = false;
                return;
            }
            selectRegionType.Items.Clear();
            for(int i = 0;i < supportTypes.Length; i++)
            {
                selectRegionType.Items.Add(supportTypes[i]);
            }
            selectRegionType.SelectedValue = LRegionEdit.GetRegionType(RegionEdit.Value);
        }
        /// <summary>
        /// 用于区域编辑回调
        /// 当编号等于0时且区域数为1、类型与当前类型一致时，进行区域更新
        /// </summary>
        private void RegionValueChanged(ILRegion[] regions, int regionIdx)
        {
            if (regionIdx == 0 && regions != null && regions.Length == 1 
                && regions[0] != null && regions[0].GetType() == RegionEdit.Value.GetType())
            {
                RegionEdit.Value = regions[0];
            }
        }
        private void btn_Edit_Click(object sender, EventArgs e)
        {
            if (RegionModifyFunc == null) { return; }
            ILRegion curRegion = RegionEdit.Value;
            if(!LRegionEdit.IsRegionEnable(curRegion))
            {
                curRegion = LRegionEdit.CreateRegion(GetViewBoundFunc == null ? new RectangleF(5, 5, 5, 5) : GetViewBoundFunc(),
                    LRegionEdit.GetRegionType(curRegion));
            }
            RegionModifyFunc.Invoke(new ILRegion[] { curRegion }, 0, RegionValueChanged);
        }
        private void selectRegionType_SelectedIndexChanged(object sender, AntdUI.IntEventArgs e)
        {
            object selectValue = selectRegionType.SelectedValue;
            if(selectValue != null && selectValue.GetType() == typeof(LRegionTypeEx) 
                && LRegionEdit.ConvertRegionType(RegionEdit.Value,(LRegionTypeEx)selectValue,out ILRegion dstRegion))
            {
                RegionEdit.Value = dstRegion;
            }
            btn_Edit_Click(this, null);
        }
    }
}
