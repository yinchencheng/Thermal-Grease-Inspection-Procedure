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
    internal partial class LToolParaEdit : UserControl
    {
        private readonly LBaseParamEx parameter = null;
        private int targetImgID = -1;
        private int toolID = -1;
        private List<LParaEditCommand> commands = new List<LParaEditCommand>();
        private List<(string, bool)> regionParas = new List<(string, bool)>();
        public LParaEditCommand[] Commands
        {
            get => commands.ToArray();
        }
        public int ToolID => toolID;
        public int TargetImageIdx => Math.Max(0, targetImgID);

        public bool HideCommandView
        {
            get => mainSpilter.Panel2Collapsed;
            set => mainSpilter.Panel2Collapsed = value;
        }
        private LjdevExt2dView LjdView2D { get; set; } = null;
        private Action<ILRegion[], int> ModifiedCallback = null;
        private int RegionIdx = int.MinValue;
        private void ModifyRegion(ILRegion[] regions,int idx, Action<ILRegion[], int> callback)
        {
            if(LjdView2D == null) { return; }
            ModifiedCallback = callback;
            RegionIdx = idx;
            LjdView2D.SelectImage(TargetImageIdx);
            LjdView2D.MeasureRegions = regions;
        }
        private void LjdView2D_RegionModifiedEvt(object arg1, ILRegion arg2, bool arg3,int arg4)
        {
            if (ModifiedCallback != null && RegionIdx > -2)
            {
                ModifiedCallback.Invoke(LjdView2D.MeasureRegions, RegionIdx);
            }
        }
        public LToolParaEdit(LjdevMeasureTool tool,LjdevExt2dView view2D,LParaEditCommand[] cmds = null)
        {
            InitializeComponent();
            if(tool.ID > -1 && tool.IsEnable)
            {
                commands.AddRange(cmds == null ? new LParaEditCommand[0] : cmds);
                toolID = tool.ID;
                targetImgID = tool.ImageTarget;
                parameter = tool.ToolParameter;
                FoundRegionParameters();
                segEditPanel.SelectIndex = 0;
                if(view2D != null)
                {
                    LjdView2D = view2D;
                    LjdView2D.RegionModifiedEvt += LjdView2D_RegionModifiedEvt;
                }
            }
            this.HandleCreated += LToolParaEdit_HandleCreated;  
        }
        public LToolParaEdit(int id,LBaseParamEx param, LjdevExt2dView view2D, LParaEditCommand[] cmds = null)
        {
            InitializeComponent();
            if (id > -1 && param != null && param.IsEnable)
            {
                commands.AddRange(cmds == null ? new LParaEditCommand[0] : cmds);
                toolID = id;
                parameter = param;
                FoundRegionParameters();
                segEditPanel.SelectIndex = 0;
                if(view2D != null)
                {
                    LjdView2D = view2D;
                    LjdView2D.RegionModifiedEvt += LjdView2D_RegionModifiedEvt;
                }
            }
            this.HandleCreated += LToolParaEdit_HandleCreated;
        }
        private void LToolParaEdit_HandleCreated(object sender, EventArgs e)
        {
            if (this.IsHandleCreated)
            {
                this.Invoke(new Action(() => { tbx_EditLog.Text = string.Join("\r\n", commands); }));
            }
        }
        private void AddEditLog(string parameterCode,string valueText)
        {
            if(toolID < 0 || string.IsNullOrEmpty(parameterCode) || string.IsNullOrEmpty(valueText)) { return; }
            commands.RemoveAll(t => t.ParameterName == parameterCode);
            commands.Add(new LParaEditCommand(toolID, parameterCode, valueText));
            if (this.IsHandleCreated)
            {
                this.Invoke(new Action(()=> { tbx_EditLog.Text = string.Join("\r\n", commands); }));
            }
        }
        private void FoundRegionParameters()
        {
            if (parameter.GetLItemInfos(out LItemInfo[] items, out bool isList, out int listCount, true))
            {
                for (int j = 0; j < items.Length; j++)
                {
                    if (parameter.TryGetRWMemberType(items[j].Name, out Type targetType))
                    {
                        bool isRegion = typeof(ILRegion).IsAssignableFrom(targetType);
                        bool isRegionList = !isRegion && targetType == typeof(ILRegion[]);
                        if (isRegion || isRegionList)
                        {
                            regionParas.Add((items[j].Name, isRegionList));
                        }
                    }
                }
            }
        }
        private RectangleF GetViewBound()
        {
            if(LjdView2D == null) { return new RectangleF(0, 0, 0, 0); }
            return LjdView2D.ImageVisibleBound;
        }
        private void CreateToolParaEditors()
        {
            panelEdit.Controls.Clear();
            if (segEditPanel.SelectIndex == 1 || !regionParas.Any())
            {
                panelEdit.Controls.Add(panelParaEditors);
                panelParaEditors.Controls.Clear();
                if (parameter.GetLItemInfos(out LItemInfo[] items, out bool isList, out int listCount, true))
                {
                    List<LComplexParaEdit> complexs = new List<LComplexParaEdit>();
                    List<Control> normalEdits = new List<Control>();
                    for (int j = 0; j < items.Length; j++)
                    {
                        if (isList)
                        {
                            continue;
                        }
                        if (ValueEditHelper.TryCreateValueEditor(parameter, items[j].Name, null,
                            AddEditLog, out LBaseValueEdit editor, out bool IsComplex, false))
                        {
                            if (IsComplex)
                            {
                                complexs.Add((LComplexParaEdit)editor);
                            }
                            else
                            {
                                editor.UpdateImmediately = true;
                                LParameterEdit edit = new LParameterEdit(editor) { Font = this.Font, Dock = DockStyle.Top };
                                normalEdits.Add(edit);
                            }
                        }
                    }
                    if (complexs.Any())
                    {
                        CollapseEx collapseEx = new CollapseEx() { Unique = true, BackColor = Color.White, Dock = DockStyle.Top };
                        for (int c = 0; c < complexs.Count; c++)
                        {
                            AntdUI.CollapseItem item = new AntdUI.CollapseItem()
                            {
                                Text = complexs[c].ValueTitle,
                                Height = complexs[c].ModifyControl.Height,
                                Expand = false
                            };
                            item.Controls.Add(complexs[c].ModifyControl);
                            collapseEx.Items.Add(item);
                        }
                        panelParaEditors.Controls.Add(collapseEx);
                    }
                    panelParaEditors.Controls.AddRange(normalEdits.ToArray());
                }
            }
            else
            {
                List<LRegionEditor> regionEdits = new List<LRegionEditor>();
                CollapseEx collapseEx = new CollapseEx() { Unique = true, BackColor = Color.White, Dock = DockStyle.Top };
                for (int c = 0; c < regionParas.Count; c++)
                {
                    if (ValueEditHelper.TryCreateRegionEditor(parameter, regionParas[c].Item1, AddEditLog,
                        out LBaseValueEdit valueEdit, out bool isArray))
                    {
                        if (isArray)
                        {
                            LRegionArrayEditor tmpArrayEdit = new LRegionArrayEditor((LRegionArrayEdit)valueEdit) { Dock = DockStyle.Fill };
                            tmpArrayEdit.RegionModifyFunc = ModifyRegion;
                            tmpArrayEdit.GetViewBoundFunc = GetViewBound;
                            AntdUI.CollapseItem item = new AntdUI.CollapseItem()
                            {
                                Text = LjdParameterTitles.GetParamterTitle(parameter.GetType(),
                                regionParas[c].Item1, out string title) ? title : regionParas[c].Item1,
                                Height = tmpArrayEdit.Height,
                                Expand = false
                            };
                            item.Controls.Add(tmpArrayEdit);
                            collapseEx.Items.Add(item);
                        }
                        else
                        {
                            LRegionEditor tmpEditor = new LRegionEditor((LRegionEdit)valueEdit) { Dock = DockStyle.Top };
                            tmpEditor.GetViewBoundFunc = GetViewBound;
                            tmpEditor.RegionModifyFunc = ModifyRegion;
                            regionEdits.Add(tmpEditor);
                        }
                    }
                }
                panelEdit.Controls.Add(collapseEx);
                foreach (LRegionEditor editor in regionEdits)
                {
                    panelEdit.Controls.Add(editor);
                }
            }
        }

        public event EventHandler CloseButtonClick;
        private void btn_Close_Click(object sender, EventArgs e)
        {
            if(LjdView2D != null)
            {
                LjdView2D.RegionModifiedEvt -= LjdView2D_RegionModifiedEvt;
                LjdView2D.MeasureRegions = new ILRegion[0];
                LjdView2D.MaskRegions = new ILRegion[0];
            }
            CloseButtonClick?.Invoke(this, e);
        }
        private void segEditPanel_SelectIndexChanged(object sender, AntdUI.IntEventArgs e)
        {
            if (segEditPanel.SelectIndex != 0 && LjdView2D != null)
            {
                LjdView2D.MeasureRegions = new ILRegion[0];
                LjdView2D.MaskRegions = new ILRegion[0];
            }
            CreateToolParaEditors();
        }
    }
}
