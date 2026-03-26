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
    internal class LInt32Edit : LBaseValueEdit,ILBaseValueEdit<int>
    {
        public readonly int MinValue;
        public readonly int MaxValue;
        private int ValueAmend(int value)
        {
            return value < MinValue ? MinValue : value > MaxValue ? MaxValue : value;
        }

        private InputNumber ValueEdit = new InputNumber()
        {
            Dock = DockStyle.Fill, Text = "",TextAlign = HorizontalAlignment.Left,
            Minimum = decimal.MinValue,Maximum = decimal.MaxValue,DecimalPlaces = 0
        };
        public int Value 
        {
            get => ValueAmend(((int)ValueEdit.Value));
            set => ValueEdit.Value = ValueAmend(value);
        }
        public string ValueText
        {
            get => Value.ToString();
            set
            {
                if (value != null && int.TryParse(value, out int ival))
                {
                    Value = ival;
                }
            }
        }
        public Func<int, int> ValueAmendFunc => ValueAmend;
        private void ValueEdit_ValueChanged(object sender, DecimalEventArgs e)
        {
            OnValueChanged(Value, ValueText);
        }
        public LInt32Edit(object parentObj, string memberName, 
           int minValue,int maxValue, LComplexParaEdit parentEdit) 
            :base(parentObj, memberName,parentEdit)
        {
            MinValue = Math.Min(minValue, maxValue);
            MaxValue = Math.Max(minValue, maxValue);
            ValueEdit.Minimum = MinValue;
            ValueEdit.Maximum = MaxValue;
            ValueEdit.ValueChanged += ValueEdit_ValueChanged;
            ModifyControl = ValueEdit;
            Value = TryGetValue(out object value) && value.GetType() == typeof(int) ? (int)value : Value;
        }
    }
}
