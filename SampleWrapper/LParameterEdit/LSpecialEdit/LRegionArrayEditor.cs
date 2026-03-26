using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Keyence.LjDevCommon;
using Keyence.LjDevMeasure;
using LjDevExt;

namespace LjdSampleWrapper
{
    internal partial class LRegionArrayEditor : UserControl
    {
        internal LRegionArrayEditor(LRegionArrayEdit regionArrayEdit)
        {
            InitializeComponent();
            RegionArrayEdit = regionArrayEdit;
            if (RegionArrayEdit != null)
            {
                ILRegion[] regions = RegionArrayEdit.Value;
                SetRegionList(regions);
            }
            menuRegions.SelectChanged += MenuRegions_SelectChanged;
            SetRegionTypeList();
        }
        private readonly LRegionArrayEdit RegionArrayEdit = null;
        public Action<ILRegion[],int,Action<ILRegion[],int>> RegionModifyFunc;
        public Func<RectangleF> GetViewBoundFunc;
        private void SetRegionTypeList()
        {
            LRegionTypeEx[] supportTypes = RegionArrayEdit.SupportTypes;
            selectRegionType.Items.Clear();
            for (int i = 0; i < supportTypes.Length; i++)
            {
                selectRegionType.Items.Add(supportTypes[i]);
            }
            selectRegionType.SelectedValue = regionItems.Any() ? LRegionEdit.GetRegionType(regionItems[0].Item1) : 
                supportTypes.Any() ? supportTypes[0] : LRegionTypeEx.None;
        }
        private ILRegion[] Regions
        {
            get
            {
                ILRegion[] regions = new ILRegion[regionItems.Count];
                for(int i = 0;i < regions.Length;i++)
                {
                    regions[i] = regionItems[i].Item1;
                }
                return regions;
            }
        }
        private void UpdateRegions()
        {
            if(RegionArrayEdit != null)
            {
                RegionArrayEdit.Value = Regions;
            }
        }
        private int SelectedIndex = -1;
        private void MenuRegions_SelectChanged(object sender, AntdUI.MenuSelectEventArgs e)
        {
            if(RegionModifyFunc == null) { return; }
            int idx = regionItems.FindIndex(t => t.Item2 == e.Value);
            SelectedIndex = idx;
            if (idx > -1)
            {
                RegionModifyFunc.Invoke(new ILRegion[] { regionItems[idx].Item1 }, idx, RegionValueChanged);
            }
        }
         /// <summary>
         /// 用于区域编辑回调
         /// 当编号小于0时，使用所有区域更新当前值(必须与当前区域个数一致)
         /// 当编号大于等于0时，尝试更新对应编号的区域（仅使用第一个）
         /// </summary>
        private void RegionValueChanged(ILRegion[] regions,int regionIdx)
        {
            regions = regions == null ? new ILRegion[0] : regions;
            if (regionIdx < 0)
            {
                if(regions.Length == regionItems.Count)
                {
                    for (int i = 0; i < regions.Length;i++)
                    {
                        if (GetRegionName(regions[i], out string name))
                        {
                            regionItems[i].Item2.Text = name;
                        }
                        regionItems[i] = (regions[i],regionItems[i].Item2);
                    }
                    UpdateRegions();
                }
            }
            else
            {
                if(regions.Length == 1 && regionIdx < regionItems.Count)
                {
                    if(GetRegionName(regions[0], out string name))
                    {
                        regionItems[regionIdx].Item2.Text = name;
                    }
                    regionItems[regionIdx] = (regions[0], regionItems[regionIdx].Item2);
                    UpdateRegions();
                }
            }
        }
        private List<(ILRegion, AntdUI.MenuItem)> regionItems = new List<(ILRegion, AntdUI.MenuItem)>();
        private static List<(Type, string)> regionTypeNames = new List<(Type, string)>()
        {
            (typeof(LRectangle),"矩形"),
            (typeof(LRotatedRectangle),"旋转矩形"),
            (typeof(LCircle),"圆"),
            (typeof(LRing),"圆环"),
            (typeof(LArc),"圆弧"),
            (typeof(LLine),"直线")
        };  
        private bool GetRegionName(ILRegion region,out string name)
        {
            name = "";
            if(region == null) { return false; }
            //Type regionType = region.GetType();
            //int idx = regionTypeNames.FindIndex(t => t.Item1 == regionType);
            //name = idx < 0 ? name : regionTypeNames[idx].Item2;
            name = region.ToLRegionText();
            return !string.IsNullOrEmpty(name);
        }
        private bool CreateRegionItem(ILRegion region,out AntdUI.MenuItem item)
        {
            item = null;
            if (GetRegionName(region, out string name))
            {
                item = new AntdUI.MenuItem();
                item.Text = name;
            }
            return name != null;
        }
        private void SetRegionList(ILRegion[] regions)
        {
            if(regions != null)
            {
                regionItems.Clear();
                for (int i = 0; i < regions.Length; i++)
                {
                    if(CreateRegionItem(regions[i],out AntdUI.MenuItem tmpItem))
                    {
                        regionItems.Add((regions[i], tmpItem));
                    }
                }
            }
            menuRegions.Items.Clear();
            for(int i = 0; i < regionItems.Count;i++)
            {
                menuRegions.Items.Add(regionItems[i].Item2);
            }
        }
        private void btn_EditAll_Click(object sender, EventArgs e)
        {
            if (RegionModifyFunc == null) { return; }
            RegionModifyFunc.Invoke(Regions, -1, RegionValueChanged);
        }
        private void btn_Add_Click(object sender, EventArgs e)
        {
            ILRegion newRegion = regionItems.Any() ? regionItems.Last().Item1 :
                GetViewBoundFunc != null && RegionArrayEdit.SupportTypes != null && RegionArrayEdit.SupportTypes.Length > 0 ?
                LRegionEdit.CreateRegion(GetViewBoundFunc.Invoke(), RegionArrayEdit.SupportTypes[0]) : null;
            if(newRegion != null && CreateRegionItem(newRegion, out AntdUI.MenuItem mItem))
            {
                regionItems.Add((newRegion, mItem));
                SetRegionList(null);
                menuRegions.Select(mItem);
                UpdateRegions();
            }
        }
        private void btn_MoveUp_Click(object sender, EventArgs e)
        {
            SwitchRegionItem(SelectedIndex, SelectedIndex - 1);
        }
        private void SwitchRegionItem(int idx1,int idx2)
        {
            if(idx1 > -1 && idx2 > -1 && idx1 != idx2  && idx1 < regionItems.Count &&  idx2 < regionItems.Count)
            {
                (ILRegion, AntdUI.MenuItem) tmpItem = regionItems[idx2];
                regionItems[idx2] = regionItems[idx1];
                regionItems[idx1] = tmpItem;
                SetRegionList(null);
                menuRegions.Select(null);
                UpdateRegions();
            }
        }
        private void btn_MoveDown_Click(object sender, EventArgs e)
        {
            SwitchRegionItem(SelectedIndex, SelectedIndex + 1);
        }
        private bool CopySelectItem(out (ILRegion,AntdUI.MenuItem) item)
        {
            item = (null, null);
            if (SelectedIndex > -1 && SelectedIndex < regionItems.Count)
            {
                ILRegion copyedRegion = regionItems[SelectedIndex].Item1;
                item = CreateRegionItem(copyedRegion, out AntdUI.MenuItem mitem) ? (copyedRegion, mitem) : item;
                return item.Item1 != null;
            }
            return false;
        }
        private void btn_Insert_Click(object sender, EventArgs e)
        {
            if(CopySelectItem(out (ILRegion,AntdUI.MenuItem) item))
            {
                regionItems.Insert(SelectedIndex, item);
                SetRegionList(null);
                menuRegions.Select(item.Item2);
                UpdateRegions();
            }
        }
        private void btn_Copy_Click(object sender, EventArgs e)
        {
            if (CopySelectItem(out (ILRegion, AntdUI.MenuItem) item))
            {
                regionItems.Add(item);
                SetRegionList(null);
                menuRegions.Select(item.Item2);
                UpdateRegions();
            }
        }
        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if(SelectedIndex > -1 && SelectedIndex < regionItems.Count)
            {
                regionItems.RemoveAt(SelectedIndex);
                SetRegionList(null);
                menuRegions.Select(null);
                UpdateRegions();
            }
        }
        private void selectRegionType_SelectedIndexChanged(object sender, AntdUI.IntEventArgs e)
        {
            object selectValue = selectRegionType.SelectedValue;
            if (selectValue != null && selectValue.GetType() == typeof(LRegionTypeEx))
            {
                LRegionTypeEx typeEx = (LRegionTypeEx)selectValue;
                List<(ILRegion, AntdUI.MenuItem)> tmpList = new List<(ILRegion, AntdUI.MenuItem)>();
                for (int i = 0;i < regionItems.Count;i++)
                {
                    if(LRegionEdit.ConvertRegionType(regionItems[i].Item1, typeEx, out ILRegion tmpRegion))
                    {
                        tmpList.Add((tmpRegion,regionItems[i].Item2));
                    }
                }
                if(tmpList.Any())
                {
                    regionItems = tmpList;
                    SetRegionList(null);
                    btn_EditAll_Click(this, null);
                }
            }
        }
    }
}
