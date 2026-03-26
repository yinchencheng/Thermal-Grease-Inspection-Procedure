using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;
using AntdUI;
using LjDevExt;
using Keyence.LjDevMeasure;
using Keyence.LjDevCommon;
using System.IO;

namespace LjdSampleWrapper
{
    internal static class ValueEditHelper
    {
        private static List<Type> editableTypes = new List<Type>()
        {
            typeof(bool),
            typeof(string),
            typeof(double),
            typeof(int)
        };
        public static bool IsEditableValueType(Type valueType)
        {
            if(valueType == null) { return false; }
            return valueType.IsEnum || editableTypes.Contains(valueType);
        }
        public static bool TryCreateValueEditor(object parentObj,string memberName,
            LComplexParaEdit parentEdit,Action<string,string> LogFunc,
            out LBaseValueEdit editor,out bool IsComplex,bool containComplexTitle)
        {
            editor = null;
            IsComplex = false;
            if (!parentObj.TryGetValue(memberName,out object value)){ return false; }
            Type valueType = value.GetType();
            if (valueType == typeof(bool))
            {
                editor = new LBoolSelect(parentObj, memberName, parentEdit) { AppendLogFunc = LogFunc};
                return true;
            }
            if (valueType == typeof(string))
            {
                editor = new LTextEdit(parentObj, memberName, parentEdit) { AppendLogFunc = LogFunc };
                return true;
            }
            if(valueType == typeof(double))
            {
                editor = new LDoubleEdit(parentObj, memberName, decimal.MinValue, decimal.MaxValue, parentEdit)
                { AppendLogFunc = LogFunc };
                return true;
            }
            if(valueType == typeof(int))
            {
                editor = new LInt32Edit(parentObj, memberName, int.MinValue, int.MaxValue, parentEdit)
                { AppendLogFunc = LogFunc };
                return true;
            }
            if(valueType.IsEnum)
            {
                editor = new LEnumSelect(parentObj, memberName, valueType, parentEdit)
                { AppendLogFunc = LogFunc };
                return true;
            }
            LComplexParaEdit tmpEdit = new LComplexParaEdit(parentObj, memberName, containComplexTitle, parentEdit, LogFunc);
            if(tmpEdit.IsAnySubEdit)
            {
                editor = tmpEdit;
                IsComplex = true;
                return true;
            }
            return false;
        }

        public static bool TryCreateRegionEditor(object parentObj,string memberName,
            Action<string,string> LogFunc,out LBaseValueEdit editor,out bool isArray)
        {
            editor = null;
            isArray = false;
            if(!parentObj.TryGetRWMemberType(memberName,out Type type)) { return false; }
            if (type == typeof(ILRegion[]))
            {
                editor = new LRegionArrayEdit(parentObj, memberName) { AppendLogFunc = LogFunc };
                isArray = true;
                return true;
            }
            if(typeof(ILRegion).IsAssignableFrom(type))
            {
                editor = new LRegionEdit(parentObj, memberName) { AppendLogFunc = LogFunc };
                isArray = false;
                return true;
            }
            return false;
        }

        private const string ParaEditFileName = "ljd_ToolParameter.txt";
        /// <summary>
        /// 将参数修改指令写入到目标文件
        /// </summary>
        public static bool SaveParaEditCommands(this LParaEditCommand[] commands, string targetFolder)
        {
            if (commands == null || string.IsNullOrEmpty(targetFolder))
            { return false; }
            string folder = targetFolder;
            string fullName = Path.Combine(folder, ParaEditFileName);
            Directory.CreateDirectory(folder);
            if(commands.Length == 0)
            {
                if (File.Exists(fullName))
                {
                    File.Delete(fullName);
                }
                return !File.Exists(fullName);
            }
            List<string> itemCodes = new List<string>();
            for (int i = 0; i < commands.Length; i++)
            {
                if (commands[i].IsEnable)
                {
                    itemCodes.Add(commands[i].ToString());
                }
            }
            if (!itemCodes.Any()) { return false; }
            File.WriteAllLines(fullName, itemCodes);
            return true;
        }
        /// <summary>
        /// 读取文件内容，然后尝试创建参数修改指令
        /// </summary>
        public static bool LoadParaEditCommands(string targetFolder, out LParaEditCommand[] commands)
        {
            commands = null;
            if (string.IsNullOrEmpty(targetFolder) || !Directory.Exists(targetFolder)) { return false; }
            string fileFullName = Path.Combine(targetFolder, ParaEditFileName);
            bool result = File.Exists(fileFullName);
            if (result)
            {
                string[] itemCodes = File.ReadAllLines(fileFullName);
                if (itemCodes != null && itemCodes.Length > 0)
                {
                    List<LParaEditCommand> targetList = new List<LParaEditCommand>();
                    for (int i = 0; i < itemCodes.Length; i++)
                    {
                        if (LParaEditCommand.TryParse(itemCodes[i], out LParaEditCommand target))
                        {
                            targetList.Add(target);
                        }
                    }
                    commands = targetList.ToArray();
                    result = targetList.Any();
                }
            }
            return result;
        }
    }
}
