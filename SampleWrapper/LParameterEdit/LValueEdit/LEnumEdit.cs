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
    internal class LEnumSelect : LBaseValueEdit,ILBaseValueEdit<object>
    {
        private readonly Type EnumType = null;
        private object ValueAmend(object value)
        {
            return value != null && EnumType.IsAssignableFrom(value.GetType()) ? value :
               Enum.Parse(EnumType,Enum.GetNames(EnumType)[0]);
        }

        private Select ValueSelect = new Select()
        {
            Dock = DockStyle.Fill, Text = "",TextAlign = HorizontalAlignment.Left,
            List = true
        };
        public object Value 
        {
            get
            {
                object selectObj = ValueSelect.SelectedValue != null ? ValueSelect.SelectedValue : null;
                string selectText = selectObj == null ||
                    selectObj.GetType() != typeof(string) ? "" : (string)selectObj;
                return ValueAmend(TryParse(EnumType,
                    LjdParameterTitles.TryDispTextToEnumText(selectText,EnumType,out string enumText) 
                    ? enumText : selectText,out object eval) ? eval : null );
            }
            set
            {
                string dispText = value == null || value.GetType() != EnumType ? "" :
                    LjdParameterTitles.TryEnumTextToDispText(value.ToString(), EnumType, out string text) ? text : value.ToString();
                if(ValueSelect.Items.Contains(dispText))
                {
                    ValueSelect.SelectedValue = dispText;
                }
                else
                {
                    if(ValueSelect.SelectedIndex < 0 && ValueSelect.Items.Count > 0)
                    {
                        ValueSelect.SelectedIndex = 0;
                    }
                }
            }
        }
        private static bool TryParse(Type enumType,string str, out object eval)
        {
            eval = null;
            try
            {
                if (string.IsNullOrEmpty(str) || enumType == null || !enumType.IsEnum) { return false; }
                eval = Enum.Parse(enumType, str);
                return eval != null;
            }
            catch
            {
                return false;
            }
        }
        public string ValueText
        {
            get => Value.ToString();
            set
            {
                if (value != null && EnumType != null && TryParse(EnumType,value,out object eval))
                {
                    Value = eval;
                }
            }
        }
        public Func<object, object> ValueAmendFunc => ValueAmend;
        private void ValueSelect_SelectedValueChanged(object sender, ObjectNEventArgs e)
        {
            OnValueChanged(Value, ValueText);
        }
        public LEnumSelect(object parentObj, string memberName, Type enumType,LComplexParaEdit parentEdit)
            :base(parentObj,memberName, parentEdit)
        {
            EnumType = enumType;
            string[] names = Enum.GetNames(enumType);
            for(int i = 0;i < names.Length;i++)
            {
                ValueSelect.Items.Add(
                    LjdParameterTitles.TryEnumTextToDispText(names[i], enumType, out string dispText) 
                    ? dispText : names[i]);
            }
            ValueSelect.SelectedValueChanged += ValueSelect_SelectedValueChanged;
            ModifyControl = ValueSelect;
            Value = TryGetValue(out object value) && value.GetType() == enumType ? value : Value;
        }
    }
}
