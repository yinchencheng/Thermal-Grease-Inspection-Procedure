using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

namespace LjdSampleWrapper
{
    internal class LTextEdit : LBaseValueEdit,ILBaseValueEdit<string>
    {
        private string TextAmend(string value)
        {
            return string.IsNullOrEmpty(value) ? "" : value;
        }
        private TextBox TextEdit = new TextBox()
        {
            Dock = DockStyle.Fill, Text = "",TextAlign = HorizontalAlignment.Left
        };
        public string Value 
        {
            get => TextAmend(TextEdit.Text);
            set => TextEdit.Text = TextAmend(value);
        }
        public string ValueText
        {
            get => Value;
            set
            {
                if (value != null)
                {
                    Value = value;
                }
            }
        }
        public Func<string, string> ValueAmendFunc => TextAmend;
        private void TextEdit_TextChanged(object sender, EventArgs e)
        {
            OnValueChanged(Value, ValueText);
        }
        public LTextEdit(object parentObj, string memberName, LComplexParaEdit parentEdit)
            :base(parentObj,memberName,parentEdit)
        {
            TextEdit.TextChanged += TextEdit_TextChanged;
            ModifyControl = TextEdit;
            Value = TryGetValue(out object value) && value.GetType() == typeof(string) ? (string)value : Value;
        }
    }
}
