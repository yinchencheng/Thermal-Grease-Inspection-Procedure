using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using AntdUI;
using LjDevExt;

namespace LjdSampleWrapper
{
    internal class LComplexParaEdit : LBaseValueEdit,ILBaseValueEdit<object>
    {
        private object complexParaObj = null;
        private LBaseValueEdit[] subEditors = null;
        public LBaseValueEdit[] SubEditors => subEditors;
        public bool IsAnySubEdit => subEditors != null && subEditors.Length > 0;
        private object ValueAmend(object value)
        {
            return value;
        }

        private System.Windows.Forms.Panel ComplexPanel = new System.Windows.Forms.Panel()
        {
            Dock = DockStyle.Fill,AutoScroll = true
        };
        public object Value 
        {
            get => complexParaObj;
            set => complexParaObj = value;
        }
        public string ValueText
        {
            get => "";
            set
            {
            }
        }
        public Func<object, object> ValueAmendFunc => ValueAmend;
        private void Edit_ValueChanged(object obj)
        {
            OnValueChanged(complexParaObj, ValueText);
        }
        private void ComplexPanel_FontChanged(object sender, EventArgs e)
        {
            foreach (Control subCtrl in ComplexPanel.Controls)
            {
                subCtrl.Font = ComplexPanel.Font;
            }
            if (subEditors == null) { return; }
            foreach (LBaseValueEdit edit in subEditors)
            {
                edit.ModifyControl.Font = ComplexPanel.Font;
            }
        }
        public LComplexParaEdit(object parentObj,string memberName,bool ContainDivider, 
            LComplexParaEdit parentEdit,Action<string,string> logFunc) 
            :base(parentObj,memberName, parentEdit)
        {
            if(!parentObj.TryGetValue(memberName,out object valueObj)) { return; }
            ComplexPanel.FontChanged += ComplexPanel_FontChanged;
            AppendLogFunc = logFunc;
            complexParaObj = valueObj;
            UpdateImmediately = true;
            List<LBaseValueEdit> childEdit = new List<LBaseValueEdit>();
            if(valueObj.GetLItemInfos(out LItemInfo[] subItems,out bool isList,out int listCount,true) && !isList)
            {
                for (int j = 0; j < subItems.Length; j++)
                {
                    if (ValueEditHelper.TryCreateValueEditor(complexParaObj, subItems[j].Name, this, AppendLogFunc,
                        out LBaseValueEdit editor,out bool IsComplex,true))
                    {
                        editor.ValueChangedEvt += Edit_ValueChanged;
                        childEdit.Add(editor);
                    }
                }
            }
            if (!childEdit.Any()) { return; }
            subEditors = childEdit.ToArray();
            int heightCount = 0;
            List<LBaseValueEdit> simpleEditors = childEdit.FindAll(t => t.GetType() == typeof(LComplexParaEdit));
            List<LBaseValueEdit> complexEditors = childEdit.FindAll(t => t.GetType() != typeof(LComplexParaEdit));
            complexEditors.AddRange(simpleEditors);
            for (int i = complexEditors.Count - 1;i > -1;i--)
            {
                Control curCtl = null;
                if (complexEditors[i].GetType() == typeof(LComplexParaEdit))
                {
                    complexEditors[i].ModifyControl.Dock = DockStyle.Top;
                    curCtl = complexEditors[i].ModifyControl;
                }
                else
                {
                    complexEditors[i].UpdateImmediately = true;
                    
                    LParameterEdit edit = new LParameterEdit(complexEditors[i]) { Dock = DockStyle.Top };
                    curCtl = edit;
                }
                curCtl.Font = ComplexPanel.Font;
                ComplexPanel.Controls.Add(curCtl);
                heightCount += curCtl.Height;
            }
            if (ContainDivider)
            {
                Divider tmpDivider = new Divider() { Font = ComplexPanel.Font, ForeColor = Color.Gray,
                    Text = ValueTitle, Dock = DockStyle.Top };
                int Height = (int)ComplexPanel.CreateGraphics().MeasureString(tmpDivider.Text, ComplexPanel.Font).Height + 10;
                tmpDivider.Height = Height;
                ComplexPanel.Controls.Add(tmpDivider);
                heightCount += tmpDivider.Height;
            }
            ComplexPanel.Height = heightCount;
            ModifyControl = ComplexPanel;
        }
    }
}
