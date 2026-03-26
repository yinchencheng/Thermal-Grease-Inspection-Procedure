using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AntdUI;
using LjDevExt;
using Keyence.LjDevMeasure;

namespace LjdSampleWrapper
{
    internal partial class LjdMeasureParamterEditForm : Window
    {
        private List<LParaEditCommand> editCmds = new List<LParaEditCommand>();
        public LParaEditCommand[] Commands { get => editCmds.ToArray(); }
        private void AppendEditCmd(LParaEditCommand[] cmds,int toolID)
        {
            if (toolID < 0 || cmds == null ) { return; }
            List<LParaEditCommand> appednCMDs = cmds.ToList().FindAll(t => t.ToolId == toolID && t.IsEnable);
            if (!appednCMDs.Any()) { return; }
            editCmds.RemoveAll(t => t.ToolId == toolID && appednCMDs.FindIndex( a => a.ParameterName == t.ParameterName) > -1);
            editCmds.AddRange(appednCMDs);
        }
        private void AppendEditCmd(LParaEditCommand cmd)
        {
            if(cmd.IsEnable)
            {
                AppendEditCmd(new LParaEditCommand[] { cmd }, cmd.ToolId);
            }
        }
        public LjdMeasureParamterEditForm(LjdMeasureInstance ljdMeasure, LParaEditCommand[] cmds)
        {
            InitializeComponent();
            if(cmds != null)
            {
                editCmds.AddRange(cmds);
                editCmds.RemoveAll(t => !t.IsEnable);
            }
            mainSpilter.Panel2.Controls.Add(_View2D);
            if(ljdMeasure.IsMultiCombineEnable)
            {
                _View2D.SetImage(ljdMeasure.ReferenceHeightImageList, ljdMeasure.ReferenceGrayImageList);
            }
            else
            {
                _View2D.SetImage(ljdMeasure.ReferenceHeightImage, ljdMeasure.ReferenceGrayImage);
            }
            _View2D.ColorRangeFitCommand();
            mainSpilter.Panel1.Controls.Add(menu_Tools);
            menu_Tools.MouseDoubleClick += Menu_Tools_MouseDoubleClick;
            menu_Tools.SelectChanged += Menu_Tools_SelectChanged;
            SetTools(ljdMeasure.MeasureTools);
        }
        private LjdevExt2dView _View2D = new LjdevExt2dView() { Dock = DockStyle.Fill };
        private void Menu_Tools_SelectChanged(object sender, MenuSelectEventArgs e)
        {
            selectedItem = e.Value;
            TryEditToolRegion();
        }
        private bool CheckParam(LBaseParamEx param,out bool isRegionExist,out bool isRegionArray,out bool isMaskExist)
        {
            isRegionExist = false;
            isMaskExist = false;
            isRegionArray = false;
            if (param == null || !param.IsEnable) { return false; }
            bool hasRegion = param.TryGetRWMemberType("Region", out Type regtype) 
                && regtype == typeof(ILRegion);
            bool hasRegions = !hasRegion && param.TryGetRWMemberType("Regions", out Type regstype) 
                && regstype == typeof(ILRegion[]);
            isRegionExist = hasRegion || hasRegions;
            isRegionArray = hasRegions;
            isMaskExist = param.TryGetRWMemberType("MaskRegions", out Type maskType) 
                && maskType == typeof(ILRegion[]);
            return isRegionExist;
        }
        private bool TryEditToolRegion()
        {
            _View2D.MeasureRegions = new ILRegion[0];
            _View2D.MaskRegions = new ILRegion[0];
            _View2D.RegionModifiedEvt -= _View2D_RegionModifiedEvt;
            if (!GetSelectedMeasureTool(out LjdevMeasureTool tool, out int itemIdx)) { return false; }
            LBaseParamEx param = tool.ToolParameter;
            if (!CheckParam(param,out bool hasRegion,out bool hasRegions,out bool hasMasks)) { return false; }
            ILRegion[] measureRegion = hasRegions ?
                (param.TryGetValue("Regions", out object regionsObj) ? (ILRegion[])regionsObj : new ILRegion[0]) :
                (param.TryGetValue("Region", out object regionObj) ? new ILRegion[] { (ILRegion)regionObj } 
                : new ILRegion[0]);
            ILRegion[] maskRegions = hasMasks && param.TryGetValue("MaskRegions", out object maskObj) 
                ? (ILRegion[])maskObj : new ILRegion[0];
            _View2D.SelectImage(tool.ImageTarget);
            _View2D.MeasureRegions = measureRegion;
            _View2D.MaskRegions = maskRegions;
            _View2D.RegionModifiedEvt += _View2D_RegionModifiedEvt;
            return true;
        }
        private void _View2D_RegionModifiedEvt(object sender, ILRegion region, bool isMask,int idx)
        {
            if (!GetSelectedMeasureTool(out LjdevMeasureTool tool, out int itemIdx)) { return; }
            LBaseParamEx param = tool.ToolParameter;
            if (!CheckParam(param, out bool hasRegion, out bool hasRegions, out bool hasMasks)) { return; }
            string valueText = isMask ? _View2D.MaskRegions.ToLRegionArrayText() :
                hasRegions ? _View2D.MeasureRegions.ToLRegionArrayText() : region.ToLRegionText();
            if (string.IsNullOrEmpty(valueText)) { return; }
            string parameterName = isMask ? "MaskRegions" : hasRegions ? "Regions" : "Region";
            if(param.TryEditToolParameter(parameterName, valueText) == LParameterEditError.Success)
            {
                AppendEditCmd(new LParaEditCommand(tool.ID,parameterName, valueText));
            }
        }

