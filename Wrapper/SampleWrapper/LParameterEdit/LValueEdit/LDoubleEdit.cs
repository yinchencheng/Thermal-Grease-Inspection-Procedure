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
    internal class LDoubleEdit : LBaseValueEdit,ILBaseValueEdit<double>
    {
        public readonly decimal MinValue = decimal.MinValue;
        public readonly decimal MaxValue = decimal.MaxValue;
        private double ValueAmend(double value)
        {
            return value < (double)MinValue ? (double)MinValue : value > (double)MaxValue ? (double)MaxValue : value;
        }

        private InputNumber ValueEdit = new InputNumber()
        {
            Dock = DockStyle.Fill, Text = "",TextAlign = HorizontalAlignment.Left,
            Minimum = decimal.MinValue,Maximum = decimal.MaxValue,DecimalPlaces = 4
        };
        public double Value 
        {
            get => ValueAmend(((double)ValueEdit.Value));
            set => ValueEdit.Value = (decimal)ValueAmend(value);
        }
        public string ValueText
        {
            get => Value.ToString();
            set
            {
                if (value != null && double.TryParse(value, out double dval))
                {
                    Value = dval;
                }
            }
        }
        public Func<double, double> ValueAmendFunc => ValueAmend;
        private void ValueEdit_ValueChanged(object sender, DecimalEventArgs e)
        {
            OnValueChanged(Value, ValueText);
        }
        public LDoubleEdit(object parentObj,string memberName,
            decimal minValue, decimal maxValue, LComplexParaEdit parentEdit) 
            :base(parentObj,memberName,parentEdit)
        {
            MinValue = Math.Min(minValue, maxValue);
            MaxValue = Math.Max(minValue, maxValue);
            ValueEdit.Minimum = (decimal)MinValue;
            ValueEdit.Maximum = (decimal)MaxValue;
            ValueEdit.ValueChanged += ValueEdit_ValueChanged;
            ModifyControl = ValueEdit;
            Value = TryGetValue(out object value) && value.GetType() == typeof(double) ? (double)value : Value;
        }
    }
}
