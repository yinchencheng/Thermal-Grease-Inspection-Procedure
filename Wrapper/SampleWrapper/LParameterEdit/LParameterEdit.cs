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

namespace LjdSampleWrapper
{
    internal partial class LParameterEdit : UserControl
    {
        public LParameterEdit(LBaseValueEdit editor)
        {
            InitializeComponent();
            BackColor = Color.Transparent;
            if(editor != null)
            {
                valueEditor = editor;
                editor.ValueChangedEvt += ValueEditor_ValueChangedEvt;
                _mainTable.Controls.Add(editor.ModifyControl, 1, 0);
                Title = editor.ValueTitle;
            }
        }
        public event Action<object> ValueChanged;

        public float TitleWidth
        {
            get => _mainTable.ColumnStyles[0].Width;
            set
            {
                _mainTable.ColumnStyles[0].Width = value.Between(0, 1024);
            }
        }
        private void ValueEditor_ValueChangedEvt(object value)
        {
            ValueChanged?.Invoke(value);
        }

        private readonly LBaseValueEdit valueEditor;
        public string Title
        {
            get => lbl_ParaTitle.Text;
            set => lbl_ParaTitle.Text = value;
        }
    }
}
