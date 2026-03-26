using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LjDevExt;
using LjDevExt.LScript;
using LjDevExt.DynamicUsage;
using System.IO;
using System.CodeDom.Compiler;
using System.Reflection;

namespace LjdSampleWrapper
{
    internal static class LScriptLoadSave
    {
        private const string scriptFileName = "ljd_Script.txt";
        /// <summary>
        /// 将脚本内容写入到目标文件
        /// </summary>
        public static bool SaveScript(this string scriptText, string targetFolder)
        {
            if (string.IsNullOrEmpty(scriptText) || string.IsNullOrEmpty(targetFolder))
            { return false; }
            string folder = targetFolder;
            string fullName = Path.Combine(folder, scriptFileName);
            Directory.CreateDirectory(folder);
            File.WriteAllText(fullName, scriptText);
            return true;
        }
        /// <summary>
        /// 读取脚本文件内容
        /// </summary>
        public static bool LoadScriptText(string targetFolder,out string scriptText)
        {
            scriptText = null;
            if (string.IsNullOrEmpty(targetFolder) || !Directory.Exists(targetFolder)) { return false; }
            string fileFullName = Path.Combine(targetFolder, scriptFileName);
            bool result = File.Exists(fileFullName);
            if (!result) { return false; }
            scriptText = File.ReadAllText(fileFullName);
            return !string.IsNullOrEmpty(scriptText);
        }
        /// <summary>
        /// 读取文件内容，然后尝试创建脚本工具
        /// </summary>
        public static bool LoadScript(string targetFolder, out LBaseScriptTool scriptTool,out string errorText,out bool isScriptExist)
        {
            scriptTool = null;
            errorText = "";
            isScriptExist = LoadScriptText(targetFolder, out string scriptText);
            LjdCompileError crc = LjdCompiler.CompileLjdScriptAssembly(new List<string>() { scriptText }, null,
                out CompilerErrorCollection errors, out Assembly scriptAssembly);
            if(crc != LjdCompileError.Success)
            {
                List<string> cerrors = new List<string>();
                cerrors.Add(crc.ToString());
                cerrors.AddRange(LjdCompiler.GetCompilerErrorText(errors));
                errorText = string.Join("\r\n", cerrors);
                return false;
            }
            LjdCreationError lce = LjdAssemblyEx.CreateScriptInstance(scriptAssembly, out scriptTool);
            errorText = lce == LjdCreationError.Success ? "" : lce.ToString();
            return lce == LjdCreationError.Success;
        }
    }
}
