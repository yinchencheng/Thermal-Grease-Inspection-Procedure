using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LjDevExt.LScript;
using System.Threading;
using System.Windows.Forms;

namespace LjdSampleWrapper
{
    partial class LjdMeasureEx
    {
        /// <summary>脚本工具</summary>
        private LBaseScriptTool scriptTool = null;
        /// <summary>
        /// 编辑并试运行脚本工具，并将相应内容保存到项目文件夹内（下次启动时将继续使用）
        /// </summary>
        /// <returns></returns>
        public bool SetScriptTool()
        {
            if (MeasureInstance == null) { return false; }
            if (!ExecuteResult.IsEnable) { Execute(MeasureInstance.ReferenceHeightImage, MeasureInstance.ReferenceGrayImage, false, false); }
            if (ExecuteResult.IsEnable)
            {
                if (Thread.CurrentThread.GetApartmentState() != ApartmentState.STA)
                {
                    Thread setParaThread = new Thread(
                        () => { SetScriptTool(); });
                    setParaThread.SetApartmentState(ApartmentState.STA);
                    setParaThread.Start();
                    return false;
                }
                string script = LScriptLoadSave.LoadScriptText(ProjectFolder, out string text) ? text : "";
                using (ScriptEditForm ef = new ScriptEditForm(ExecuteResult, script))
                {
                    ef.TopMost = true;
                    if (ef.ShowDialog() == DialogResult.OK)
                    {
                        scriptTool = ef.ScriptTool;
                        return LScriptLoadSave.SaveScript(ef.ScriptCode, ProjectFolder);
                    }
                    return false;
                }
            }
            return false;
        }
    }
}
