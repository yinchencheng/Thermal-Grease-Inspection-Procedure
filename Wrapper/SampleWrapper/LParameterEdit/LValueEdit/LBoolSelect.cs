using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using AntdUI;

namespace LjdSampleWrapper
{
    internal class LBoolSelect : LBaseValueEdit,ILBaseValueEdit<bool>
    {
        private bool ValueAmend(bool value)
        {
            return value;
        }

        private Select ValueSelect = new Select()
        {
            Dock = DockStyle.Fill,
            Text = "",TextAlign = HorizontalAlignment.Left,
            List = true
        };
        public bool Value 
        {
            get => ValueSelect.SelectedIndex == 1;
            set => ValueSelect.SelectedIndex = value ? 1 : 0;
        }
        public string ValueText
        {
            get => Value.ToString();
            set
            {
                if(value != null && bool.TryParse(value,out bool bval))
                {
                    Value = bval;
                }
            }
        }
        public Func<bool, bool> ValueAmendFunc => ValueAmend;
        private void ValueSelect_SelectedIndexChanged(object sender, IntEventArgs e)
        {
            OnValueChanged(Value,ValueText);
        }
        public LBoolSelect(object parentObj, string memberName, LComplexParaEdit parentEdit) 
            :base(parentObj, memberName,parentEdit)
        {
            ValueSelect.Items.AddRange(new string[] { "FALSE", "TRUE" });
            ValueSelect.SelectedIndexChanged += ValueSelect_SelectedIndexChanged;
            ModifyControl = ValueSelect;
            Value = TryGetValue(out object value) && value.GetType() == typeof(bool) ? (bool)value : Value;
        }
    }
}
