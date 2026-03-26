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
using LjDevExt.LScript;

namespace LjdSampleWrapper
{
    public partial class LScriptParamEdit : UserControl
    {
        public LScriptParamEdit(LHeightImage heightImage,LGrayImage grayImage)
        {
            InitializeComponent();
            dataSpilter.Panel1.Controls.Add(resultView);
            dataSpilter.Panel2.Controls.Add(paraEdit);
            mainSpilter.Panel2.Controls.Add(view2D);
            resultView.SelectedObjectChanged += ResultView_SelectedObjectChanged;
            view2D.SetImage(heightImage, grayImage);
        }
        private void ResultView_SelectedObjectChanged(ObjectTreeView sender)
        {
            object selectedObj = sender.SelectedObject;
            if (selectedObj != null)
            {
                view2D.ClearToolInfo();
                view2D.ClearVisualObject();
                view2D.AddVisualObject(selectedObj, Color.White);
            }
        }
        public event EventHandler CloseButtonClick;
        public void SetScriptTool(LBaseScriptTool tool)
        {
            view2D.MeasureRegions = new ILRegion[0];
            view2D.MaskRegions = new ILRegion[0];
            view2D.ClearVisualObject();
            if (tool == null)
            {
                resultView.ClearItems();
                view2D.ClearToolInfo();
                paraEdit = new LToolParaEdit(-1, null, null, null) { Dock = DockStyle.Fill ,HideCommandView = true};
                _cmdBuf = paraEdit.Commands;
                mainSpilter.Panel2.Controls.Clear();
                dataSpilter.Panel2.Controls.Add(paraEdit);

                return;
            }
            view2D.SetToolInfo(new List<ILToolInfo>() { tool.ResultInfo });
            resultView.SetToolInfo(new List<ILToolInfo>() { tool.ResultInfo });
            paraEdit = new LToolParaEdit(tool.ID, tool.Param, view2D, _cmdBuf) { Dock = DockStyle.Fill,HideCommandView = true};
            dataSpilter.Panel2.Controls.Clear();
            dataSpilter.Panel2.Controls.Add(paraEdit);
            paraEdit.CloseButtonClick += ParaEdit_CloseButtonClick;
        }
        public void ExecuteCmds(LBaseScriptTool tool)
        {
            if(paraEdit != null)
            {
                _cmdBuf = paraEdit.Commands;
            }
            if (tool != null && tool.IsEnable && _cmdBuf != null && _cmdBuf.Length > 0)
            {
                LParaEditCommand[] paras = Commands;
                List<LParaEditCommand> okCmds = new List<LParaEditCommand>();
                tool.Param.TryEditToolParameter(paras, out LParameterEditError[] errors);
                for (int i = 0; i < errors.Length; i++)
                {
                    if (errors[i] == LParameterEditError.Success)
                    {
                        okCmds.Add(paras[i]);
                    }
                }
                Commands = okCmds.ToArray();
            }
        }
        private void ParaEdit_CloseButtonClick(object sender, EventArgs e)
        {
            _cmdBuf = paraEdit.Commands;
            CloseButtonClick?.Invoke(sender,e);
        }

        private LParaEditCommand[] _cmdBuf = new LParaEditCommand[0];
        public LParaEditCommand[] Commands
        {
            get
            {
                if(paraEdit != null)
                {
                    _cmdBuf = paraEdit.Commands;
                }
                return _cmdBuf;
            }
            set
            {
                _cmdBuf = value;
            }
        }
        private ObjectTreeView resultView = new ObjectTreeView() { Dock = DockStyle.Fill };
        private LjdevExt2dView view2D = new LjdevExt2dView() { Dock = DockStyle.Fill };
        private LToolParaEdit paraEdit = new LToolParaEdit(-1, null, null, null) { Dock = DockStyle.Fill,HideCommandView = true };
    }
}
