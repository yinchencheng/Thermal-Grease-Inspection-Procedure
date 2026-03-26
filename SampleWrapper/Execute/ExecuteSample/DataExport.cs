using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LjDevExt;
using System.Windows.Forms;

namespace LjdSampleWrapper
{
    partial class LjdMeasureEx
    {
        /// <summary>结果输出对象</summary>
        private LOutputTarget[] OutputTargets = null;
        private void ExportJudgementDetail(string extString)
        {
            if(ExportJudgement)
            {
                Judgements.TryExportViaTCP(Server, extString, out Exception tcpEx);
            }
        }
        private void ExportData(LjdExecuteResult result)
        {
            if (result == null || !result.IsEnable) { return; }
            bool tcpResult = result.TryExportViaTCP(Server, result.ExternalString, OutputTargets, out Exception tcpEx);
            bool csvResult = result.TryExportViaCSV(CsvFile, result.ExternalString, OutputTargets, out Exception csvEx);
        }
        /// <summary>
        /// 编辑数据输出对象，并将相应内容保存到项目文件夹内（下次启动时将继续使用）
        /// </summary>
        /// <returns></returns>
        public bool SetDataExport()
        {
            if (MeasureInstance == null) { return false; }
            if (ReferenceResult.IsEnable)
            {
                using (SelectOutputDataForm odf = new SelectOutputDataForm())
                {
                    odf.TopMost = true;
                    odf.ProjectName = MeasureInstance.Name;
                    odf.OutputTargets = OutputTargets;
                    odf.SetToolInfo(ReferenceResult.Results);
                    if (odf.ShowDialog() == DialogResult.OK)
                    {
                        OutputTargets = odf.OutputTargets;
                        return LDataOutputExtension.SaveOutputTarget(odf.OutputTargets, ProjectFolder);
                    }
                }
            }
            return false;
        }
    }
}
