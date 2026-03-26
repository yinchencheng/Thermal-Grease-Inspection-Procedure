using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LjDevExt;

namespace LjdSampleWrapper
{
    internal interface ILBaseValueEdit<T>
    {
        /// <summary> 编辑对象</summary>
        object ParentObj { get; }
        /// <summary> 属性或成员名称</summary>
        string MemberName { get;} 
        /// <summary> 数值变化时是否立刻更新对象值</summary>
        bool UpdateImmediately { get; set; }
        /// <summary> 数值校正函数、用于修正不可用的输入值</summary>
        Func<T, T> ValueAmendFunc { get; }
        /// <summary> 数值变换事件 </summary>
        event Action<object> ValueChangedEvt;
        /// <summary> 当前对象值 </summary>
        T Value { get; set; }
        /// <summary> 数值文本、结构体/类对象无效，仅文本、数值、整数、布尔、枚举类型有效 </summary>
        string ValueText { get; set; }
        /// <summary> 用于可视化修改的控件 </summary>
        Control ModifyControl { get;}
    }
    internal abstract class LBaseValueEdit
    {
        private readonly object parentObj;
        private readonly string memberName;
        public readonly LComplexParaEdit ParentEdit = null;
        public object ParentObj => parentObj;
        public string MemberName => memberName;
        public string ValueTitle => parentObj != null &&
            LjdParameterTitles.GetParamterTitle(parentObj.GetType(), memberName, out string title) ? 
            title : memberName;
        public string ParameterCode
        {
            get => string.IsNullOrEmpty(memberName) ? "" :
                ParentEdit == null ? memberName : string.Format("{0:S}.{1:S}", ParentEdit.ParameterCode, memberName);
        }
        public bool UpdateImmediately { get; set; } = false;
        public Control ModifyControl { get; internal protected set; }
        public event Action<object> ValueChangedEvt;
        public Action<string,string> AppendLogFunc;
        internal void OnValueChanged(object value,string valueText)
        {
            if(UpdateImmediately)
            {
                if(TrySetValue(value) && !string.IsNullOrEmpty(valueText))
                {
                    AppendLogFunc?.Invoke(ParameterCode, valueText);
                }
            }
            ValueChangedEvt?.Invoke(value);
        }
        /// <summary> 使用当前值更新对象值 </summary>
        private bool TrySetValue(object value)
        {
            return parentObj.TrySetValue(memberName, value);
        }
        /// <summary> 尝试从对象读取值 </summary>
        public bool TryGetValue(out object value)
        {
            value = null;
            return parentObj.TryGetValue(memberName, out value);
        }
        public LBaseValueEdit(object parentojbect,string membername, LComplexParaEdit parentEdit)
        {
            parentObj = parentojbect;
            memberName = membername;
            ParentEdit = parentEdit;
        }
    }
}