        private AntdUI.Menu menu_Tools = new AntdUI.Menu() { Dock = DockStyle.Fill };
        private List<(LjdevMeasureTool, AntdUI.MenuItem)> toolItems = new List<(LjdevMeasureTool, AntdUI.MenuItem)>();
        private AntdUI.MenuItem selectedItem = null;
        private LToolParaEdit toolEdit = null;
        private bool GetSelectedMeasureTool(out LjdevMeasureTool tool,out int itemIdx)
        {
            tool = new LjdevMeasureTool();itemIdx = -1;
            if (selectedItem == null) { return false; }
            itemIdx = toolItems.FindIndex(t => t.Item2 == selectedItem);
            if (itemIdx < 0 ) { return false; }
            tool = toolItems[itemIdx].Item1;
            return tool.IsEnable;
        }
        private void SetItemText(LjdevMeasureTool tool, AntdUI.MenuItem item)
        {
            if(item != null && tool.IsEnable)
            {
                item.Text = string.Format("[{0:D}] {1:S}", tool.ID, tool.ToolName);
            }
        }
        private void Menu_Tools_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            OpenToolSetting();
        }
        private void OpenToolSetting()
        {
            if(!GetSelectedMeasureTool(out LjdevMeasureTool tool,out int itemIdx)) { return; }
            _View2D.SelectImage(tool.ImageTarget);
            _View2D.RegionModifiedEvt -= _View2D_RegionModifiedEvt;
            _View2D.MeasureRegions = new ILRegion[0];
            _View2D.MaskRegions = new ILRegion[0];
            toolEdit = new LToolParaEdit(tool, _View2D,editCmds.FindAll(t=> t.ToolId == tool.ID).ToArray()) { Dock = DockStyle.Fill };
            toolEdit.CloseButtonClick += ToolEdit_CloseButtonClick;
            mainSpilter.Panel1.Controls.Clear();
            mainSpilter.Panel1.Controls.Add(toolEdit);            
        }
        private void ToolEdit_CloseButtonClick(object sender, EventArgs e)
        {
            if (GetSelectedMeasureTool(out LjdevMeasureTool tool,out int itemIdx))
            {
                SetItemText(tool,toolItems[itemIdx].Item2);
            }
            if(toolEdit != null)
            {
                AppendEditCmd(toolEdit.Commands, toolEdit.ToolID);
            }
            mainSpilter.Panel1.Controls.Clear();
            toolEdit = null;
            mainSpilter.Panel1.Controls.Add(menu_Tools);
        }

        private void SetTools(LjdevMeasureTool[] Tools)
        {
            menu_Tools.Items.Clear();
            toolItems.Clear();
            for (int i = 0;i < Tools.Length;i++)
            {
                AntdUI.MenuItem item = new AntdUI.MenuItem();
                SetItemText(Tools[i], item);
                toolItems.Add((Tools[i], item));
                menu_Tools.Items.Add(item);
            }
        }
    }
}
