using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AntdUI;
using LjDevExt;
using LjDevExt.LScript;
using System.IO;
using LjDevExt.DynamicUsage;
using System.CodeDom.Compiler;
using System.Reflection;
using Keyence.LjDevCommon;
using Keyence.LjDevMeasure;

namespace LjdSampleWrapper
{
    internal partial class ScriptEditForm : Window
    {
        public ScriptEditForm(LjdExecuteResult result,string  scriptCode)
        {
            InitializeComponent();
            ScriptCode = scriptCode;
            RefResult = result;
            paramEdit = new LScriptParamEdit(result == null ? new LHeightImage() : result.DstHeightImage, 
                result == null ? new LGrayImage() : result.DstGrayImage);
            paramEdit.Dock = DockStyle.Fill;
            splitContainer1.Panel2.Controls.Add(paramEdit);
            paramEdit.CloseButtonClick += ParamEdit_CloseButtonClick;
        }
       
        private void ParamEdit_CloseButtonClick(object sender, EventArgs e)
        {
            paramEdit.ExecuteCmds(ScriptTool);
        }

        private string CompiledCode = "";
        private readonly LjdExecuteResult RefResult = null;
        public string ScriptCode
        {
            get => tbx_ScriptCode.Text;
            private set => tbx_ScriptCode.Text = value;
        }
        public LBaseScriptTool ScriptTool { get; private set; } = null;
        private LScriptParamEdit paramEdit = null;

        /// <summary>
        /// 读取文件内容，然后尝试创建脚本工具
        /// </summary>
        private static bool CreateScriptTool(string scriptCode, out LBaseScriptTool scriptTool, IWin32Window owner = null)
        {
            scriptTool = null;
            Assembly tmpAssembly = null;
            LBaseScriptTool tmpTool = null;
            LongTimeTask compileTask = new LongTimeTask("脚本编译", "编译脚本代码", "", new Func<(bool, string, string)>(() =>
               {
                   if (string.IsNullOrEmpty(scriptCode)) { return (false, "脚本内容为空", ""); }
                   LjdCompileError crc = LjdCompiler.CompileLjdScriptAssembly(new List<string>() { scriptCode }, null,
                        out CompilerErrorCollection errors, out tmpAssembly);
                   return crc == LjdCompileError.Success ? (true, "", "") : 
                   (false, crc.ToString(), string.Join("\r\n", LjdCompiler.GetCompilerErrorText(errors)));
               }));
            LongTimeTask instanceTask = new LongTimeTask("脚本实例化", "创建脚本实例", "", new Func<(bool, string, string)>(() =>
            {
                LjdCreationError lce = LjdAssemblyEx.CreateScriptInstance(tmpAssembly, out tmpTool);
                return lce == LjdCreationError.Success ? (true, "", "") : (false, lce.ToString(), "");

            }));
            LongTimeProcess proc = new LongTimeProcess("脚本试编译", "尝试编译并运行脚本", "", new List<LongTimeTask>()
            {
                compileTask,instanceTask
            });
            if(proc.ExecuteAsync(owner)) { scriptTool = tmpTool; }
            return scriptTool != null && scriptTool.IsEnable;
        }

        private void btn_ExecuteScript_Click(object sender, EventArgs e)
        {
            TryExecuteScript();
        }

        private bool TryExecuteScript()
        {
            if (RefResult == null || !RefResult.IsEnable) { return false; }
            if (ScriptTool == null || !ScriptTool.IsEnable || CompiledCode != ScriptCode)
            {
                if (CreateScriptTool(ScriptCode, out LBaseScriptTool tmpTool, this))
                {
                    CompiledCode = ScriptCode;
                    ScriptTool = tmpTool;
                }
                else
                {
                    return false;
                }
            }
            if (ScriptTool != null && ScriptTool.IsEnable)
            {
                paramEdit.ExecuteCmds(ScriptTool);
                ScriptTool.Execute(RefResult.DstHeightImage, RefResult.DstGrayImage, RefResult.Results);
                paramEdit.SetScriptTool(ScriptTool);
                return ScriptTool.Result.ErrorCode == LErrorCode.Success;
            }
            paramEdit.SetScriptTool(ScriptTool);
            return false;
        }

        private void btn_OK_Click(object sender, EventArgs e)
        {
            if (!TryExecuteScript()) { return; }
            DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void Edit_CloseButtonClick(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }
    }
}
